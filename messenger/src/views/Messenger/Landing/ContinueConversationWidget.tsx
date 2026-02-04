import React from "react";
import { Link } from "react-router-dom";
import IconArrowCircleRight from "@/icons/IconArrowCircleRight";
import useConversations from "@/hooks/useConversations";
import useChatWindow from "@/hooks/useChatWindow";

export default function ContinueConversationWidget() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;
  const { joinedConversations } = useConversations();

  return (
    <div>
      <div className="continue-conversation-widget border border-slate-gray-300 m-5 p-5 rounded-xl bg-white">
        <div className="flex">
          <div className="flex flex-col w-3/4">
            <div className="font-medium text-sm">Continue conversation</div>
            <div className="pt-1 text-slate-gray-500 font-rubik text-sm font-normal">
              {languageConfig.welcomeSubtitle}
            </div>
          </div>
          <div className="flex flex-col ml-auto justify-center">
            <Link to={`/conversation/${joinedConversations[0].id}`}>
              <div className="ml-auto">
                <IconArrowCircleRight className="hover:fill-cornflower-blue-500 fill-slate-gray-400" />
              </div>
            </Link>
          </div>
        </div>
      </div>
    </div>
  );
}
