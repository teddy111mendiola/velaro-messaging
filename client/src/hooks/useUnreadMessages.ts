import React from "react";
import UnreadMessagesContext from "@/context/UnreadMessagesContext";

export default function useUnreadMessages() {
  return React.useContext(UnreadMessagesContext);
}
