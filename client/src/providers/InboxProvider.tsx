import React, { useCallback, useEffect, useMemo, useState } from "react";
import InboxContext from "@/context/InboxContext";
import inboxReducer from "@/reducers/inboxReducer";
import { defaultInboxFilters, defaultInboxState } from "@/constants";
import useApi from "@/hooks/useApi";
import {
  InboxSettings,
  InboxSortBy,
  conversationSources,
  ConversationBaseListItem,
  InboxTab
} from "@/types";
import useSubscribe from "@/hooks/useSubscribe";
import { logEvent } from "@/helpers/realtimeLogger";
import useProfile from "@/hooks/useProfile";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";
import useSounds from "@/hooks/useSounds";
import useConnection from "@/hooks/useConnection";
import { useLocalStorage } from "@velaro/velaro-component-lib";

function getSortField(sortBy: InboxSortBy) {
  switch (sortBy) {
    case "newest":
      return "id";
    case "oldest":
      return "id";
    case "longest":
      return "lastmessage";
    // case "priority":
    //   return "priority";
    case "agent":
      return "agent";
  }
}

function getSortDirection(sortBy: InboxSortBy) {
  switch (sortBy) {
    case "newest":
      return "desc";
    case "oldest":
      return "asc";
    case "longest":
      return "asc";
    // case "priority":
    //   return "asc";
    case "agent":
      return "asc";
  }
}

export default function InboxProvider(props: { children: React.ReactNode }) {
  const [state, dispatch] = React.useReducer(inboxReducer, defaultInboxState);
  const [loading, setLoading] = useState(false);
  const api = useApi();
  const subscribe = useSubscribe();
  const { profile } = useProfile();
  const toastAlert = useToastAlert();
  const { playSound } = useSounds();
  const { on, off } = useConnection();
  const [searchQuery, setSearchQuery] = useLocalStorage(
    "inbox_search_query",
    ""
  );
  const [settings, setSettings] = useLocalStorage<InboxSettings>(
    "inbox_settings",
    {
      sortBy: "newest",
      filters: defaultInboxFilters,
      selectedTab: "mine",
      groupBy: "none"
    }
  );

  const fetchInboxData = useCallback(async () => {
    console.log("fetching inbox data");
    setLoading(true);

    const resp = await api.messaging.post("Inbox", {
      filters: settings.filters || defaultInboxFilters,
      sortBy: getSortField(settings.sortBy),
      sortDir: getSortDirection(settings.sortBy)
    });

    if (!resp.ok) {
      toastAlert.displayToast(Severity.Error, "Failed to fetch inbox data");
      return;
    }

    const tabs = await resp.json();
    dispatch({ type: "SET_TABS", tabs });
    setLoading(false);
  }, [api.messaging, settings.filters, settings.sortBy, toastAlert]);

  // Removed scheduleRefresh - no longer needed.
  // Real-time updates are handled by reducer actions, not API refetches.
  // Full refresh only happens on reconnection (see useEffect below).

  useEffect(() => {
    //if any of the arrays are undefined, assume it's the old filter settings and reset
    if (!settings.filters || settings.filters.assignment === undefined) {
      console.log("resetting filters");
      setSettings({ ...settings, filters: defaultInboxFilters });
      return;
    }
    fetchInboxData();
  }, [api.messaging, fetchInboxData, setSettings, settings, toastAlert]);

  async function loadMoreConversations() {
    console.log(state.tabs[settings.selectedTab]);
    const resp = await api.messaging.post("Inbox/LoadMoreConversations", {
      filters: settings.filters || defaultInboxFilters,
      sortBy: getSortField(settings.sortBy),
      sortDir: getSortDirection(settings.sortBy),
      page: state.tabs[settings.selectedTab].page + 1,
      tab: settings.selectedTab
    });

    if (!resp.ok) {
      toastAlert.displayToast(Severity.Error, "Failed to fetch inbox data");
      return;
    }

    const inboxTab: InboxTab = await resp.json();

    dispatch({
      type: "SET_TAB",
      inboxTab: inboxTab,
      selectedTab: settings.selectedTab
    });
  }

  //refresh inbox when connection is established or re-established to signalR
  useEffect(() => {
    on("connected", fetchInboxData);
    on("reconnected", fetchInboxData);

    return () => {
      off("connected", fetchInboxData);
      off("reconnected", fetchInboxData);
    };
  }, [fetchInboxData, off, on]);

  useEffect(
    () =>
      subscribe("contact-update", (contact) => {
        dispatch({
          type: "CONTACT_UPDATE",
          contact: contact
        });
      }),
    [subscribe]
  );

  useEffect(
    () =>
      subscribe("receive-message", (message) => {
        console.log("receive-message", message);
        logEvent("receive-message", message);
        dispatch({
          type: "RECEIVE_MESSAGE",
          id: message.message.conversationBaseId,
          lastMessageText: message.message.text,
          lastMessageTimestamp: message.message.timestamp
        });
        if (
          message.assignedUserId === profile.id &&
          message.message.user?.id != profile.id
        ) {
          playSound("newMessage");
        }
        // Removed scheduleRefresh() - reducer already updates local state
      }),
    [playSound, profile.id, subscribe]
  );

  useEffect(
    () =>
      subscribe("conversation-resolved", (message) => {
        console.log("conversation-resolved", message);
        logEvent("conversation-resolved", message);
        dispatch({
          type: "CONVERSATION_RESOLVED",
          conversation: message.conversation,
          isMine: message.conversation.assignedUserId === profile.id,
          isUnassigned: !message.conversation.assignedUserId,
          settings: settings
        });
        // Removed scheduleRefresh() - reducer already updates local state
      }),
    [profile.id, settings, subscribe]
  );

  useEffect(
    () =>
      subscribe("conversation-reopened", (message) => {
        console.log("conversation-reopened", message);
        logEvent("conversation-reopened", message);
        dispatch({
          type: "CONVERSATION_REOPENED",
          conversation: message.conversation,
          isMine: message.conversation.assignedUserId === profile.id,
          isUnassigned: !message.conversation.assignedUserId,
          settings: settings
        });
        playSound("newConversation");
        // Removed scheduleRefresh() - reducer already updates local state
      }),
    [playSound, profile.id, settings, subscribe]
  );

  useEffect(
    () =>
      subscribe("conversation-created", (message) => {
        console.log("conversation-created", message);
        logEvent("conversation-created", message);
        dispatch({
          type: "CONVERSATION_CREATED",
          isMine: message.conversationBase.assignedUserId === profile.id,
          conversation: message.conversationBase,
          settings: settings
        });
        playSound("newConversation");
        // Removed scheduleRefresh() - reducer already updates local state
      }),
    [playSound, profile.id, settings, subscribe]
  );

  useEffect(
    () =>
      subscribe("conversation-unassigned", (message) => {
        console.log("conversation-unassigned", message);
        logEvent("conversation-unassigned", message);
        dispatch({
          type: "CONVERSATION_UNASSIGNED",
          wasMine: message.unassignedUserId === profile.id,
          conversation: message.conversation,
          settings: settings
        });
        // Removed scheduleRefresh() - reducer already updates local state
      }),
    [profile.id, settings, subscribe]
  );

  useEffect(
    () =>
      subscribe("conversation-assigned", (message) => {
        console.log("conversation-assigned", message);
        logEvent("conversation-assigned", message);
        dispatch({
          type: "CONVERSATION_ASSIGNED",
          isMine: message.user.id === profile.id,
          wasMine: message.previousAssignedUserId === profile.id,
          wasUnassigned: !message.previousAssignedUserId,
          conversation: message.conversation,
          settings: settings
        });
        // Removed scheduleRefresh() - reducer already updates local state
      }),
    [profile.id, settings, subscribe]
  );

  useEffect(
    () =>
      subscribe("unassign-warning", (message) => {
        console.log("unassign-warning", message);
        dispatch({
          type: "UNASSIGN_WARNING",
          conversation: message.conversation
        });
      }),
    [profile.id, settings, subscribe]
  );

  useEffect(
    () =>
      subscribe("automation-done", (message) => {
        console.log("automation-done", message);
        dispatch({
          type: "AUTOMATION_DONE",
          conversation: message.conversation
        });
      }),
    [profile.id, settings, subscribe]
  );

  useEffect(
    () =>
      subscribe("contact-exit", (message) => {
        console.log("contact-exit", message);
        dispatch({
          type: "CONTACT_EXITED",
          conversationBaseId: Number(message)
        });
      }),
    [subscribe]
  );

  let groupings: string[] = [];
  let key = "" as keyof ConversationBaseListItem;
  switch (settings.groupBy) {
    case "agent": {
      const groupedAgents = state.tabs[settings.selectedTab].conversations.map(
        (conversation, i) => {
          if (
            conversation.agentName === undefined ||
            conversation.agentName === null
          ) {
            return "Unassigned";
          }
          return conversation.agentName;
        }
      );
      const uniqueAgents = [
        // ...new Set(groupedAgents.filter((agent) => agent != undefined))
        ...new Set(groupedAgents)
      ];
      groupings = uniqueAgents.sort();
      key = "agentName";
      break;
    }

    case "channel": {
      groupings = conversationSources.sort();
      key = "source";
      break;
    }

    case "status": {
      groupings = ["Open", "Resolved"];
      key = "status";
      break;
    }
    default:
      groupings = ["none"];
      break;
  }

  const searchedConversations = useMemo(() => {
    if (!searchQuery) {
      return state.tabs[settings.selectedTab].conversations;
    }

    const query = searchQuery.trim().toLowerCase();
    return state.tabs[settings.selectedTab].conversations.filter(
      (conversation) => {
        const agentName = (conversation.agentName || "").toLocaleLowerCase();
        const contactName = (
          conversation.contactName || ""
        ).toLocaleLowerCase();
        return agentName.includes(query) || contactName.includes(query);
      }
    );
  }, [searchQuery, settings.selectedTab, state.tabs]);

  const groupedConversations = useMemo(() => {
    const result: Record<string, ConversationBaseListItem[]> = {};
    groupings.forEach((group) => {
      if (group === "none") {
        result[group] = searchedConversations;
        return;
      }
      // Special case to account for verbiage change around unassigned chats when using agent filter
      if (group === "Unassigned" && settings.groupBy === "agent") {
        result[group] = searchedConversations.filter(
          (conversation) => conversation[key] === null
        );
      } else {
        result[group] = searchedConversations.filter(
          (conversation) => conversation[key] === group
        );
      }
    });
    return result;
  }, [groupings, key, searchedConversations, settings.groupBy]);

  return (
    <InboxContext.Provider
      value={{
        state,
        dispatch,
        setSettings,
        settings,
        groupedConversations,
        loadMoreConversations,
        loading,
        searchQuery,
        setSearchQuery
      }}
    >
      {props.children}
    </InboxContext.Provider>
  );
}
