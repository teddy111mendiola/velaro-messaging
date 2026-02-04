import React from "react";
import Header from "@/components/Header";
import DefaultFooter from "@/components/DefaultFooterContent";
import ChannelsWidget from "../Landing/ChannelsWidget";
import StartSmsWidget from "../Landing/StartSmsWidget";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import useChatWindow from "@/hooks/useChatWindow";

export default function SMSStart() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;

  return (
    <div className="conversation-start h-full w-full flex flex-col bg-slate-gray-100">
      <div className="flex-none">
        <Header logo="none">
          <div className="flex">
            <HeaderLandingLink />
            <div className="flex flex-col justify-center">
              <div className="flex text-lg font-semibold">
                {languageConfig.smsTitle}
              </div>
              <div className="flex">
                <div className="flex">{languageConfig.smsSubTitle}</div>
              </div>
            </div>
          </div>
        </Header>
      </div>
      <div className="flex-1 overflow-auto h-full bg-slate-gray-100 relative animated fade-in">
        <div className="justify-center text-center my-5 font-normal text-sm text-slate-gray-500 font-rubik">
          {languageConfig.smsResponseTime}
        </div>
        <StartSmsWidget />
        <div className="absolute bottom-0 w-full">
          <ChannelsWidget />
        </div>
      </div>
      <div>
        <DefaultFooter />
      </div>
    </div>
  );
}
