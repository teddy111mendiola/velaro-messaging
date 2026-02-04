import React from "react";
import { UserMessageGroupType } from "@/reducers/messageGroupReducer";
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
  item: UserMessageGroupType;
  conversationSource: ConversationSource;
  onImageLoad(): void;
}

export default function UserMessageGroup(props: Props) {
  const getSourceLabel = useConversationSourceLabel();

  const conversationSourceLabel = getSourceLabel(props.conversationSource);

  return (
    <div className="flex flex-row-reverse max-w-full overflow-hidden my-4">
      <div className="ml-4 flex-none">
        <Avatar
          name={props.item.user.name}
          url={props.item.user.picture}
          size={40}
        />
      </div>
      <div className="flex-1 overflow-hidden">
        {props.item.messages.map((message) => (
          <div
            key={message.id}
            className="flex flex-col justify-end items-end max-w-full"
          >
            {message.text && (
              <MessageItem className="max-w-full pl-24">
                <div className="bg-cornflower-blue-100 rounded-md rounded-br-2xl p-4">
                  <div className="flex justify-end text-slate-gray-400 text-xs mb-1">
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
