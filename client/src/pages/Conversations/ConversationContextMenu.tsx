import React, { useEffect, useState } from "react";
import useApi from "@/hooks/useApi";
import { ConversationBase } from "@/types";
import IconMoreVerticalDots from "@/icons/IconMoreVerticalDots";
import IconPersonTransfer from "@/icons/IconPersonTransfer";
import IconPersonGroup from "@/icons/IconPersonGroup";
import IconExternalLink from "@/icons/IconExternalLink";
import IconArrowRefresh from "@/icons/IconArrowRefresh";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

const buttonStyle = "flex w-full items-center h-10 hover:bg-slate-gray-100";
const iconStyle = "w-14 h-5";

interface Props {
  conversation: ConversationBase;
}

export default function ConversationContextMenu(props: Props) {
  const [showPopover, setShowPopover] = useState(false);
  const api = useApi();
  const toastAlert = useToastAlert();

  useEffect(() => {
    function handleClick() {
      setShowPopover(false);
    }

    window.addEventListener("click", handleClick);

    return () => {
      window.removeEventListener("click", handleClick);
    };
  });

  async function reopenConversation() {
    const resp = await api.messaging.post(
      `Conversations/${props.conversation.id}/Reopen`
    );

    if (resp.ok) {
      // history.replace("/conversations");
      toastAlert.displayToast(Severity.Success, "Conversation Reopened");
    } else {
      // setSubmitting(false);
      toastAlert.displayToast(
        Severity.Error,
        "An unexpected error has occurred"
      );
    }
  }

  return (
    <div className="relative">
      <button
        className="h-16 w-14 flex items-center justify-center"
        onClick={(e) => {
          e.stopPropagation();
          setShowPopover(true);
        }}
      >
        <div>
          <IconMoreVerticalDots className="h-6" />
        </div>
      </button>
      {showPopover && (
        <div className="w-56 absolute right-0 shadow border bg-white rounded">
          <button className={buttonStyle}>
            <IconPersonTransfer className={iconStyle} />
            <span>Transfer</span>
          </button>
          <button className={buttonStyle}>
            <IconPersonGroup className={iconStyle} />
            <span>Assign group</span>
          </button>
          <button className={buttonStyle}>
            <IconExternalLink className={iconStyle} />
            <span>Pop out message</span>
          </button>
          {props.conversation.status === "Resolved" && (
            <button
              className={buttonStyle}
              onClick={() => reopenConversation()}
            >
              <IconArrowRefresh className={iconStyle} />
              <span>Reopen</span>
            </button>
          )}
        </div>
      )}
    </div>
  );
}
