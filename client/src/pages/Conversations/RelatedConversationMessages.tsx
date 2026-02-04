import { ConversationSource } from "@/types";
import React from "react";
import MessageGroupItem from "./MessageGroupItem";
import { MessageGroupItemType } from "@/reducers/messageGroupReducer";

interface Props {
  groupedMessages: MessageGroupItemType[];
  conversationSource: ConversationSource;
}

export default function RelatedConversationMessages({
  groupedMessages,
  conversationSource
}: Props) {
  return (
    <div>
      {groupedMessages.map((item, index) => {
        return (
          <MessageGroupItem
            key={index}
            item={item}
            conversationSource={conversationSource}
            onImageLoad={() => {}}
          />
        );
      })}
    </div>
  );
}
