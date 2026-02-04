import React from "react";
import Header from "@/components/Header";
import DefaultFooter from "@/components/DefaultFooterContent";
import ChannelsWidget from "../Landing/ChannelsWidget";
import StartFacebookWidget from "../Landing/StartFacebookWidget";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import useChatWindow from "@/hooks/useChatWindow";

export default function FacebookStart() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;

  return (
    <div className="conversation-start h-full w-full flex flex-col bg-slate-gray-100">
      <div className="flex-none">
        <Header logo="none">
          <div className="flex">
            <HeaderLandingLink />
            <div className="flex flex-col justify-center">
              <div className="text-lg font-semibold">
                {languageConfig.facebookTitle}
              </div>
              <div>
                <div>{languageConfig.facebookSubTitle}</div>
              </div>
            </div>
          </div>
        </Header>
      </div>
      <div className="flex-1 h-full bg-slate-gray-100 relative animated fade-in">
        <div className="justify-center text-center my-5 font-normal text-slate-500 font-rubik text-sm">
          {languageConfig.facebookResponseTime}
        </div>
        <StartFacebookWidget />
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
