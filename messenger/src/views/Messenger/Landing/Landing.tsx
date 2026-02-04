import React from "react";
import DefaultHeaderContent from "@/components/DefaultHeaderContent";
import Header from "@/components/Header";
import Widgets from "./Widgets";
import DefaultFooter from "@/components/DefaultFooterContent";
import useChatWindow from "@/hooks/useChatWindow";

export default function Landing() {
  const chatWindow = useChatWindow();

  return (
    <div className="landing flex flex-col h-full bg-slate-gray-100 rounded-2xl">
      <div className="flex-none">
        <Header logo={chatWindow.styleConfig?.logoUrl}>
          <DefaultHeaderContent />
        </Header>
      </div>
      <div className="flex-1 h-full bg-slate-gray-100">
        <Widgets />
      </div>
      <div>
        <DefaultFooter />
      </div>
    </div>
  );
}
