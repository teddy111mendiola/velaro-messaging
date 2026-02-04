import React from "react";
import InboxContext from "../context/InboxContext";

export default function useInbox() {
  return React.useContext(InboxContext);
}
