import React from "react";
import ConversationsContext from "@/context/ConversationsContext";

export default function useConversations() {
  return React.useContext(ConversationsContext);
}
