import React, { useMemo } from "react";

type ConversationStatus = "Open" | "Resolved" | "Missed" | "Abandoned";

type InboxStatus =
  | "New"
  | "Open"
  | "Auto Closed"
  | "Resolved"
  | "Contact Exited";

interface Props {
  conversationStatus: ConversationStatus;
  contactStatus: "Joined" | "Exited";
  resolvedReason: "Agent-Closed" | "Auto-Closed" | "Bot-Closed";
}

const statusStyles: Record<InboxStatus, string> = {
  New: "bg-cornflower-blue-500 text-cornflower-blue-50 font-medium",
  Open: "bg-cornflower-blue-100 text-cornflower-blue-900 font-normal",
  "Contact Exited": "bg-slate-200 text-slate-700 font-normal",
  "Auto Closed": "bg-slate-200 text-slate-700 font-normal",
  Resolved: "bg-success-green-100 text-success-green-900 font-normal"
};

export default function InboxStatus(props: Props) {
  const inboxStatus: InboxStatus = useMemo(() => {
    if (props.conversationStatus === "Resolved") {
      if (props.resolvedReason === "Auto-Closed") {
        return "Auto Closed";
      }
      return "Resolved";
    } else if (props.contactStatus === "Exited") {
      return "Contact Exited";
    } else if (props.conversationStatus === "Open") {
      return "Open";
    } else {
      //We get here if the status is "Missed" and don't have a way to handle it.
      //It appears in past conversations at "New" status, but there is no way for an agent to access it.
      //Going to make it contact exited for now.
      return "Contact Exited";
    }
  }, [props.contactStatus, props.conversationStatus, props.resolvedReason]);

  return (
    <div
      className={`px-[4px] py-[2px] rounded-md text-xs ${statusStyles[inboxStatus]}`}
    >
      {inboxStatus}
    </div>
  );
}
