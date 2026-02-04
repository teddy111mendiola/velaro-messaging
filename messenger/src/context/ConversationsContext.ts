import { ConversationListItem } from "@/types";
import React from "react";

interface Props {
  loadingConversations: boolean;
  joinedConversations: ConversationListItem[];
  recentConversations: ConversationListItem[];
  channels: string[];
  setRecentConversations: React.Dispatch<
    React.SetStateAction<ConversationListItem[]>
  >;
}

const ConversationsContext = React.createContext<Props>({
  loadingConversations: true,
  joinedConversations: [],
  recentConversations: [],
  channels: [],
  setRecentConversations: () => {}
});

export default ConversationsContext;
