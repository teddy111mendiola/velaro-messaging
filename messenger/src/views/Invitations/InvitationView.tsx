import React, { useEffect, useState } from "react";
import { BubbleInvitation, Invitation } from "@/types";
import BubbleInvitationFrame from "./Bubble/BubbleInvitationFrame";
import useMessenger from "@/hooks/useMessenger";

export default function InvitationView() {
  const [invitation, setInvitation] = useState<Invitation | null>(null);
  const { addListener, removeListener, sendMessage } = useMessenger();

  useEffect(() => {
    function receiveInvitation(event: MessageEvent) {
      if (event.data.message !== "invitation") {
        return;
      }
      setInvitation(event.data.invitation);
    }

    addListener(receiveInvitation);
    return () => {
      removeListener(receiveInvitation);
    };
  }, [addListener, removeListener]);

  function onClickInvitation() {
    sendMessage({ message: "invitationClick" });
    setInvitation(null);
  }

  function onCloseInvitation() {
    sendMessage({ message: "invitationClose" });
    setInvitation(null);
  }

  if (!invitation) {
    return null;
  }

  switch (invitation.type) {
    case "bubble":
      return (
        <BubbleInvitationFrame
          clickInvitation={onClickInvitation}
          closeInvitation={onCloseInvitation}
          invitation={invitation as BubbleInvitation}
        />
      );
    default:
      throw new Error(`Unknown invitation type: ${invitation.type}`);
  }
}
