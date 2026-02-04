import React, { useState } from "react";
import { ConversationBase } from "@/types";
import useApi from "./useApi";
import useSubscribe from "./useSubscribe";
import { el } from "date-fns/locale";

export default function useRelatedConversations(conversationId: number) {
  const api = useApi();

  const [pastConversations, setPastConversations] = React.useState<
    ConversationBase[]
  >([]);
  const [futureConversations, setFutureConversations] = React.useState<
    ConversationBase[]
  >([]);

  const subscribe = useSubscribe();

  const [loading, setLoading] = useState(true);

  const fetchConversations = React.useCallback(async () => {
    setPastConversations([]);
    setFutureConversations([]);
    if (isNaN(conversationId)) {
      console.error("conversationId id is not a number");
      setLoading(false);
      return;
    }

    const response = await api.messaging.get(
      `RelatedConversations/${conversationId}`
    );

    if (!response.ok) {
      console.error("Failed to fetch related conversations", response.status);
      setLoading(false);
      return;
    }

    const data = await response.json();

    setPastConversations(data.pastConversations);
    setFutureConversations(data.futureConversations);
    setLoading(false);
  }, [api.messaging, conversationId]);

  React.useEffect(() => {
    fetchConversations();
  }, [fetchConversations]);

  React.useEffect(
    () =>
      subscribe("conversation-resolved", (message) => {
        fetchConversations();
      }),
    [fetchConversations, subscribe]
  );

  function updateRelatedConversation(
    convo: Partial<ConversationBase>,
    convoId: number
  ) {
    let foundConvoIndex = pastConversations.findIndex((x) => x.id === convoId);
    if (foundConvoIndex === -1) {
      foundConvoIndex = futureConversations.findIndex((x) => x.id === convoId);
      const newState = [...futureConversations];
      newState[foundConvoIndex] = {
        ...newState[foundConvoIndex],
        ...convo
      };
      setFutureConversations(newState);
    } else {
      const newState = [...pastConversations];
      newState[foundConvoIndex] = {
        ...newState[foundConvoIndex],
        ...convo
      };
      setPastConversations(newState);
    }
  }

  return {
    pastConversations,
    futureConversations,
    updateRelatedConversation,
    loading
  };
}
