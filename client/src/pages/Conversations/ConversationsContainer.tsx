import * as React from "react";
import useMessages from "../../hooks/useMessages";
import MessageGroupItem from "./MessageGroupItem";
import useBottomScroll from "../../hooks/useBottomScroll";
import RelatedConversations from "./RelatedConversations";
import { ConversationBase } from "@/types";
import useRelatedConversations from "@/hooks/useRelatedConversations";
import ConversationPanelHeader from "./ConversationPanelHeader";
import useApi from "@/hooks/useApi";
import useSubscribe from "@/hooks/useSubscribe";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";
import MessageForm from "./MessageForm";
import useTranslations from "@/hooks/useTranslations";
import { useCallback, useEffect, useRef, useState } from "react";
import { LoadingSpinner } from "@velaro/velaro-component-lib";
import useTranscript from "@/hooks/useTranscript";
import EndConversationSeparator from "./EndConversationSeparator";
import ChatUpdateMessageGroup from "./ChatUpdateMessageGroup";
import { UpdateStatus } from "./ChatUpdateMessageGroup";

interface Props {
  conversation: ConversationBase;
  updateTopic(topic: string): void;
}

//the conversations container shows the selected conversation as well as the previous/next 25 chats this contact has had
export default function ConversationsContainer({
  conversation,
  updateTopic
}: Props) {
  const {
    pastConversations,
    futureConversations,
    updateRelatedConversation,
    loading
  } = useRelatedConversations(conversation.id);

  const conversationsContainer = useRef<HTMLDivElement>(null);
  const conversationContainer = useRef<HTMLDivElement>(null);

  const { messages, groupedMessages, loadingMessages } = useMessages(
    conversation.id
  );

  const isOpen = conversation.status === "Open";

  const { currentlyAtBottom, scrollToBottom } = useBottomScroll(
    conversationsContainer
  );

  const {
    addOrRemoveConversation,
    selectedConversations,
    selectConvoModeEnabled,
    setSelectConvoModeEnabled
  } = useTranscript();

  const api = useApi();
  const toastAlert = useToastAlert();
  const translation = useTranslations();

  const setTopic = useCallback(
    (topic: string, convoId: number) => {
      async function handleSubmit() {
        const resp = await api.messaging.put(`Conversations/${convoId}`, {
          topic
        });

        if (resp.ok) {
          updateTopic(topic);
        } else {
          toastAlert.displayToast(
            Severity.Error,
            "An unexpected error occurred"
          );
        }
      }
      handleSubmit();
    },
    [api.messaging, toastAlert, updateTopic]
  );
  const [expanded, setExpanded] = useState(true);
  const subscribe = useSubscribe();
  const [isTyping, setsIsTyping] = useState(false);
  const [typeEllipsis, setTypeEllipsis] = useState("");

  const [pastConvosReady, setPastConvosReady] = useState(false);
  const [futureConvosReady, setFutureConvosReady] = useState(false);
  // todo: infinite scroll is pretty much broken now that we're loading
  // past conversations on top of the current conversation. have to find
  // a solution to that problem.

  //useInfiniteScroll(messageContainer, messages, loadMoreMessages);

  // Scroll to the bottom when the messages array changes as long
  // as the container was already scrolled to the bottom.

  useEffect(() => {
    setSelectConvoModeEnabled(false);
  }, [setSelectConvoModeEnabled]);

  useEffect(() => {
    if (!pastConvosReady || !futureConvosReady) {
      return;
    }

    if (!conversationContainer.current) {
      console.error("Conversation container is null when scrolling into view");
      return;
    }

    conversationContainer.current.scrollIntoView({
      block: isOpen ? "end" : "start"
    });
  }, [futureConvosReady, isOpen, pastConvosReady]);

  useEffect(() => {
    if (currentlyAtBottom) {
      scrollToBottom();
    }
  }, [messages, scrollToBottom, currentlyAtBottom, pastConversations.length]);

  useEffect(
    () =>
      subscribe("is-typing", (data) => {
        if (Number(data) === conversation.id) {
          setsIsTyping(true);
          const timer = setTimeout(() => {
            setsIsTyping(false);
          }, 3000);
          return () => clearTimeout(timer);
        }
      }),
    [conversation.id, subscribe]
  );

  //Simulate typing an ellipsis to be used when visitor is typing
  useEffect(() => {
    if (!isTyping) {
      return;
    }
    const timeout = setTimeout(() => {
      setTypeEllipsis("...".slice(0, typeEllipsis.length + 1));
      if (typeEllipsis.length === 3) {
        setTypeEllipsis("");
      }
    }, 400);
    return () => clearTimeout(timeout);
  }, [isTyping, typeEllipsis]);

  if (loading || loadingMessages) {
    return (
      <div className="w-full h-full flex justify-center items-center">
        <LoadingSpinner />
      </div>
    );
  }

  return (
    <div className="flex flex-col h-full bg-slate-gray-100">
      <div
        ref={conversationsContainer}
        className="overflow-y-auto flex-1 flex flex-col"
      >
        <div className="flex flex-col grow px-4 pt-4 gap-2">
          <div className="flex-grow" />
          <RelatedConversations
            conversations={pastConversations}
            updateRelatedConvo={updateRelatedConversation}
            ready={() => setPastConvosReady(true)}
            selectConversation={addOrRemoveConversation}
            selectedConversations={selectedConversations}
            selectConvoModeEnabled={selectConvoModeEnabled}
          />
          <div
            ref={conversationContainer}
            className="bg-white dark:bg-stone-300 gap-2 rounded-lg my-5 border-cornflower-blue-500 border-2"
            onClick={() => addOrRemoveConversation(conversation.id)}
          >
            <ConversationPanelHeader
              conversation={conversation}
              expanded={expanded}
              onClick={() => setExpanded(!expanded)}
              hideAngle
              setTopic={(topic) => setTopic(topic, conversation.id)}
              selected={selectedConversations.includes(conversation.id)}
              selectConvoModeEnabled={selectConvoModeEnabled}
            />
            {expanded && (
              <div className="p-4">
                {groupedMessages.map((item, index) => (
                  <MessageGroupItem
                    key={index}
                    item={item}
                    conversationSource={conversation.source}
                    onImageLoad={() => {}}
                  />
                ))}
                <div className={isTyping ? "visible" : "invisible"}>
                  {conversation.contact.displayName +
                    " " +
                    translation.key("is_typing") +
                    typeEllipsis}
                </div>
                {conversation.status == "Resolved" &&
                  conversation.resolvedReason == "Agent-Closed" && (
                    <>
                      <EndConversationSeparator />
                      <div className=" flex items-center justify-center text-slate-gray-500 text-xs">
                        <ChatUpdateMessageGroup
                          conversation={conversation}
                          status={UpdateStatus.Resolved}
                        />
                      </div>
                    </>
                  )}
                {conversation.status == "Resolved" &&
                  conversation.resolvedReason == "Auto-Closed" && (
                    <>
                      <EndConversationSeparator />
                      <div className=" flex items-center justify-center text-slate-gray-500 text-xs">
                        <ChatUpdateMessageGroup
                          conversation={conversation}
                          status={UpdateStatus.AutoClosed}
                        />
                      </div>
                    </>
                  )}
                {conversation.status == "Resolved" &&
                  conversation.resolvedBy == null &&
                  conversation.resolvedReason == null && (
                    <>
                      <EndConversationSeparator />
                      <div className=" flex items-center justify-center text-slate-gray-500 text-xs">
                        <ChatUpdateMessageGroup
                          conversation={conversation}
                          status={UpdateStatus.Resolved}
                        />
                      </div>
                    </>
                  )}
              </div>
            )}
          </div>
          <RelatedConversations
            conversations={futureConversations}
            updateRelatedConvo={updateRelatedConversation}
            ready={() => setFutureConvosReady(true)}
            selectConversation={addOrRemoveConversation}
            selectedConversations={selectedConversations}
            selectConvoModeEnabled={selectConvoModeEnabled}
          />
        </div>
      </div>
      <div
        className={`message-form-wrapper p-5 bg-slate-gray-100 ${
          conversation.status === "Resolved"
            ? "opacity-50 pointer-events-none"
            : ""
        } `}
      >
        <MessageForm conversation={conversation} />
      </div>
    </div>
  );
}
