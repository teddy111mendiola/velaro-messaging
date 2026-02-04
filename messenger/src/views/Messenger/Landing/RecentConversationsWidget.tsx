import React from "react";
import { Link } from "react-router-dom";
import IconArrowCircleRight from "@/icons/IconArrowCircleRight";
import { getContrastedColor } from "@/util";
import useConversations from "@/hooks/useConversations";
import useChatWindow from "@/hooks/useChatWindow";

export default function RecentConversationsWidget() {
  const chatWindow = useChatWindow();
  const languageConfig = chatWindow.languageConfig;
  const styleConfig = chatWindow.styleConfig;
  const { joinedConversations } = useConversations();

  const hasJoinedConversation = joinedConversations.length > 0;
  const link = hasJoinedConversation
    ? `/conversation/${joinedConversations[0].id}`
    : "/conversation/start";

  return (
    <div>
      <div className="recent-conversation-widget border border-slate-gray-300 m-5 px-4 py-3 rounded-xl bg-white">
        <div className="flex flex-row">
          <div className="flex flex-col w-3/4">
            <div className="font-semibold text-sm">
              {languageConfig.welcomeTitle}
            </div>
            <div className="pt-1 text-slate-gray-500 font-rubik text-sm font-normal">
              {languageConfig.welcomeSubtitle}
            </div>
            <div className="pt-3">
              <Link
                to={link}
                className="inline-block rounded-[8px] px-6 py-[9px] no-underline"
                style={{
                  color: getContrastedColor(styleConfig.backgroundColor),
                  background: styleConfig.backgroundColor
                }}
              >
                <div
                  className="font-rubik text-xs font-semibold"
                  style={{
                    color: styleConfig.useContrastedColorBody
                      ? getContrastedColor(styleConfig.backgroundColor)
                      : styleConfig.bodyTextColor
                  }}
                >
                  {hasJoinedConversation
                    ? "Continue conversation"
                    : "Start new conversation"}
                </div>
              </Link>
            </div>
          </div>
          <div className="flex flex-col ml-auto justify-center">
            <Link to={`/conversations`}>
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
