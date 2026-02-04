import React, { useCallback, useState } from "react";
import Header from "@/components/Header";
import { Call, ConversationBase } from "@/types";
import ChattingWith from "../Conversation/ChattingWith";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import useConversationBase from "@/hooks/useConversationBase";

export default function AssignedCall() {
  const { conversationBase } = useConversationBase();
  const call = conversationBase as Call;

  const callStateMap: { [key: string]: string } = {
    Created: "Call will begin shortly.",
    ConnectingContact: "Call is connecting to you.",
    ConnectingAgent: "Call is connecting to the agent.",
    AgentConnected: "Call is in progress.",
    ContactMissed: "Contact did not answer the call.",
    AgentMissed: "Agent did not answer the call.",
    Completed: "Call is complete."
  };

  return (
    <>
      <div className="flex-none">
        <Header logo="none">
          <div className="flex">
            <div className="flex items-center">
              <HeaderLandingLink />
            </div>
            <div>
              <ChattingWith profile={conversationBase.assignedUser} />
            </div>
          </div>
        </Header>
      </div>
      <div className="flex pb-4 text-center h-full items-center justify-center">
        {callStateMap[call?.callState || ""] || "Unknown call state."}
      </div>
    </>
  );
}
