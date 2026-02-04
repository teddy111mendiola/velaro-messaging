import useChatWindow from "@/hooks/useChatWindow";
import IconArrowCircleRight from "@/icons/IconArrowCircleRight";
import React from "react";
import { Link } from "react-router-dom";

export default function StartWebConversationWidget() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;

  return (
    <div>
      <Link className="no-underline" to="/conversation/start">
        <div className="start-web-conversation-widget m-5 p-5 flex rounded-xl bg-white border border-slate-gray-300">
          <div
            className="flex flex-col w-3/4"
            //style={{ font: languageConfig.font }}
          >
            <div className="font-semibold text-sm">
              {languageConfig.startTitle}
            </div>
            <div className="text-slate-gray-500 text-sm">
              {languageConfig.startSubtitle1}
            </div>
            <div className="text-slate-gray-500 text-sm">
              {languageConfig.startSubtitle2}
            </div>
          </div>
          <div className="flex flex-col ml-auto justify-center ">
            <div className="ml-auto-scale-x-100">
              <IconArrowCircleRight className="hover:fill-cornflower-blue-500 fill-slate-gray-400" />
            </div>
          </div>
        </div>
      </Link>
    </div>
  );
}
