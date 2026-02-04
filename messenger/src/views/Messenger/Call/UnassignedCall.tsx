import React, { useState } from "react";
import { Player } from "@lottiefiles/react-lottie-player";
import Header from "@/components/Header";
import IconDefaultQueueLogo from "@/icons/IconDefaultQueueLogo";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import useConversationBase from "@/hooks/useConversationBase";
import useChatWindow from "@/hooks/useChatWindow";

export function UnassignedCall() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;
  const { conversationBase: call } = useConversationBase();
  return (
    <>
      <div className="flex-none">
        <Header logo="none">
          <div className="flex">
            <HeaderLandingLink />
            <div className="content-center">
              <div className="text-sm font-medium">
                {languageConfig.connectingTitle}
              </div>
              <div className="text-sm">{languageConfig.connectingSubtitle}</div>
            </div>
          </div>
        </Header>
      </div>
      <div className="flex-1 animated overflow-hidden fade-in">
        <div className="shadow m-5 p-5 rounded-xl bg-white justify-center">
          {languageConfig.connectingAnimation && (
            <Player
              src={languageConfig.connectingAnimation}
              background="transparent"
              style={{ width: "91px", height: "91px" }}
              loop
              autoplay
            ></Player>
          )}
          {languageConfig.connectingAnimation == "" && (
            <div className="flex justify-center pb-3">
              <IconDefaultQueueLogo />
            </div>
          )}
          <div className="justify-center text-center font-semibold">
            {languageConfig.connectingMessage}
          </div>
          <div className="justify-center text-center">
            Connecting you to the next available agent. Your call will begin
            shortly.
          </div>
        </div>
      </div>
      {call.status === "Resolved" && (
        <div className="pb-4 text-center">This call has been resolved.</div>
      )}
      {call.status === "Open" && (
        <div className="pb-4 text-center">The call will begin shortly.</div>
      )}
    </>
  );
}
