import React, { useCallback, useMemo, useReducer, useRef } from "react";

import useApi from "@/hooks/useApi";
import messageListReducer from "@/reducers/messageListReducer";
import messageGroupReducer from "@/reducers/messageGroupReducer";

export default function useRelatedMessages(conversationBaseId: number) {
  const cancel = useRef(false);
  const [messages, dispatch] = useReducer(messageListReducer, []);

  const [loadingMessages, setLoadingMessages] = React.useState(false);
  const [conversationFullyLoaded, setConversationFullyLoaded] =
    React.useState(false);
  const api = useApi();

  const fetch = useCallback(() => {
    cancel.current = false;

    async function fetchMessages() {
      setLoadingMessages(true);
      setConversationFullyLoaded(false);
      const response = await api.messaging.get(
        `Conversations/${conversationBaseId}/Messages`
      );

      if (cancel.current === true) {
        return;
      }

      dispatch({ type: "SET_MESSAGES", messages: await response.json() });
      setLoadingMessages(false);
    }

    fetchMessages();

    return () => {
      cancel.current = true;
    };
  }, [api, conversationBaseId]);

  // Exposed method to load more messages as the user scrolls up.

  const loadMoreMessages = useCallback(async () => {
    if (conversationFullyLoaded) {
      return;
    }

    const lastMessage = messages[0];

    if (!lastMessage) {
      return;
    }

    const response = await api.messaging.get(
      `Conversations/${conversationBaseId}/Messages?lastMessageId=${lastMessage.id}`
    );

    const loadedMessages = await response.json();

    if (cancel.current === true) {
      return;
    }

    if (loadedMessages.length > 0) {
      dispatch({ type: "PREPEND_MESSAGES", messages: loadedMessages });
    } else {
      setConversationFullyLoaded(true);
    }
  }, [api, messages, conversationBaseId, conversationFullyLoaded]);

  const groupedMessages = useMemo(
    () => messageGroupReducer(messages),
    [messages]
  );

  return {
    messages,
    groupedMessages,
    loadingMessages,
    loadMoreMessages,
    fetch
  };
}
