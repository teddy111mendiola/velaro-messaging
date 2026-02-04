import React, { useCallback, useMemo } from "react";
import Header from "@/components/Header";
import MessageForm from "./MessageForm";
import MessageList from "./MessageList";
import ChattingWith from "./ChattingWith";
import useApi from "@/hooks/useApi";
import useConversationBase from "@/hooks/useConversationBase";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import { Conversation } from "@/types";
import { AgentWorkspace } from "@velaro/velaro-component-lib";
import { ActionButton } from "../../../components/ActionButton";
import { EndChatActionButton } from "@/components/EndChatActionButton";
import useQuickReplies from "./hooks/useQuickReplies";
import CobrowseInfoBar from "@/components/CobrowseInfoBar";
import useVisitorCobrowse from "@/hooks/useCobrowse";

export default function AssignedConversation() {
  const { conversationBase } = useConversationBase();
  const cobrowse = useVisitorCobrowse();

  const { quickReplies, setQuickReplies } = useQuickReplies(
    conversationBase.automationJob?.quickReplies ||
      conversationBase.workflowJob?.quickReplies
  );

  const id = conversationBase.id;
  const api = useApi();
  const transferFromAi = useCallback(async () => {
    await api.messaging.post(`Messenger/TransferFromAIToAgent/${id}`);
  }, [api.messaging, id]);

  const showAiTransferButton =
    conversationBase.aiConversation &&
    conversationBase.transferToAgentButtonEnabled &&
    conversationBase.status === "Open";

  const conversation = conversationBase as Conversation;
  const showExitChatButton = useMemo(
    () =>
      conversationBase.status === "Open" &&
      conversation.contactStatus === "Joined",
    [conversationBase.status, conversation.contactStatus]
  );
  const showMessageForm =
    conversationBase.status === "Open" && quickReplies.length === 0;
  const anyButtons = showAiTransferButton || showExitChatButton;
  return (
    <>
      <div className="flex-none">
        <Header logo="none" conversationId={conversationBase.id}>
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
      <CobrowseInfoBar
        show={cobrowse.isRecording}
        onStopSharing={cobrowse.stopCobrowse}
        className="mx-3"
      />
      {conversationBase.ivrErrorCode && (
        <div className="mx-3 mb-3 p-4 bg-red-50 border border-red-200 rounded-lg">
          <div className="flex items-start gap-2">
            <svg
              className="w-5 h-5 text-red-600 mt-0.5 flex-shrink-0"
              fill="currentColor"
              viewBox="0 0 20 20"
            >
              <path
                fillRule="evenodd"
                d="M10 18a8 8 0 100-16 8 8 0 000 16zM8.707 7.293a1 1 0 00-1.414 1.414L8.586 10l-1.293 1.293a1 1 0 101.414 1.414L10 11.414l1.293 1.293a1 1 0 001.414-1.414L11.414 10l1.293-1.293a1 1 0 00-1.414-1.414L10 8.586 8.707 7.293z"
                clipRule="evenodd"
              />
            </svg>
            <div className="flex-1">
              <h4 className="text-sm font-semibold text-red-800 mb-1">
                Call Failed
              </h4>
              <p className="text-sm text-red-700">
                {conversationBase.ivrErrorMessage}
              </p>
            </div>
          </div>
        </div>
      )}
      <div className="flex-1 animated overflow-hidden fade-in">
        <MessageList
          quickReplies={quickReplies}
          setQuickReplies={setQuickReplies}
        />
      </div>
      {conversationBase.status === "Resolved" && conversationBase.resolvedReason !== "Auto-Closed" && (
        <div className="py-2 flex justify-center items-center">
          This conversation has been resolved.
        </div>
      )}
      {anyButtons && (
        <div className="py-2 flex justify-center items-center gap-x-4">
          {showAiTransferButton && (
            <ActionButton
              onClick={transferFromAi}
              icon={AgentWorkspace}
              text={"Transfer to Agent"}
            />
          )}
          {showExitChatButton && <EndChatActionButton />}
        </div>
      )}
      {showMessageForm && <MessageForm setQuickReplies={setQuickReplies} />}
    </>
  );
}
