import React, {
  useCallback,
  useEffect,
  useMemo,
  useReducer,
  useRef,
  useState
} from "react";
import MessagesContext from "@/context/MessagesContext";
import useConversationBase from "@/hooks/useConversationBase";
import useApi from "@/hooks/useApi";
import useConnection from "@/hooks/useConnection";
import useSounds from "@/hooks/useSounds";
import useSubscribe from "@/hooks/useSubscribe";
import messageListReducer from "@/reducers/messageListReducer";
import { HubConnectionState } from "@microsoft/signalr";
import { useDisplayLanguage } from "./DisplayLanguageProvider";
import { TranslationService } from "@/services/TranslationService";

export default function MessagesProvider(props: { children: React.ReactNode }) {
  const { conversationBase } = useConversationBase();
  if (!conversationBase?.id === undefined) {
    throw new Error("conversationBaseId is required");
  }

  const cancel = useRef(false);
  const [messages, dispatch] = useReducer(messageListReducer, []);
  const [loadingMessages, setLoadingMessages] = useState(true);
  const subscribe = useSubscribe();
  const { connection } = useConnection();
  const { displayLanguage, setDisplayLanguage, translateMode } = useDisplayLanguage();

  const [conversationFullyLoaded, setConversationFullyLoaded] = useState(false);

  const api = useApi();
  const translationService = useMemo(() => new TranslationService(api.messaging), [api]);

  const { playSound } = useSounds();

  // Track contact messages for language detection
  const contactMessageCount = useRef(0);
  const hasDetectedLanguage = useRef(false);

  useEffect(() => {
    if (conversationBase.contactLanguage && !hasDetectedLanguage.current) {
      console.log(`Initializing display language from contact: ${conversationBase.contactLanguage}`);
      setDisplayLanguage(conversationBase.contactLanguage);
      hasDetectedLanguage.current = true;
    }
  }, [conversationBase.contactLanguage, setDisplayLanguage]);

  useEffect(
    () =>
      subscribe("receive-message", async (data) => {
        console.log("receive-message:", data);

        if (data.message.conversationBaseId !== conversationBase.id) {
          return;
        }

        dispatch({
          type: "ADD_MESSAGE",
          message: data.message,
          tempId: data.tempId
        });

        // Auto-detect language from customer messages
        if (data.message.type === "contact" && !hasDetectedLanguage.current) {
          contactMessageCount.current += 1;

          // After 2 customer messages, detect language
          if (contactMessageCount.current >= 2 && data.message.text) {
            try {
              const { language, confidence } = await translationService.detectLanguage(data.message.text);

              // Only update if confidence is high enough (>= 0.5)
              if (confidence >= 0.5) {
                console.log(`Detected customer language: ${language} (confidence: ${confidence})`);
                await translationService.updateContactLanguage(language);
                setDisplayLanguage(language);
                hasDetectedLanguage.current = true;

                // Reload messages with detected language if translation is on
                if (translateMode === 'auto' || translateMode === 'original-translation') {
                  const url = `Messenger/Conversations/${conversationBase.id}/Messages?language=${language}`;
                  const response = await api.messaging.get(url);
                  if (response.ok) {
                    dispatch({ type: "SET_MESSAGES", messages: await response.json() });
                  }
                }
              }
            } catch (error) {
              console.error("Failed to detect language:", error);
            }
          }
        }

        if (data.message.type !== "contact") {
          playSound();
        }
      }),
    [conversationBase.id, playSound, subscribe, translationService, translateMode, api, displayLanguage]
  );

  useEffect(
    () =>
      subscribe("delete-attachment", (data) => {
        if (data.conversationBaseId !== conversationBase.id) {
          return;
        }

        dispatch({
          type: "DELETE_ATTACHMENT",
          messageId: data.messageId,
          attachmentId: data.attachmentId
        });
      }),
    [conversationBase.id, subscribe]
  );

  // Handle language change from agent - reload messages with new language
  useEffect(
    () =>
      subscribe("language-changed", async (data) => {
        console.log("language-changed:", data);

        if (data.language) {
          // Update the display language to the new language set by the agent
          setDisplayLanguage(data.language);
          hasDetectedLanguage.current = true;

          // Reload messages with the new language
          const url = `Messenger/Conversations/${conversationBase.id}/Messages?language=${data.language}`;
          const response = await api.messaging.get(url);
          if (response.ok) {
            dispatch({ type: "SET_MESSAGES", messages: await response.json() });
          }
        }
      }),
    [conversationBase.id, subscribe, api, setDisplayLanguage]
  );

  // Fetch messages after signalR connection is established
  useEffect(() => {
    console.log(
      "connection status from useMessages:",
      connection?.value?.state
    );
    if (connection === undefined) {
      return;
    }

    if (connection.value?.state !== HubConnectionState.Connected) {
      return;
    }

    cancel.current = false;

    async function fetchMessages() {
      setConversationFullyLoaded(false);

      // Build URL with language parameter
      // Always use displayLanguage (browser language or manually selected) for translations
      let url = `Messenger/Conversations/${conversationBase.id}/Messages`;
      if (displayLanguage) {
        url += `?language=${displayLanguage}`;
      }

      const response = await api.messaging.get(url);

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
  }, [api, connection, conversationBase.id, displayLanguage]);

  // Exposed method to load more messages as the user scrolls up.

  const loadMoreMessages = useCallback(async () => {
    if (conversationFullyLoaded) {
      return;
    }

    const lastMessage = messages[0];

    if (!lastMessage) {
      return;
    }

    // Build URL with language parameter
    // Always use displayLanguage (browser language or manually selected) for translations
    let url = `Messenger/Conversations/${conversationBase.id}/Messages?lastMessageId=${lastMessage.id}`;
    if (displayLanguage) {
      url += `&language=${displayLanguage}`;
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
  }, [api, messages, conversationBase.id, conversationFullyLoaded, displayLanguage]);

  const groupedMessages = useMemo(() => {
    const arr = [];

    let currentGroup = null;

    for (const message of messages) {
      const {
        id,
        contact,
        user,
        bot,
        timestamp,
        type,
        isAutoResponse,
        contactSentiment
      } = message;

      const messageSender = bot || user || contact;

      if (
        currentGroup === null ||
        currentGroup.messageType !== type ||
        timestamp - currentGroup.messages[0].timestamp >= 300000
      ) {
        currentGroup = {
          id,
          contact,
          user,
          bot,
          timestamp,
          messages: [message],
          senderId: messageSender?.id,
          name: messageSender?.name,
          picture: messageSender?.picture,
          isAutoResponse,
          messageType: type,
          contactSentiment
        };
        arr.push(currentGroup);
      } else {
        currentGroup.messages.push(message);
      }
    }

    return arr;
  }, [messages]);

  return (
    <MessagesContext.Provider
      value={{
        messages,
        groupedMessages,
        loadingMessages,
        loadMoreMessages,
        dispatch
      }}
    >
      {props.children}
    </MessagesContext.Provider>
  );
}
