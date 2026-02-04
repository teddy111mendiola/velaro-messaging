import React from "react";
import InvitationsContext from "@/context/InvitationsContext";

export default function useInvitations() {
  return React.useContext(InvitationsContext);
}
