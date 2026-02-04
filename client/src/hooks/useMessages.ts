import React, {
  useCallback,
  useEffect,
  useMemo,
  useReducer,
  useRef
} from "react";

import useApi from "@/hooks/useApi";
import useSubscribe from "./useSubscribe";
import useConnection from "./useConnection";
import useDisplayLanguage from "./useDisplayLanguage";
import useTranslateMode from "./useTranslateMode";
import useManualTranslationLanguage from "./useManualTranslationLanguage";
import { HubConnectionState } from "@microsoft/signalr";
import messageListReducer from "@/reducers/messageListReducer";
import messageGroupReducer from "@/reducers/messageGroupReducer";
import TranslationService from "@/services/TranslationService";

export default function useMessages(conversationBaseId: number) {
  const cancel = useRef(false);
  const [messages, dispatch] = useReducer(messageListReducer, []);

  const [loadingMessages, setLoadingMessages] = React.useState(true);
  const [conversationFullyLoaded, setConversationFullyLoaded] =
    React.useState(false);
  const api = useApi();
  const subscribe = useSubscribe();
  const { connectionState } = useConnection();
  const { displayLanguage } = useDisplayLanguage();
  const { translateMode } = useTranslateMode();
  const { manualTranslationLanguage } = useManualTranslationLanguage();
  const translationService = useMemo(
    () => new TranslationService(api.messaging),
    [api.messaging]
  );

  // Get the effective translation language (manual > profile > default)
  const effectiveTranslationLanguage = useMemo(() => {
    return manualTranslationLanguage || displayLanguage || "en";
  }, [manualTranslationLanguage, displayLanguage]);

  // Fetch messages on load

  const fetch = useCallback(() => {
    cancel.current = false;

    async function fetchMessages() {
      setConversationFullyLoaded(false);

      let url = `Conversations/${conversationBaseId}/Messages`;
      if (translateMode !== 'off') {
        const normalizedLang = effectiveTranslationLanguage.split('-')[0];
        url += `?language=${normalizedLang}`;
      }

      const response = await api.messaging.get(url);

      if (cancel.current === true) {
        return;
      }

      dispatch({ type: "SET_MESSAGES", messages: await response.json() });
      setLoadingMessages(false);
    }

    if (connectionState === HubConnectionState.Connected) {
      fetchMessages();
    }

    return () => {
      cancel.current = true;
    };
  }, [api, connectionState, conversationBaseId, effectiveTranslationLanguage, translateMode]);

  useEffect(() => {
    fetch();
  }, [fetch]);

  // Exposed method to load more messages as the user scrolls up.

  const loadMoreMessages = useCallback(async () => {
    if (conversationFullyLoaded) {
      return;
    }

    const lastMessage = messages[0];

    if (!lastMessage) {
      return;
    }

    let url = `Conversations/${conversationBaseId}/Messages?lastMessageId=${lastMessage.id}`;
    if (translateMode !== 'off') {
      const normalizedLang = effectiveTranslationLanguage.split('-')[0];
      url += `&language=${normalizedLang}`;
    }

    const response = await api.messaging.get(url);

    const loadedMessages = await response.json();

    if (cancel.current === true) {
      return;
    }

    if (loadedMessages.length > 0) {
      dispatch({ type: "PREPEND_MESSAGES", messages: loadedMessages });
    } else {
      setConversationFullyLoaded(true);
    }
  }, [api, messages, conversationBaseId, conversationFullyLoaded, effectiveTranslationLanguage, translateMode]);

  const groupedMessages = useMemo(
    () => messageGroupReducer(messages),
    [messages]
  );

  useEffect(
    () =>
      subscribe("receive-message", (data) => {
        if (data.message.conversationBaseId !== conversationBaseId) {
          return;
        }

        if (translateMode === 'off') {
          dispatch({ type: "ADD_MESSAGE", message: data.message });
        } else if (translateMode === 'auto' || translateMode === 'original-translation') {
          const messageLanguage = data.message.language || "en";
          const normalizedMessageLang = messageLanguage.split('-')[0];
          const normalizedTargetLang = effectiveTranslationLanguage.split('-')[0];
          const needsTranslation = normalizedMessageLang !== normalizedTargetLang;

          if (needsTranslation) {
            translationService
              .translateMessage(conversationBaseId, data.message.id, normalizedTargetLang)
              .then((translatedMessage) => {
                dispatch({ type: "ADD_MESSAGE", message: translatedMessage });
              })
              .catch((error) => {
                console.error('[useMessages] Translation failed:', error);
                dispatch({ type: "ADD_MESSAGE", message: data.message });
              });
          } else {
            dispatch({ type: "ADD_MESSAGE", message: data.message });
          }
        } else {
          dispatch({ type: "ADD_MESSAGE", message: data.message });
        }
      }),
    [conversationBaseId, subscribe, effectiveTranslationLanguage, translateMode, translationService]
  );

  React.useEffect(
    () =>
      subscribe("conversation-assigned", (message) => {
        if (conversationBaseId === message.conversation.id) {
          fetch();
        }
      }),
    [subscribe, conversationBaseId, fetch]
  );

  useEffect(
    () =>
      subscribe("delete-attachment", (data) => {
        if (data.conversationBaseId !== conversationBaseId) {
          return;
        }

        dispatch({
          type: "DELETE_ATTACHMENT",
          messageId: data.messageId,
          attachmentId: data.attachmentId
        });
      }),
    [conversationBaseId, subscribe]
  );

  return {
    messages,
    groupedMessages,
    loadingMessages,
    loadMoreMessages
  };
}
