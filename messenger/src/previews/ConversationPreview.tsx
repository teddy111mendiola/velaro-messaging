import ConversationBaseContext from "@/context/ConversationBaseContext";
import { Conversation } from "@/types";
import AssignedConversation from "@/views/Messenger/Conversation/AssignedConversation";
import React from "react";

export default function ConversationPreview() {
  const testConversation = {
    id: 1,
    aiConversation: false,
    //endConversationButtonEnabled: false,
    transferToAgentButtonEnabled: false,
    startTimestamp: Date.now(),
    status: "Open",
    assignedUser: {
      name: "SOME NAME",
      picture: "SOME PICTURE"
    },
    submittedPostchatSurvey: false,
    type: "Conversation"
  } as Conversation;

  return (
    <ConversationBaseContext.Provider
      value={{ conversationBase: testConversation, update: () => {} }}
    >
      <AssignedConversation />
    </ConversationBaseContext.Provider>
  );
}
