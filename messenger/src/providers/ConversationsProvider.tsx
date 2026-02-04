import React, { useMemo, useEffect } from "react";
import useApi from "@/hooks/useApi";
import { ConversationListItem } from "@/types";
import ConversationsContext from "@/context/ConversationsContext";
import useSubscribe from "@/hooks/useSubscribe";

export default function ConversationsProvider(props: {
  children: React.ReactNode;
}) {
  const api = useApi();
  const subscribe = useSubscribe();
  const [loadingConversations, setLoadingConversations] = React.useState(true);
  const [recentConversations, setRecentConversations] = React.useState<
    ConversationListItem[]
  >([]);
  const [channels, setChannels] = React.useState<string[]>([]);
  const urlParams = new URLSearchParams(window.location.search);
  const deploymentId = urlParams.get("deploymentId") || "";

  const fetchWidgets = React.useCallback(async () => {
    try {
      const response = await api.messaging.get(
        `Messenger/Widgets/${deploymentId}`
      );
      const data = await response.json();
      setRecentConversations(data.recentConversations);
      setChannels(data.channels);
      setLoadingConversations(false);
    } catch (error) {
      console.error("FATAL ERROR: Failed to load initial chat widget data (recentConversations/channels).", error);
      setLoadingConversations(false);
    }
    
  }, [api.messaging, deploymentId]);

  React.useEffect(() => {
    fetchWidgets();
  }, [api.messaging, deploymentId, fetchWidgets]);

  const joinedConversations = useMemo(
    () =>
      recentConversations.filter(
        (conversation) => conversation.contactStatus === "Joined"
      ),
    [recentConversations]
  );

  // Update recentConversations when a conversation is resolved
  useEffect(
    () =>
      subscribe("conversation-resolved", (message) => {
        setRecentConversations((conversations) =>
          conversations.map((conversation) =>
            conversation.id === message.id
              ? { ...conversation, contactStatus: "Exited" as const }
              : conversation
          )
        );
      }),
    [subscribe]
  );

  return (
    <ConversationsContext.Provider
      value={{
        joinedConversations,
        recentConversations,
        loadingConversations,
        channels,
        setRecentConversations
      }}
    >
      {props.children}
    </ConversationsContext.Provider>
  );
}
