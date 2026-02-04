import { ConversationBase } from "@/types";
import React, { useEffect } from "react";
import RelatedConversation from "./RelatedConversation";

interface Props {
  conversations: ConversationBase[];
  updateRelatedConvo(convo: Partial<ConversationBase>, convoId: number): void;
  ready(): void;
  selectConversation(conversationId: number): void;
  selectedConversations: number[];
  selectConvoModeEnabled: boolean;
}

export default function RelatedConversations({
  conversations,
  updateRelatedConvo,
  ready,
  selectConversation,
  selectedConversations,
  selectConvoModeEnabled
}: Props) {
  useEffect(() => {
    if (conversations.length === 0) {
      ready();
    }
  }, [conversations, ready]);

  function onReady(i: number) {
    if (i === conversations.length - 1) {
      ready();
    }
  }

  if (conversations.length === 0) {
    return null;
  }

  return (
    <div className="w-full bg-slate-gray-100 flex-col justify-end items-center gap-6 inline-flex">
      {conversations.map((c, i) => (
        <RelatedConversation
          key={c.id}
          conversation={c}
          updateRelatedConvo={updateRelatedConvo}
          ready={() => onReady(i)}
          selectConversation={selectConversation}
          selectedConversations={selectedConversations}
          selectConvoModeEnabled={selectConvoModeEnabled}
        />
      ))}
    </div>
  );
}
