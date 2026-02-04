import { defaultInboxFilters, defaultInboxState } from "@/constants";
import { InboxAction } from "@/reducers/inboxReducer";
import { ConversationBaseListItem, InboxContent, InboxSettings } from "@/types";
import React from "react";

interface Props {
  state: InboxContent;
  dispatch: React.Dispatch<InboxAction>;
  setSettings(settings: InboxSettings): void;
  settings: InboxSettings;
  groupedConversations: Record<string, ConversationBaseListItem[]>;
  loadMoreConversations(): void;
  loading: boolean;
  searchQuery: string;
  setSearchQuery(query: string): void;
}

const InboxContext = React.createContext<Props>({
  state: defaultInboxState,
  dispatch: () => {},
  setSettings: () => {},
  settings: {
    sortBy: "newest",
    filters: defaultInboxFilters,
    selectedTab: "mine",
    groupBy: "none"
  },
  groupedConversations: {},
  loadMoreConversations: () => {},
  loading: false,
  searchQuery: "",
  setSearchQuery: (query: string) => {}
});

export default InboxContext;
