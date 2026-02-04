import React from "react";
import { Link } from "react-router-dom";
import Header from "@/components/Header";
import useConversations from "@/hooks/useConversations";
import IconArrowCircleRight from "@/icons/IconArrowCircleRight";
import { getContrastedColor } from "@/util";
import format from "date-fns/format";
import DefaultFooter from "@/components/DefaultFooterContent";
import SendIcon from "@velaro/velaro-shared/src/svg/stroke-icons/send-01.svg?react";
import HeaderLandingLink from "@/components/HeaderLandingLink";
import { ConversationListItem } from "@/types";
import useChatWindow from "@/hooks/useChatWindow";

export default function ConversationList() {
  const chatWindow = useChatWindow();
  const styleConfig = chatWindow.styleConfig;
  const languageConfig = chatWindow.languageConfig;

  const { joinedConversations: openConversations, recentConversations } =
    useConversations();

  return (
    <div className="flex flex-col h-full w-full bg-slate-gray-100">
      <div className="flex-none">
        <Header logo="none">
          <div className="flex items-center py-0.5">
            <HeaderLandingLink />
            <div>
              <div>
                <div className="text-sm font-normal font-rubik">
                  {languageConfig.convoListTitle}
                </div>
                {/* <div className="text-sm">
                  {languageConfig.convoListSubtitle}
                </div> */}
              </div>
            </div>
          </div>
        </Header>
      </div>
      <div className="conversation-start h-full w-full flex flex-col overflow-y-auto">
        {recentConversations.map((x) => (
          <ConversationItem key={x.id} item={x} />
        ))}
      </div>

      <div className="place-self-center mt-auto pb-8">
        {openConversations.length == 0 && (
          <div className="pt-4">
            <Link
              to="/conversation/start"
              className="inline-block rounded-[8px] px-6 py-2 no-underline"
              style={{
                color: getContrastedColor(styleConfig.backgroundColor),
                background: styleConfig.backgroundColor
              }}
            >
              <div className="flex flex-row items-center text-white font-rubik text-sm font-semibold">
                New conversation <SendIcon className="ml-2 w-4 h-4" />
              </div>
            </Link>
          </div>
        )}
        {openConversations.length > 0 && (
          <div className="pt-4">
            <Link
              to={`/conversation/${openConversations[0].id}`}
              className="inline-block rounded-[8px] px-6 py-2 no-underline"
              style={{
                color: styleConfig.useContrastedColorBody
                  ? getContrastedColor(styleConfig.backgroundColor)
                  : styleConfig.bodyTextColor,
                background: styleConfig.backgroundColor
              }}
            >
              <div
                className="flex flex-row items-center text-white font-rubik text-sm font-semibold"
                style={{
                  color: styleConfig.useContrastedColorBody
                    ? getContrastedColor(styleConfig.backgroundColor)
                    : styleConfig.bodyTextColor
                }}
              >
                Continue conversation <SendIcon className="ml-2 w-4 h-4" />
              </div>
            </Link>
          </div>
        )}
      </div>
      <DefaultFooter />
    </div>
  );
}

function ConversationItem({ item }: { item: ConversationListItem }) {
  const isOpen = item.contactStatus === "Joined";
  const link = isOpen
    ? `/conversation/${item.id}`
    : `/conversation/past/${item.id}`;
  return (
    <div key={item.id} className="truncate border-b-2 bg-white flex-none">
      <Link to={link} className="no-underline">
        {
          <div className="flex p-4 ">
            <div className="flex flex-col w-3/4">
              <p className="font-semibold text-sm text-ellipsis overflow-hidden">
                {item.lastMessageText}
              </p>
              <div className="text-sm text-slate-500">
                {"Via " +
                  item.source +
                  " - " +
                  format(new Date(item.lastMessageTimestamp), "MM/dd/yy")}
              </div>
            </div>
            <div className="ml-auto place-self-center">
              <IconArrowCircleRight className="hover:fill-cornflower-blue-500 fill-slate-gray-400" />
            </div>
          </div>
        }
      </Link>
    </div>
  );
}
