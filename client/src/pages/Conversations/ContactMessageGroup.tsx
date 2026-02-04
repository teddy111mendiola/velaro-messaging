import React from "react";
import { ContactMessageGroupType } from "@/reducers/messageGroupReducer";
import { Avatar } from "@velaro/velaro-component-lib/";
import SafeMarkdown from "@/components/SafeMarkdown";
import FormattedTime from "./FormattedTime";
import { ConversationSource } from "@/types";
import ImageContainer from "./ImageContainer";
import MessageItem from "./MessageItem";
import MessageFileItem from "./MessageFileItem";
import MessageAttachments from "./MessageAttachments";
import useConversationSourceLabel from "@/hooks/useConversationSourceLabel";

interface Props {
  item: ContactMessageGroupType;
  conversationSource: ConversationSource;
  onImageLoad(): void;
}

export default function ContactMessageGroup(props: Props) {
  const getSourceLabel = useConversationSourceLabel();

  const conversationSourceLabel = getSourceLabel(props.conversationSource);

  return (
    <div className="flex max-w-full overflow-hidden my-4">
      <div className="mr-4 flex-none">
        <Avatar
          name={props.item.contact?.name}
          url={props.item.contact?.picture}
          size={40}
        />
      </div>
      <div className="flex-1 overflow-hidden">
        {props.item.messages.map((message) => (
          <div
            key={message.id}
            className="flex flex-col items-start max-w-full"
          >
            {message.text && (
              <MessageItem className="pr-24">
                <div className="bg-slate-gray-100 dark:bg-stone-200 dark:text-slate-gray-100 rounded-md rounded-bl-2xl p-4">
                  <div className="flex text-slate-gray-400 text-xs mb-1">
                    <div className="mr-2">via {conversationSourceLabel}</div>
                    <div>
                      <FormattedTime isoDate={message.timestamp} />
                    </div>
                  </div>
                  <div className="whitespace-pre-wrap break-words">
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
        ))}
      </div>
    </div>
  );
}
