import React from "react";
import Header from "@/components/Header";
import DefaultFooter from "@/components/DefaultFooterContent";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import useChatWindow from "@/hooks/useChatWindow";

export default function Calendly() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;

  return (
    <div className="conversation-start h-full w-full flex flex-col">
      <div className="flex-none">
        <Header logo="none">
          <div className="flex">
            <HeaderLandingLink />
            <div>
              <div>
                <div className="text-lg font-semibold">
                  {languageConfig.calendlyTitle}
                </div>
                <div className="text-sm">{languageConfig.calendlySubTitle}</div>
              </div>
            </div>
          </div>
        </Header>
      </div>
      <div className="flex-1 animated overflow-hidden fade-in">
        <div className="h-full p-4">
          <div className="w-full bg-white flex"></div>
          <iframe
            className="w-full h-[600px]"
            src={languageConfig.calendlyUrl}
          />
        </div>
      </div>
      <div>
        <DefaultFooter />
      </div>
    </div>
  );
}
