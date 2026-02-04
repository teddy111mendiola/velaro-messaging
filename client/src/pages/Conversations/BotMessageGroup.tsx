import React from "react";
import { Avatar } from "@velaro/velaro-component-lib/";
import SafeMarkdown from "@/components/SafeMarkdown";
import FormattedTime from "./FormattedTime";
import { ConversationSource } from "@/types";
import MessageItem from "./MessageItem";
import MessageAttachments from "./MessageAttachments";
import useConversationSourceLabel from "@/hooks/useConversationSourceLabel";
import { BotMessageGroupType } from "@/reducers/messageGroupReducer";
import formatDisplayDate from "@/helpers/formatDisplayDate";

interface Props {
  item: BotMessageGroupType;
  conversationSource: ConversationSource;
  onImageLoad(): void;
}

export default function BotMessageGroup(props: Props) {
  const getSourceLabel = useConversationSourceLabel();

  const conversationSourceLabel = getSourceLabel(props.conversationSource);

  return (
    <div className="flex flex-col justify-start items-start w-full overflow-hidden ">
      {props.item.messages.map((message) => (
        <div
          key={message.id}
          className="flex flex-row justify-start items-start w-full overflow-hidden py-4 "
        >
          <div className="mr-4 flex-none">
            <Avatar
              name={props.item.user.name}
              url={props.item.user.picture}
              size={32}
            />
          </div>
          <div className="flex-1 overflow-hidden">
            <div
              key={message.id}
              className="flex flex-col items-start max-w-full"
            >
              {message.text && (
                <MessageItem className="pr-24">
                  <div className=" dark:bg-stone-200 dark:text-slate-gray-100 rounded-md rounded-bl-2xl ">
                    <div className="flex text-slate-600 text-xs font-normal font-['Rubik'] items-center">
                      <div className="mr-2">{message.bot?.name}</div>
                      <div className="flex flex-row text-slate-600 text-xs leading-none ml-1 mr-2 whitespace-nowrap overflow-hidden text-ellipsis">
                        Via {conversationSourceLabel} -{" "}
                        {formatDisplayDate(message.timestamp)}
                      </div>
                    </div>
                    <div className="whitespace-pre-wrap break-words text-sm font-normal text-slate-gray-800 mt-1">
                      <SafeMarkdown text={message.text} />
                    </div>
                  </div>
                </MessageItem>
              )}
              <MessageAttachments
                attachments={message.attachments}
                onImageLoad={props.onImageLoad}
              />
            </div>
          </div>
        </div>
      ))}
    </div>
  );
}
