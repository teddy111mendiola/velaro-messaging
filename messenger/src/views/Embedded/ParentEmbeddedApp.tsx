import React from "react";
import { ParentRootProvider } from "../../providers/ParentRootProvider";
import InvitationView from "../Invitations/InvitationView";
import FrameVisibilityProvider from "../../providers/FrameVisibilityProvider";
import { ParentMessengerProvider } from "../../providers/ParentMessengerProvider";
import ParentScreenSizeProvider from "@/providers/ParentScreenSizeProvider";

//running on the parent page
export default function EmbeddedApp() {
  return (
    <ParentRootProvider>
      <ParentScreenSizeProvider>
        <FrameVisibilityProvider>
          <ParentMessengerProvider>
            <InvitationView />
          </ParentMessengerProvider>
        </FrameVisibilityProvider>
      </ParentScreenSizeProvider>
    </ParentRootProvider>
  );
}
