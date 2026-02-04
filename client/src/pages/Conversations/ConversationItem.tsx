import React, { useMemo } from "react";
import { NavLink } from "react-router-dom";
import { ConversationBaseListItem } from "@/types";
import { Avatar } from "@velaro/velaro-component-lib/";
import useUnreadMessages from "@/hooks/useUnreadMessages";
import useConversationSourceLabel from "@/hooks/useConversationSourceLabel";
import format from "date-fns/format";
import { useDate } from "@/hooks/useDate";
import IconAutomation from "@/icons/IconAutomation";
import useTranslations from "@/hooks/useTranslations";
import IconClockStopwatch from "@/icons/IconClockStopwatch";
import InboxStatus from "./InboxStatus";
import formatDisplayDate from "@/helpers/formatDisplayDate";

interface Props {
  conversation: ConversationBaseListItem;
}

export default function ConversationItem({ conversation }: Props) {
  const translation = useTranslations();

  const unreadMessages = useUnreadMessages();
  const unreadMessageCount = unreadMessages.getCount(conversation.id);
  const { date } = useDate();

  const getSourceLabel = useConversationSourceLabel();

  const conversationSourceLabel = getSourceLabel(conversation.source);

  const hasUnreadMessages = unreadMessageCount > 0;

  function FormattedDate({ isoDate }: { isoDate: string }) {
    const date = new Date(isoDate);
    const now = new Date();
    const formattedDays = parseInt(format(date, "yyMMdd"));
    const formattedNowDays = parseInt(format(now, "yyMMdd"));
    const translation = useTranslations();
    if (formattedDays === formattedNowDays) {
      return <>{translation.key("today")}</>;
    }
    if (formattedNowDays - formattedDays === 1) {
      return <>{translation.key("yesterday")}</>;
    }
    const str = format(date, "MM-dd-yy");
    return <>{str}</>;
  }

  function FormattedWaitTime(currentDate: Date, isoDate: string) {
    const date = new Date(isoDate);
    const now = currentDate;
    const duration = now.getTime() - date.getTime();
    let hours = Math.floor(duration / 3600000);
    let minutes = Math.round(((duration % 86400000) % 3600000) / 60000);
    let minutesText = " " + translation.key("minutes");
    let hoursText = " " + translation.key("hours");
    if (minutes === 1) {
      minutesText = " " + translation.key("minute");
    }
    if (hours === 1) {
      hoursText = " " + translation.key("hour");
    }
    if (minutes === 60) {
      hours++;
      minutes = 0;
    }
    if (hours <= 0) {
      return translation.key("waiting") + " " + minutes + minutesText;
    }
    return (
      translation.key("waiting") +
      " " +
      hours +
      hoursText +
      " " +
      minutes +
      minutesText
    );
  }

  function FormattedUnassignTime(
    isoDate: string,
    unassign: number,
    currentDate: Date
  ) {
    const date = new Date(isoDate);
    const expirationDate = date.getTime() + unassign * 60000;
    const now = currentDate;
    const duration = expirationDate - now.getTime();
    const hours = Math.floor(duration / 3600000);
    const minutes = Math.round(((duration % 86400000) % 3600000) / 60000);
    let minutesText = " " + translation.key("minutes");
    let hoursText = " " + translation.key("hours");
    if (minutes === 1) {
      minutesText = " " + translation.key("minute");
    }
    if (hours === 1) {
      hoursText = " " + translation.key("hour");
    }
    if (hours <= 0) {
      return (
        translation.key("conversation_will_be_unassigned") +
        " " +
        minutes +
        minutesText
      );
    }
    return (
      translation.key("conversation_will_be_unassigned") +
      " " +
      hours +
      hoursText +
      minutes +
      minutesText
    );
  }

  const navLink = useMemo(() => {
    switch (conversation.type) {
      case "Conversation":
        return `/conversations/${conversation.id}`;
      case "Call":
        return `/conversations/${conversation.id}`;
      default:
        return `/conversations/${conversation.id}`;
    }
  }, [conversation.id, conversation.type]);

  return (
    <NavLink
      key={conversation.id}
      to={navLink}
      className={({ isActive }) =>
        isActive
          ? "flex bg-cornflower-blue-50 dark:bg-stone-200 border-b"
          : "flex border-b dark:border-stone-100"
      }
    >
      <div className="flex w-full py-4 pl-1 pr-5 text-slate-gray-800 dark:text-white">
        <div className="flex items-start mr-2 pt-5 min-w-3">
          {hasUnreadMessages && (
            <div className="w-2 h-2 bg-cornflower-blue-500 rounded-full" />
          )}
        </div>
        <div className="flex flex-col w-full overflow-hidden">
          <div className="flex overflow-hidden">
            <div className="mr-3">
              <Avatar
                url={conversation.contactPic}
                name={conversation.contactName}
                size={38}
              />
            </div>
            <div
              className={`text-sm min-w-0 ${
                hasUnreadMessages ? "font-medium" : ""
              }`}
            >
              <div>{conversation.contactName}</div>
              <div className="whitespace-nowrap overflow-hidden text-ellipsis min-w-0">
                {conversation.lastMessageText}
              </div>
            </div>
          </div>
          <div className="flex flex-row mt-3">
            <div
              className={`text-xs text-slate-gray-600 whitespace-nowrap overflow-hidden text-ellipsis ${
                hasUnreadMessages ? "font-medium" : ""
              }`}
            >
              Via {conversationSourceLabel} •{" "}
              {formatDisplayDate(
                conversation.lastMessageTimestamp || conversation.startTimestamp
              )}
            </div>
            <div className="flex justify-end ml-auto">
              {((conversation.automationJobId &&
                conversation.automationJobStatus === "in_progress") ||
                (conversation.workflowJobId &&
                  conversation.workflowJobStatus === "in_progress")) && (
                <div
                  className="flex flex-col p-[2px] bg-zinc-200 text-grape-500 rounded font-semibold mr-1"
                  style={{ fontSize: 12 }}
                  title="Bot Conversation"
                  //title={translation.key("ongoing_bot_conversation")}
                >
                  <IconAutomation className="h-5 w-5" />
                </div>
              )}
              {((conversation.automationJobId &&
                conversation.automationJobStatus !== "in_progress") ||
                (conversation.workflowJobId &&
                  conversation.workflowJobStatus !== "in_progress")) &&
                !conversation.assignedUserId && (
                  <div
                    className="flex flex-col p-[2px] bg-zinc-200 text-grape-500 rounded font-semibold mr-1"
                    style={{ fontSize: 12 }}
                    title="Bot Conversation"
                    // title={translation.key("prior_bot_conversation")}
                  >
                    <IconAutomation className="h-5 w-5" />
                  </div>
                )}
              {conversation.assignedUserId &&
                !conversation.firstResponseTimestamp &&
                !conversation.unassignWarningTimestamp &&
                conversation.assignmentStatus === "Assigned" &&
                conversation.status !== "Resolved" && (
                  <div
                    className="flex flex-col p-[2px] bg-amber-100 text-sweet-orange-600 rounded justify-center mr-1"
                    style={{ fontSize: 12 }}
                    title={FormattedWaitTime(date, conversation.startTimestamp)}
                  >
                    <IconClockStopwatch className="h-5 w-5" />
                  </div>
                )}
              {conversation.assignedUserId &&
                conversation.unassignWarningTimestamp &&
                conversation.assignmentStatus === "Assigned" &&
                conversation.status !== "Resolved" && (
                  <div
                    className="flex p-[2px] bg-amber-100 text-sweet-orange-600 rounded justify-center mr-1"
                    style={{ fontSize: 12 }}
                    title={FormattedUnassignTime(
                      conversation.unassignWarningTimestamp,
                      conversation.unassignTime,
                      date
                    )}
                  >
                    <IconClockStopwatch className="h-5 w-5" />
                  </div>
                )}
              <div className="whitespace-nowrap">
                <InboxStatus
                  conversationStatus={conversation.status}
                  contactStatus={conversation.contactStatus}
                  resolvedReason={conversation.resolvedReason}
                />
              </div>
            </div>
          </div>
        </div>
      </div>
    </NavLink>
  );
}
