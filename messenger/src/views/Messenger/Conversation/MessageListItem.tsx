import { Avatar } from "@velaro/velaro-component-lib/";
import SafeMarkdown from "@/components/SafeMarkdown";
import { GroupedMessage } from "@/types";
import React from "react";
import MessageAttachments from "./MessageAttachments";
import MessageItem from "./MessageItem";
import IconFormstackLogo from "@/icons/IconFormstackLogo";
import { getContrastedColor } from "@/util";
import ThumbsMenu from "./ThumbsMenu";
import useApi from "@/hooks/useApi";
import useChatWindow from "@/hooks/useChatWindow";
import MessageContent from "./MessageContent";

interface Props {
  groupedMessage: GroupedMessage;
  onImageLoad(): void;
  agentSentimentEnabled: boolean;
  botSentimentEnabled: boolean;
}

function openLink(url: string | undefined) {
  if (!url) return;
  window.open(url, "_blank");
}

export default function MessageListItem(props: Props) {
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  const isContact = props.groupedMessage.messageType === "contact";
  const isSystem = props.groupedMessage.messageType === "system";
  const isLink = props.groupedMessage.messageType === "link";
  const isBot = props.groupedMessage.messageType === "bot";
  const isAgent = props.groupedMessage.messageType === "user";
  const isAutoResponse = props.groupedMessage.isAutoResponse;
  const [currentTimestamp, setCurrentTimestamp] = React.useState<number>(0);

  const api = useApi();

  function DayTimestamp(timestamp: number) {
    const timestampDate = new Date(timestamp);
    const diffDays = new Date().getDate() - timestamp;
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

  if (isAutoResponse) {
    return (
      <div className="my-8 mx-14">
        <div className="bg-gray-800 text-white p-3 rounded-t">
          Auto Response
        </div>
        <div className="bg-white p-3 rounded-b">
          {props.groupedMessage.messages.map((message) => (
            <div key={message.id}>
              <SafeMarkdown text={message.text} />
            </div>
          ))}
        </div>
      </div>
    );
  }

  if (isLink) {
    return (
      <div className="py-4 flex flex-col items-center justify-center">
        {props.groupedMessage.messages.map((message, i) => (
          <div key={i}>
            <button key={message.id} onClick={() => openLink(message.link)}>
              <div
                className="flex flex-row px-4 text-xs items-center font-semibold border-2 rounded-md border-slate-gray-300 p-2 gap-2 my-2"
                style={{ color: "#2fbf71" }}
              >
                <div className="h-10 w-8 pt-1">
                  <IconFormstackLogo />
                </div>
                <div className="justify-center items-center">
                  {message.text}
                </div>
              </div>
            </button>
          </div>
        ))}
      </div>
    );
  }

  if (isSystem) {
    const visibleMessages = props.groupedMessage.messages.filter(
      (message) => !message.text?.startsWith("Translation language changed")
    );

    if (visibleMessages.length === 0) {
      return null;
    }

    return (
      <div className="my-4">
        {visibleMessages.map((message) => (
          <div className="py-2 text-center text-sm" key={message.id}>
            <SafeMarkdown text={message.text} />
          </div>
        ))}
      </div>
    );
  }

  return (
    <div className="grouped-message-item">
      <div
        className={`flex pt-2 items-start ${
          isContact ? "flex-row-reverse" : "flex-row"
        }`}
      >
        <div className="image-wrapper flex-none">
          {!isContact && (
            <Avatar
              url={props.groupedMessage.picture}
              name={props.groupedMessage.name}
              size="2.5rem"
            />
          )}
        </div>
        <div className="grouped-message-wrapper flex flex-col min-w-0 mx-3">
          {!isContact && props.groupedMessage.name && (
            <div className="text-xs text-slate-gray-600 font-medium mb-1 px-1">
              {props.groupedMessage.name}
            </div>
          )}
          {props.groupedMessage.messages.map((message, i) => (
            <div className="flex flex-col content-center" key={i}>
              {message.text && (
                <>
                  <MessageItem
                    className={`${
                      isContact ? "text-right pl-10" : "text-left pr-10"
                    }`}
                  >
                    <div className="inline-block max-w-full">
                      <div
                        className={`px-3 py-2 text-left ${
                          isContact
                            ? "rounded-t-2xl rounded-bl-2xl"
                            : "rounded-tr-2xl rounded-b-2xl"
                        }`}
                        style={{
                          backgroundColor: isContact
                            ? styleConfig.backgroundColor
                            : "white",
                          color: isContact
                            ? styleConfig.useContrastedColorBody
                              ? getContrastedColor(styleConfig.backgroundColor)
                              : styleConfig.bodyTextColor
                            : "black"
                        }}
                      >
                        <MessageContent message={message} isContact={isContact} styleConfig={styleConfig} />
                      </div>
                      {isBot && props.botSentimentEnabled && (
                        <div className="thumbs-menu">
                          <ThumbsMenu
                            messageId={message.id}
                            currentThumb={message.contactSentiment}
                          />
                        </div>
                      )}
                      {isAgent && props.agentSentimentEnabled && (
                        <div className="thumbs-menu">
                          <ThumbsMenu
                            messageId={message.id}
                            currentThumb={message.contactSentiment}
                          />
                        </div>
                      )}
                    </div>
                  </MessageItem>
                </>
              )}
              <MessageAttachments
                attachments={message.attachments}
                onImageLoad={props.onImageLoad}
              />
            </div>
          ))}
        </div>
      </div>
    </div>
  );
}
