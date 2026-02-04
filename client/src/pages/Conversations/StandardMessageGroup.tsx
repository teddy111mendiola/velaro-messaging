import React from "react";
import {
  ContactMessageGroupType,
  UserMessageGroupType
} from "@/reducers/messageGroupReducer";
import { Avatar } from "@velaro/velaro-component-lib/";
import SafeMarkdown from "@/components/SafeMarkdown";
import FormattedTime from "./FormattedTime";
import { ConversationSource } from "@/types";
import MessageItem from "./MessageItem";
import MessageAttachments from "./MessageAttachments";
import { format } from "date-fns";
import FormattedDate from "./FormattedDate";
import formatDisplayDate from "@/helpers/formatDisplayDate";
import useConversationSourceLabel from "@/hooks/useConversationSourceLabel";
import useTranslateMode from "@/hooks/useTranslateMode";

interface Props {
  item: ContactMessageGroupType | UserMessageGroupType;
  conversationSource: ConversationSource;
  onImageLoad(): void;
}

export default function StandardMessageGroup(props: Props) {
  const getSourceLabel = useConversationSourceLabel();
  const conversationSourceLabel = getSourceLabel(props.conversationSource);
  const { translateMode } = useTranslateMode();

  return (
    <div className="flex flex-col justify-start items-start w-full overflow-hidden ">
      {props.item.messages.map((message) => (
        <div
          key={message.id}
          className="flex flex-row justify-start items-start w-full overflow-hidden py-4 "
        >
          {message.contact && (
            <div className="mr-4 h-12 flex flex-col">
              <Avatar
                name={message.contact.displayName}
                url={message.contact.picture}
                size={32}
              />
            </div>
          )}
          {message.user && (
            <div className="mr-4 h-10 flex flex-col">
              <Avatar
                name={message.user.name}
                url={message.user.picture}
                size={32}
              />
            </div>
          )}
          <div className="flex-1 overflow-hidden">
            <div
              key={message.id}
              className="flex flex-col items-start max-w-full"
            >
              {message.text && (
                <MessageItem className="pr-24">
                  <div className=" dark:bg-stone-200 dark:text-slate-gray-100 rounded-md rounded-bl-2xl ">
                    <div className="flex text-slate-gray-600 text-xs font-normal font-['Rubik'] items-center">
                      {message.contact && (
                        <div className="mr-2">
                          {message.contact.displayName}
                        </div>
                      )}
                      {message.user != null && (
                        <div className="mr-2">{message.user.name}</div>
                      )}
                      <div className="flex flex-row text-slate-600 text-xs leading-none ml-1 mr-2 whitespace-nowrap overflow-hidden text-ellipsis">
                        Via {conversationSourceLabel} -{" "}
                        {formatDisplayDate(message.timestamp)}
                      </div>
                    </div>
                    <div className="whitespace-pre-wrap break-words text-sm font-normal text-slate-gray-800 mt-1">
                      {translateMode === 'original-translation' && message.originalText ? (
                        <>
                          <div className="message-original">
                            <SafeMarkdown text={message.originalText} />
                          </div>
                          <div className="message-translated text-slate-600 text-sm mt-2 pt-2 border-t border-slate-200">
                            <SafeMarkdown text={message.text} />
                          </div>
                        </>
                      ) : (
                        <SafeMarkdown text={message.text} />
                      )}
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
