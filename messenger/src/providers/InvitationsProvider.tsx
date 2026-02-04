import InvitationsContext from "@/context/InvitationsContext";
import useApi from "@/hooks/useApi";
import useFrameVisibility from "@/hooks/useFrameVisibility";
import useMessenger from "@/hooks/useMessenger";
import { Invitation, InvitationStatus } from "@/types";
import React, { useCallback, useEffect, useState } from "react";

export default function InvitationsProvider(props: {
  children: React.ReactNode;
}) {
  const [invitation, setInvitation] = useState<Invitation | undefined>();
  const [invitationStatus, setInvitationStatus] =
    useState<InvitationStatus>("loading");
  const [waitingForTimeOnPage, setWaitingForTimeOnPage] = useState(true); //waiting for the time on page rule to be met
  const [waitTimer, setWaitTimer] = useState<NodeJS.Timeout | null>(null);
  const { frameVisibility, setFrameVisibility } = useFrameVisibility();
  const api = useApi();
  const { sendMessage, addListener, removeListener } = useMessenger();

  const canShowInvite =
    invitation &&
    frameVisibility === "minimized" &&
    invitationStatus === "displaying";
  const showInvite = canShowInvite && !waitingForTimeOnPage;

  const postInteraction = useCallback(
    (interaction: "Click" | "Close") => {
      api.messaging.post(`Messenger/Invitation/interact`, {
        invitationId: invitation!.id,
        interactionType: interaction
      });
    },
    [api.messaging, invitation]
  );

  useEffect(() => {
    if (frameVisibility === "maximized" && invitationStatus === "displaying") {
      postInteraction("Click");
      setInvitationStatus("closed");
    }
  }, [frameVisibility, invitationStatus, postInteraction, setInvitationStatus]);

  useEffect(() => {
    if (!canShowInvite) {
      if (waitTimer) {
        clearTimeout(waitTimer);
      }
      return;
    }

    if (!invitation.timeOnPageSeconds) {
      setWaitingForTimeOnPage(false);
      return;
    }

    if (!waitTimer) {
      const timeout = setTimeout(() => {
        setWaitingForTimeOnPage(false);
      }, invitation.timeOnPageSeconds * 1000);
      setWaitTimer(timeout);
    }

    return () => {
      if (waitTimer) {
        clearTimeout(waitTimer);
      }
    };
  }, [canShowInvite, invitation, waitTimer]);

  const fetch = useCallback(async () => {
    if (frameVisibility != "minimized") {
      setInvitationStatus("closed");
      return;
    }

    if (invitationStatus != "loading" || invitation) {
      return;
    }

    const response = await api.messaging.get(`Messenger/Invitation`);
    let invite: Invitation | undefined;
    if (response.status === 200) {
      invite = (await response.json()) as Invitation;
      setInvitation(invite);
    }

    if (!invite) {
      setInvitationStatus("no-invite");
    } else {
      setInvitationStatus((prev) => (prev === "loading" ? "displaying" : prev));
    }
  }, [api.messaging, frameVisibility, invitation, invitationStatus]);

  useEffect(() => {
    fetch();
  }, [fetch]);

  useEffect(() => {
    function onClickInvitation() {
      postInteraction("Click");
      setInvitationStatus("closed");
      setFrameVisibility("maximized");
    }

    function onCloseInvitation() {
      postInteraction("Close");
      setInvitationStatus("closed");
    }

    function onInvitationInteraction(event: MessageEvent) {
      if (event.data.message === "invitationClick") {
        onClickInvitation();
      } else if (event.data.message === "invitationClose") {
        onCloseInvitation();
      }
    }

    addListener(onInvitationInteraction);
    return () => {
      removeListener(onInvitationInteraction);
    };
  }, [addListener, postInteraction, removeListener, setFrameVisibility]);

  useEffect(() => {
    if (showInvite) {
      sendMessage({
        message: "invitation",
        invitation: invitation
      });
    } else {
      sendMessage({
        message: "invitation",
        invitation: null
      });
    }
  }, [invitation, sendMessage, showInvite]);

  return (
    <InvitationsContext.Provider
      value={{ invitation, invitationStatus, setInvitationStatus }}
    >
      {props.children}
    </InvitationsContext.Provider>
  );
}
