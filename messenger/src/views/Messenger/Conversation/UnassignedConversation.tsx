import React, { useMemo } from "react";
import Header from "@/components/Header";
import MessageForm from "./MessageForm";
import MessageList from "./MessageList";
import useMessages from "./hooks/useMessages";
import IconDefaultQueueLogo from "@/icons/IconDefaultQueueLogo";
import useConversationBase from "@/hooks/useConversationBase";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import { Conversation } from "@/types";
import { EndChatActionButton } from "@/components/EndChatActionButton";
import useChatWindow from "@/hooks/useChatWindow";
import useVisitorCobrowse from "@/hooks/useCobrowse";
import CobrowseInfoBar from "@/components/CobrowseInfoBar";

export function UnassignedConversation() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;
  const styleConfig = chatWindow.styleConfig;
  const { conversationBase } = useConversationBase();
  const { groupedMessages } = useMessages();
  const cobrowse = useVisitorCobrowse();

  const conversation = conversationBase as Conversation;
  const showExitChatButton = useMemo(
    () =>
      conversationBase.status === "Open" &&
      conversation.contactStatus === "Joined",
    [conversationBase.status, conversation.contactStatus]
  );

  return (
    <>
      <div className="flex-none">
        <Header logo="none" conversationId={conversationBase.id}>
          <div className="flex">
            <HeaderLandingLink />
            <div className="content-center">
              <div className="text-sm font-medium">In Queue</div>
            </div>
          </div>
        </Header>
      </div>
      <CobrowseInfoBar
        show={cobrowse.isRecording}
        onStopSharing={cobrowse.stopCobrowse}
        className="mx-3"
      />
      <div className="flex-1 animated overflow-hidden fade-in">
        <div className="shadow m-5 p-5 rounded-xl bg-white justify-center">
          {styleConfig.queueGraphicUrl && (
            <div className="flex justify-center w-full">
              <img
                src={styleConfig.queueGraphicUrl}
                alt="logo"
                className="w-28 h-28 items-center mb-2 justify-center"
              />
            </div>
          )}
          {/* {languageConfig.connectingAnimation && (
            <Player
              src={languageConfig.connectingAnimation}
              background="transparent"
              style={{ width: "91px", height: "91px" }}
              loop
              autoplay
            ></Player>
          )} */}
          {languageConfig.connectingAnimation == "" && (
            <div className="flex justify-center pb-3">
              <IconDefaultQueueLogo />
            </div>
          )}
          <div className="justify-center text-center font-semibold">
            {languageConfig.connectingMessage}
          </div>
          <div className="justify-center text-center">
            {languageConfig.connectingSubmessage}
          </div>
        </div>
        {groupedMessages.length > 0 && (
          <div className="justify-center">
            {/* <div className="text-center content-center self-center justify-center items-center just w-full">
              {languageConfig.connectingMessageLog}
            </div> */}
            <MessageList quickReplies={[]} setQuickReplies={() => {}} />
          </div>
        )}
      </div>
      {conversationBase.status === "Resolved" && conversationBase.resolvedReason !== "Auto-Closed" && (
        <div className="pb-4 text-center">
          This conversation has been resolved.
        </div>
      )}
      <div className="py-2 flex justify-center items-center gap-x-4">
        {showExitChatButton && <EndChatActionButton />}
      </div>
      {conversationBase.status === "Open" && (
        <div className="flex-none">
          <MessageForm setQuickReplies={() => {}} />
        </div>
      )}
    </>
  );
}
