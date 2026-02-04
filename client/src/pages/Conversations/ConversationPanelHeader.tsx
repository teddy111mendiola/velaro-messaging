import { ConversationBase } from "@/types";
import React from "react";
import useConversationSourceLabel from "@/hooks/useConversationSourceLabel";
import formatDisplayDate from "@/helpers/formatDisplayDate";
import InboxStatus from "./InboxStatus";
import Checkbox from "./Transcripts/Checkbox";

interface Props {
  hideAngle?: boolean;
  expanded: boolean;
  onClick?(): void;
  setTopic(topic: string): void;
  conversation: ConversationBase;
  selected: boolean;
  selectConvoModeEnabled: boolean;
}

export default function ConversationPanelHeader(props: Props) {
  let bgClass =
    "bg-blue-50 dark:bg-stone-400 dark:text-white rounded-t hover:bg-blue-100";
  let angleClassName = "ml-1 transition fa-solid fa-angle-down";

  if (props.expanded) {
    angleClassName += " rotate-180";
    bgClass = "bg-blue-50 dark:bg-stone-400 dark:text-white hover:bg-blue-100";
  }

  const getSourceLabel = useConversationSourceLabel();
  const conversationSourceLabel = getSourceLabel(props.conversation.source);

  function renderSentiment() {
    if (!props.conversation.sentiment) {
      return null;
    }

    let icon;

    switch (props.conversation.sentiment) {
      case "positive":
        icon = (
          <i className="w-6 fa-solid fa-face-smile text-success-green-500"></i>
        );
        break;
      case "negative":
        icon = (
          <i className="w-6 fa-solid fa-face-frown text-crimson-red-500"></i>
        );
        break;
      default:
        icon = <i className="w-6 fa-solid fa-face-meh text-yellow-500"></i>;
        break;
    }

    return (
      <div className="flex items-center">
        {icon}
        <span>{props.conversation.sentiment}</span>
      </div>
    );
  }

  return (
    <div className="relative p-4 flex flex-col items-left text-left w-full rounded-lg text-slate-gray-600 bg-white gap-2">
      {props.selectConvoModeEnabled && (
        <div className="absolute -top-3 -left-2">
          <Checkbox onClick={() => {}} checked={props.selected} />
        </div>
      )}
      <div className="flex flex-row text-sm" style={{ width: "100%" }}>
        <div className="flex flex-row flex-wrap items-center w-full justify-between h-6">
          <div className="flex justify-between w-full items-center">
            <div className="flex flex-row text-slate-600 text-xs leading-none ml-1 mr-2 whitespace-nowrap overflow-hidden text-ellipsis">
              Via {conversationSourceLabel} -{" "}
              {formatDisplayDate(props.conversation.startTimestamp)}
            </div>
            <div className="flex">
              {props.conversation.assignedUser?.name != null &&
                props.conversation.assignedUser.name != "" && (
                  <div className="h-6 mr-2 p-1 rounded outline outline-1 outline-offset-[-1px] justify-center items-center gap-2 inline-flex text-center text-slate-600 text-xs font-normal whitespace-nowrap">
                    {props.conversation.assignedUser.name}
                  </div>
                )}
              {props.conversation.assignedBotName != null &&
                props.conversation.assignedBotName != "" && (
                  <div className="h-6 mr-2 p-1 rounded outline outline-1 outline-offset-[-1px] justify-center items-center gap-2 inline-flex text-center text-slate-600 text-xs font-normal whitespace-nowrap">
                    {props.conversation.assignedBotName}
                  </div>
                )}
              <div>
                <InboxStatus
                  conversationStatus={props.conversation.status}
                  contactStatus={props.conversation.contactStatus}
                  resolvedReason={props.conversation.resolvedReason}
                />
              </div>
            </div>
          </div>
        </div>
      </div>
      <div className="flex flex-row whitespace-nowrap overflow-hidden overflow-ellipsis w-full">
        <div className="text-sm font-medium text-slate-800 mr-1">Subject:</div>
        <input
          type="text"
          className="items-center block w-full h-6 pl-0 text-slate-600 text-sm font-normal leading-none input bg-transparent border-transparent focus:bg-white focus:dark:bg-slate-gray-500 hover:bg-white hover:dark:bg-slate-gray-500 hover:border-cornflower-blue-50 "
          required
          value={props.conversation.topic}
          onChange={(e) => props.setTopic(e.currentTarget.value)}
        />
      </div>
      <div
        className="flex flex-row items-center justify-center text-center"
        style={{ width: "10%" }}
      >
        <div className="flex flex-row items-center justify-center text-center w-full"></div>
        {/* <div className="flex items-center w-28">
            <i className="w-6 fa-solid fa-user-group"></i>
            <span>[group]</span>
          </div> */}

        {renderSentiment()}
      </div>
      <div className="flex flex-row">
        <button
          className={`flex flex-row items-center justify-center"`}
          onClick={props.onClick}
        >
          <div className="flex text-cornflower-blue-500 text-sm font-medium font-['Rubik'] leading-none items-center">
            View
            <i className={angleClassName}></i>
          </div>
        </button>
      </div>
    </div>
  );
}
