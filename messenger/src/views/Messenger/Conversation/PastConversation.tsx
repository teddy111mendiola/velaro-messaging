import Header from "@/components/Header";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import useConversationIdFromRoute from "@/hooks/useConversationFromRoute";
import ConversationBaseProvider from "@/providers/ConversationBaseProvider";
import MessagesProvider from "@/providers/MessagesProvider";
import React from "react";
import ChattingWith from "./ChattingWith";
import MessageList from "./MessageList";
import useConversationBase from "@/hooks/useConversationBase";
import { Conversation } from "@/types";
import AssignedCall from "../Call/AssignedCall";
import MessengerConversationBaseLayout from "./MessengerConversationBaseLayout";

export default function PastConversation() {
  const conversationBaseId = useConversationIdFromRoute();
  return (
    <ConversationBaseProvider conversationBaseId={conversationBaseId}>
      <MessengerConversationBaseLayout>
        <PastConversationContent />
      </MessengerConversationBaseLayout>
    </ConversationBaseProvider>
  );
}

function PastConversationContent() {
  const { conversationBase } = useConversationBase();
  if (conversationBase.type === "Call") {
    return <AssignedCall />;
  }

  const conversation = conversationBase as Conversation;
  return (
    <MessagesProvider>
      <div className="flex-none">
        <Header logo="none" conversationId={conversationBase.id}>
          <div className="flex">
            <div className="flex items-center">
              <HeaderLandingLink />
            </div>
            <div>
              <ChattingWith profile={conversation.assignedUser} />
            </div>
          </div>
        </Header>
      </div>
      <div className="flex-1 animated overflow-hidden fade-in">
        <MessageList quickReplies={[]} setQuickReplies={() => {}} />
      </div>
    </MessagesProvider>
  );
}
