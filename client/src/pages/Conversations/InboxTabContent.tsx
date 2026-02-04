import useInbox from "@/hooks/useInbox";
import useProfile from "@/hooks/useProfile";
import React, { useCallback, useEffect, useMemo } from "react";
import GroupedConversations from "./GroupedConversations";
import ConversationItem from "./ConversationItem";
import useTranslations from "@/hooks/useTranslations";
import {
  LoadingSpinner,
  PrimaryBlueButton
} from "@velaro/velaro-component-lib";
import { useMatch, useNavigate } from "react-router-dom";
import useNotification from "@/hooks/useNotification";

interface AgentData {
  agentName: string;
  expanded: boolean;
}

interface Props {
  showLoadMore: boolean;
  setShowLoadMore: (show: boolean) => void;
}

export default function InboxTabContent(props: Props) {
  const {
    state,
    settings,
    groupedConversations,
    loadMoreConversations,
    loading,
    searchQuery
  } = useInbox();
  const { profile } = useProfile();
  const tab = state.tabs[settings.selectedTab];
  const translation = useTranslations();
  const match = useMatch("/conversations/*");
  const conversationBaseId = match?.params["*"];
  const navigate = useNavigate();
  useEffect(() => {
    if (conversationBaseId || loading || !groupedConversations) {
      return;
    } else {
      const firstGroup = Object.values(groupedConversations)[0];
      if (firstGroup && firstGroup.length > 0) {
        navigate(`/conversations/${firstGroup[0].id}`, { replace: true });
      }
    }
  }, [conversationBaseId, groupedConversations, loading, navigate]);

  if (loading) {
    return (
      <div className="flex items-center justify-center h-full w-full">
        <LoadingSpinner />
      </div>
    );
  }

  if (!tab || tab.conversations.length === 0) {
    return (
      <div className="flex flex-col p-5 text-xs text-center h-full w-full items-center justify-center">
        <div className="text-base font-medium text-slate-600">
          No Assigned Conversations
        </div>
        <div className="text-slate-500 text-sm mt-2">
          You’re all caught up! When a new message is assigned to you, it will
          appear here.
        </div>
      </div>
    );
  }

  if (
    tab &&
    tab.conversations.length !== 0 &&
    Object.values(groupedConversations).every((group) => group.length === 0)
  ) {
    return (
      <div className="flex flex-col p-5 text-xs text-center h-full w-full items-center justify-center">
        <div className="text-base font-medium text-slate-600 break-words text-center max-w-sm">
          No search results found for &quot;{searchQuery}&quot;
        </div>
        <div className="text-slate-500 text-sm mt-2">
          Please modify or clear your search query to view conversations.
        </div>
      </div>
    );
  }

  return (
    <>
      {/* Handle grouped items */}
      {settings.groupBy !== "none" && (
        <>
          {Object.keys(groupedConversations).map((groupedBy, key) => (
            <GroupedConversations
              key={key}
              label={groupedBy}
              conversations={Object.values(groupedConversations[groupedBy])}
            />
          ))}
        </>
      )}
      {/* Display everything if there is no grouping */}
      {settings.groupBy === "none" && (
        <div>
          {Object.values(groupedConversations)[0].map((conversation) => (
            <ConversationItem
              key={conversation.id}
              conversation={conversation}
            />
          ))}
          {props.showLoadMore && (
            <div className="flex justify-center my-4">
              <PrimaryBlueButton
                label="Load More"
                onClick={() => {
                  loadMoreConversations();
                  props.setShowLoadMore(false);
                }}
              />
            </div>
          )}
        </div>
      )}

      {/* {settings.selectedTab === "mine" && (
        <>
          {tab.conversations.map((conversation) => (
            <ConversationItem
              key={conversation.id}
              conversation={conversation}
            />
          ))}
        </>
      )} */}
      {/* todo: add load more button back in. */}
      {/* {props.tab.allLoaded === false && (
        <button
          className="w-full h-20 text-center text-cornflower-blue-600 hover:text-cornflower-blue-900"
          onClick={() => props.tab.loadMore()}
          disabled={props.tab.loadingMore}
        >
          {props.tab.loadingMore
            ? "Loading more conversations..."
            : "Load more conversations"}
        </button>
      )}
      {props.tab.allLoaded === true && (
        <div className="flex w-full h-20 items-center justify-center">
          All conversations loaded.
        </div>
      )} */}
    </>
  );
}
