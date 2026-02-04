import VelaroLogoGrey from "@/icons/VelaroLogoGrey";
import React from "react";
import Footer from "./Footer";
import useChatWindow from "@/hooks/useChatWindow";

export default function DefaultFooter() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;
  return (
    <Footer>
      <div className="w-full h-[14px] relative">
        <a
          href="https://velaro.com/"
          target="_blank"
          rel="noreferrer"
          className="no-underline"
        >
          <span className="flex items-center place-self-center justify-center inset-x-0 h-full">
            <div className="text-sm pr-1 pb-0.5">by</div>
            <VelaroLogoGrey className="inset-x-0 h-full"></VelaroLogoGrey>
          </span>
        </a>
        <div className="text-sm underline absolute right-4 -top-1">
          <a href={languageConfig.privacyUrl} target="_blank" rel="noreferrer">
            {languageConfig.privacyTitle}
          </a>
        </div>
      </div>
    </Footer>
  );
}
