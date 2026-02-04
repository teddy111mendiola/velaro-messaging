import React from "react";
import useConversationBase from "@/hooks/useConversationBase";
import { UnassignedConversation } from "./UnassignedConversation";
import useMessages from "./hooks/useMessages";
import ConversationBaseProvider from "@/providers/ConversationBaseProvider";
import AssignedConversation from "./AssignedConversation";
import MessagesProvider from "@/providers/MessagesProvider";
import ExitedConversation from "./ExitedConversation";
import { Call, Conversation, ConversationBase, Message } from "@/types";
import AssignedCall from "../Call/AssignedCall";
import { UnassignedCall } from "../Call/UnassignedCall";
import MissedConversation from "./MissedConversation";
import useConversationIdFromRoute from "@/hooks/useConversationFromRoute";
import MessengerConversationBaseLayout from "./MessengerConversationBaseLayout";

export default function ConversationController() {
  const conversationBaseId = useConversationIdFromRoute();
  console.log("conversationBaseId", conversationBaseId);

  return (
    <ConversationBaseProvider conversationBaseId={conversationBaseId}>
      <ConditionalMessagesProvider>
        <MessengerConversationBaseLayout>
          <ConversationContent />
        </MessengerConversationBaseLayout>
      </ConditionalMessagesProvider>
    </ConversationBaseProvider>
  );
}

function ConditionalMessagesProvider({
  children
}: {
  children: React.ReactNode;
}) {
  const { conversationBase } = useConversationBase();
  switch (conversationBase.type) {
    case "Call":
      return <>{children}</>;
    case "Conversation":
      return <MessagesProvider>{children}</MessagesProvider>;
    default:
      throw new Error("Unsupported conversation base type");
  }
}

function ConversationContent() {
  const { conversationBase } = useConversationBase();

  const { messages } = useMessages();

  const conversation = conversationBase as Conversation;
  const call = conversationBase as Call;
  const isCall = conversationBase.type === "Call";
  const joined = conversation.contactStatus === "Joined";
  const showPostChatForCall = call.callState === "Completed";

  //always just show MissedConversation if missed regardless of if convo or call
  if (conversation.status === "Missed") {
    return <MissedConversation />;
  }

  //break out early for calls that have completed
  if (showPostChatForCall) {
    return <ExitedConversation />;
  }

  // Auto-resolved conversations should stay in chat (not redirect)
  // Only manual "End Chat" should redirect to ExitedConversation
  const isAutoResolved = conversation.status === "Resolved" && conversation.resolvedReason === "Auto-Closed";

  if (joined || isCall || isAutoResolved) {
    return handleJoinedConvo(conversationBase, messages);
  }

  //fallback to exited if not joined and not a call
  return <ExitedConversation />;
}

function handleJoinedConvo(
  conversationBase: ConversationBase,
  messages: Message[]
) {
  const hasMessages = messages.length > 0;
  const isAssigned = conversationBase.assignedUser !== null;
  const isCall = conversationBase.type === "Call";
  if (isAssigned) {
    return isCall ? <AssignedCall /> : <AssignedConversation />;
  } else {
    return isCall ? <UnassignedCall /> : <UnassignedConversation />;
  }
}
