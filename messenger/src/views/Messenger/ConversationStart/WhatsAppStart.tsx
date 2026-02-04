import React from "react";
import Header from "@/components/Header";
import DefaultFooter from "@/components/DefaultFooterContent";
import StartWhatsAppWidget from "../Landing/StartWhatsAppWidget";
import ChannelsWidget from "../Landing/ChannelsWidget";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import useChatWindow from "@/hooks/useChatWindow";

export default function WhatsAppStart() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;

  return (
    <div className="conversation-start h-full w-full flex flex-col bg-slate-gray-100">
      <div className="flex-none">
        <Header logo="none">
          <div className="flex">
            <HeaderLandingLink />
            <div className="content-center">
              <div className="text-lg font-semibold">
                {languageConfig.whatsAppTitle}
              </div>
              <div>
                <div className="text-sm">{languageConfig.whatsAppSubTitle}</div>
              </div>
            </div>
          </div>
        </Header>
      </div>
      <div className="flex-1 h-full bg-slate-gray-100 relative animated fade-in">
        <div className="text-sm font-normal justify-center text-center my-4 text-slate-gray-500">
          {languageConfig.whatsAppResponseTime}
        </div>
        <StartWhatsAppWidget />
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
