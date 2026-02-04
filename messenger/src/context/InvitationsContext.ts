import React from "react";
import { Invitation, InvitationStatus } from "../types";

export default React.createContext<{
  invitation?: Invitation;
  invitationStatus: InvitationStatus;
  setInvitationStatus: (status: InvitationStatus) => void;
}>({ invitationStatus: "no-invite", setInvitationStatus: () => {} });
