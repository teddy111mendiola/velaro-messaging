import React from "react";

export interface TranscriptProps {
  selectedConversations: number[];
  selectConvoModeEnabled: boolean;
  setSelectConvoModeEnabled: (enabled: boolean) => void;
  addOrRemoveConversation: (conversationId: number) => void;
  clearSelectedConversations: () => void;
}

const TranslationContext = React.createContext<TranscriptProps>({
  selectedConversations: [],
  selectConvoModeEnabled: false,
  setSelectConvoModeEnabled: () => {},
  addOrRemoveConversation: () => {},
  clearSelectedConversations: () => {}
});

export default TranslationContext;
