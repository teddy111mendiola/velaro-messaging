import React, { useCallback } from "react";
import useProfile from "@/hooks/useProfile";
import UnreadMessagesContext from "@/context/UnreadMessagesContext";
import useSubscribe from "@/hooks/useSubscribe";
import useApi from "@/hooks/useApi";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

export default function UnreadMessagesProvider(props: {
  children: React.ReactNode;
}) {
  const [loaded, setLoaded] = React.useState(false);
  const [map, setMap] = React.useState<{ [id: number]: number }>({});

  const [currentconversationBaseId, setCurrentconversationBaseId] =
    React.useState<number>();

  const api = useApi();
  const { profile } = useProfile();
  const subscribe = useSubscribe();
  const toastAlert = useToastAlert();

  const fetchUnreadMessages = useCallback(async () => {
    console.log("fetching unread messages");
    const resp = await api.messaging.get("UnreadMessages");

    if (resp.ok) {
      setMap(await resp.json());
      setLoaded(true);
    } else {
      toastAlert.displayToast(
        Severity.Error,
        "Failed to fetch unread messages"
      );
    }
  }, [api.messaging, toastAlert]);

  React.useEffect(() => {
    fetchUnreadMessages();
  }, [fetchUnreadMessages]);

  React.useEffect(
    () =>
      subscribe("conversation-assigned", (message) => {
        if (message.user.id === profile.id) {
          fetchUnreadMessages();
        }
      }),
    [subscribe, profile.id, fetchUnreadMessages]
  );

  const serverClear = React.useCallback(async () => {
    if (!currentconversationBaseId || !map[currentconversationBaseId]) {
      return;
    }
    console.log("clearing unread messages", currentconversationBaseId);
    toastAlert.displayToast(Severity.Info, "Clearing unread messages");

    setMap((oldState) => {
      const newState = { ...oldState };
      newState[currentconversationBaseId] = 0;
      return newState;
    });

    await api.messaging.post("UnreadMessages/Clear", {
      conversationBaseId: currentconversationBaseId
    });
  }, [api.messaging, currentconversationBaseId, map, toastAlert]);

  // clear unread message count when conversation is selected.

  React.useEffect(() => {
    if (currentconversationBaseId && loaded) {
      serverClear();
    }
  }, [currentconversationBaseId, loaded, serverClear]);

  function getCount(conversationBaseId: number) {
    return map[conversationBaseId] || 0;
  }

  React.useEffect(
    () =>
      subscribe("receive-message", (msg) => {
        const wasMe = profile.id === msg.message.user?.id;

        if (wasMe) {
          return;
        }

        // If the conversation is assigned to someone else, don't increment.
        if (
          msg.assignedBotId ||
          (msg.assignedUserId && msg.assignedUserId !== profile.id) ||
          msg.inWorkflow
        ) {
          return;
        }

        // If the conversation is currently selected, don't increment
        // and clear state on the server.
        if (currentconversationBaseId === msg.conversationBaseId) {
          serverClear();
          return;
        }

        incrementCountForConversation(msg.conversationBaseId);
      }),
    [currentconversationBaseId, profile.id, serverClear, subscribe]
  );

  React.useEffect(
    () =>
      subscribe("conversation-created", (msg) => {
        if (
          msg.conversationBase.assignedUserId === profile.id ||
          (msg.conversationBase.assignedUserId === null &&
            msg.conversationBase.assignmentStatus != "BotChat" &&
            msg.conversationBase.inWorkflow != true)
        ) {
          incrementCountForConversation(msg.conversationBase.id);
        }
      }),
    [profile.id, subscribe]
  );

  function incrementCountForConversation(conversationBaseId: number) {
    setMap((oldState) => {
      const newState = { ...oldState };

      if (newState[conversationBaseId] !== undefined) {
        newState[conversationBaseId]++;
      } else {
        newState[conversationBaseId] = 1;
      }

      return newState;
    });
  }

  const totalCount = React.useMemo(() => {
    return Object.values(map).reduce((acc, curr) => acc + curr, 0);
  }, [map]);

  return (
    <UnreadMessagesContext.Provider
      value={{ getCount, setCurrentconversationBaseId, totalCount }}
    >
      {props.children}
    </UnreadMessagesContext.Provider>
  );
}
