import React from "react";
import { RootContext } from "@/context/RootContext";

export default function useContactId() {
  const context = React.useContext(RootContext);

  return {
    contactId: context.contactId,
    setContactId: context.setContactId
  };
}
