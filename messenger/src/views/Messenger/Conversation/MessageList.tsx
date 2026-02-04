import React, { useMemo } from "react";
import useBottomScroll from "@/hooks/useBottomScroll";
import useInfiniteScroll from "@/hooks/useInfiniteScroll";
import MessageListItem from "./MessageListItem";
import useMessages from "./hooks/useMessages";
import useSubscribe from "@/hooks/useSubscribe";
import useConnection from "@/hooks/useConnection";
import MessageQuickReplies from "./MessageQuickReplies";
import useApi from "@/hooks/useApi";
import { useSendMessage } from "./hooks/useSendMessage";
import ArrowDown from "@velaro/velaro-shared/src/svg/stroke-icons/arrow-down.svg?react";
import useConversationBase from "@/hooks/useConversationBase";
import useSiteSettings from "@/hooks/useSiteSettings";
import useChatWindow from "@/hooks/useChatWindow";

interface Sentiment {
  agentSentimentEnabled: boolean;
  botSentimentEnabled: boolean;
}

interface Props {
  quickReplies: string[];
  setQuickReplies: React.Dispatch<React.SetStateAction<string[]>>;
}

export default function MessageList({ quickReplies, setQuickReplies }: Props) {
  const { conversationBase: conversation } = useConversationBase();
  const { groupedMessages, loadMoreMessages } = useMessages();
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  const messageContainer = React.useRef<HTMLDivElement>(null);
  const { currentlyAtBottom, scrollToBottom } =
    useBottomScroll(messageContainer);
  const subscribe = useSubscribe();
  const [isTyping, setsIsTyping] = React.useState(false);
  const [typeEllipsis, setTypeEllipsis] = React.useState("");
  const [messageStatus, setMessageStatus] = React.useState<string>("");
  const { disconnectDetected } = useConnection();
  const [currentTimestamp, setCurrentTimestamp] = React.useState<number>(0);
  const { dispatch } = useMessages();
  const { settings } = useSiteSettings();
  const api = useApi();

  const sendMessage = useSendMessage({
    api,
    conversationBaseId: conversation.id,
    dispatchMessage: dispatch
  });

  function onClickQuickReply(quickReply: string) {
    sendMessage(quickReply);
    setQuickReplies([]);
  }

  useInfiniteScroll(messageContainer, groupedMessages, loadMoreMessages);

  // Scroll to the bottom when the messages array changes as long
  // as the container was already scrolled to the bottom.

  function DayTimestamp(timestamp: number) {
    const timestampDate = new Date(timestamp);
    const diffDays = new Date().getDate() - timestampDate.getDate();
    const diffMonths = new Date().getMonth() - timestampDate.getMonth();
    const diffYears = new Date().getFullYear() - timestampDate.getFullYear();
    if (diffYears === 0 && diffDays === 0 && diffMonths === 0) {
      return "Today";
    } else if (diffYears === 0 && diffDays === 1) {
      return "Yesterday";
    } else {
      return new Date(timestamp).toLocaleDateString();
    }
  }

  React.useEffect(() => {
    if (currentlyAtBottom) {
      scrollToBottom();
    }
  }, [groupedMessages, scrollToBottom, currentlyAtBottom]);

  // Force scrollbar to the bottom if the conversationBaseId changes.

  React.useEffect(() => {
    scrollToBottom();
  }, [scrollToBottom]);

  React.useEffect(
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

  const contactTalkedLast = useMemo(
    () =>
      groupedMessages[groupedMessages.length - 1]?.messageType === "contact",
    [groupedMessages]
  );

  React.useEffect(
    () =>
      subscribe("message-read", (data) => {
        if (Number(data) === conversation.id && contactTalkedLast) {
          setMessageStatus("Read");
        }
      }),
    [conversation.id, contactTalkedLast, subscribe]
  );

  React.useEffect(() => {
    if (contactTalkedLast) {
      setMessageStatus("Delivered");
      return;
    }
    setMessageStatus("");
  }, [contactTalkedLast]);

  //Simulate typing an ellipsis to be used when visitor is typing
  React.useEffect(() => {
    if (!isTyping) {
      return;
    }
    const timeout = setTimeout(() => {
      setTypeEllipsis("...".slice(0, typeEllipsis.length + 1));
      if (typeEllipsis.length === 3) {
        setTypeEllipsis("");
      }
    }, 600);
    return () => clearTimeout(timeout);
  }, [isTyping, typeEllipsis]);

  React.useEffect(() => {
    if (groupedMessages.length === 0) {
      return;
    }
    if (
      groupedMessages[groupedMessages.length - 1].timestamp !== currentTimestamp
    ) {
      setCurrentTimestamp(
        groupedMessages[groupedMessages.length - 1].timestamp
      );
    }
  }, [currentTimestamp, groupedMessages]);

  return (
    <div
      ref={messageContainer}
      className="grouped-messages h-full flex flex-col overflow-y-auto px-3"
    >
      <div className="mt-auto">
        {groupedMessages.map((groupedMessage, index) => (
          <div key={index}>
            <div className="flex flex-row justify-center self-center object-center text-center text-gray-500 text-xs gap-x-1">
              <div>{DayTimestamp(groupedMessage.timestamp) + " " + "at"}</div>
              {new Date(groupedMessage.timestamp).toLocaleString("en-US", {
                hour: "numeric",
                minute: "numeric",
                hour12: true
              })}
            </div>
            <MessageListItem
              groupedMessage={groupedMessage}
              onImageLoad={() => {
                if (currentlyAtBottom) {
                  scrollToBottom();
                }
              }}
              agentSentimentEnabled={settings.enableContactSentimentAgents}
              botSentimentEnabled={settings.enableContactSentimentBots}
            />
          </div>
        ))}
        {conversation.status === "Open" && (
          <MessageQuickReplies
            quickReplies={quickReplies}
            onClick={onClickQuickReply}
            onLoad={() => {
              if (currentlyAtBottom) {
                scrollToBottom();
              }
            }}
          />
        )}

        <div className="flex flex-row relative">
          {isTyping && styleConfig.showAgentTyping && (
            <div className="flex text-sm">
              {conversation.assignedUser?.name + " is typing" + typeEllipsis}
            </div>
          )}
          {styleConfig.showAgentMessageStatus && (
            <div className="text-slate-gray-400 flex ml-auto text-sm">
              {messageStatus}
            </div>
          )}
          {disconnectDetected && (
            <div className="text-slate-gray-400 flex ml-auto">
              {"Connection lost, attempting to reconnect" + typeEllipsis}
            </div>
          )}
        </div>
        {!currentlyAtBottom && (
          <div className="sticky bottom-5 flex justify-end pr-3">
            <button
              // className="bg-white border border-blue text-blue px-4 py-2 rounded-full"
              className="border p-3 rounded-full"
              style={{
                backgroundColor: styleConfig.backgroundColor,
                borderColor: styleConfig.backgroundColor
              }}
              onClick={() => scrollToBottom()}
            >
              {/* Scroll to Bottom */}
              <ArrowDown className="text-white" />
            </button>
          </div>
        )}
      </div>
    </div>
  );
}
