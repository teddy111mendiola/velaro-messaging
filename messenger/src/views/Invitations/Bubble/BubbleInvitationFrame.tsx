import FluidFrame from "@/components/FluidFrame/FluidFrame";
import { BubbleInvitation } from "@/types";
import React, { useEffect, useState } from "react";
import { createPortal } from "react-dom";
import IconClose from "@velaro/velaro-shared/src/icons/IconClose";

interface Props {
  invitation: BubbleInvitation;
  clickInvitation: () => void;
  closeInvitation: () => void;
}

const containerName = "velaro-invitation-container";

export default function BubbleInvitationFrame({
  invitation,
  clickInvitation,
  closeInvitation
}: Props) {
  const [messageIndex, setMessageIndex] = useState(0);
  const [containerRef, setContainerRef] = useState<HTMLDivElement | null>(null);

  useEffect(() => {
    let container = document.getElementById(
      containerName
    ) as HTMLDivElement | null;

    if (!container) {
      container = document.createElement("div");
      container.id = containerName;
      Object.assign(container.style, {
        position: "fixed",
        bottom: "100px",
        right: "20px",
        zIndex: 9999
      });
      document.body.appendChild(container);
    }

    setContainerRef(container);

    return () => {
      if (container && container.parentNode) {
        document.body.removeChild(container);
      }
    };
  }, []);

  useEffect(() => {
    const interval = setInterval(() => {
      if (messageIndex < invitation.messages.length - 1) {
        setMessageIndex(messageIndex + 1);
      } else {
        clearInterval(interval);
      }
    }, invitation.messageDelaySeconds * 1000);

    return () => {
      clearInterval(interval);
    };
  }, [invitation, messageIndex]);

  if (invitation.messages.length === 0) {
    return;
  }

  const activeMessages = invitation.messages.slice(0, messageIndex + 1);

  if (!containerRef) {
    return null;
  }

  return (
    <>
      {createPortal(
        <FluidFrame>
          <div className="z-50 flex flex-col gap-4 m-3 p-3 relative group border rounded-2xl border-transparent hover:border-gray-300 hover:bg-white hover:bg-opacity-40">
            {activeMessages.map((message, i) => (
              <div
                onClick={clickInvitation}
                className="w-64 flex items-center border border-gray-300 rounded-2xl bg-white shadow-md p-4 hover:bg-blue-100 hover:shadow-lg transition duration-300 cursor-pointer"
                key={i}
              >
                <div className="text-gray-800 font-medium break-words overflow-hidden">
                  {message}
                </div>
              </div>
            ))}
            <button
              aria-label="Close Invitation"
              onClick={closeInvitation}
              className="absolute -top-[10px] -right-[6px] w-6 h-6 hidden group-hover:inline-block cursor-pointer"
            >
              <div className="flex items-center w-6 h-6 bg-white border border-gray-300 text-gray-600 rounded-full ">
                <IconClose />
              </div>
            </button>
          </div>
        </FluidFrame>,
        containerRef
      )}
    </>
  );
}
