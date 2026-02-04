import React, { useState } from "react";
import TranscriptContext from "@/context/TranscriptContext";

export default function TranscriptProvider(props: {
  children: React.ReactNode;
}) {
  const [selectedConversations, setSelectedConversations] = useState<number[]>(
    []
  );
  const [selectConvoModeEnabled, setSelectConvoModeEnabled] = useState(false);

  function addOrRemoveConversation(conversationId: number): void {
    if (selectedConversations.includes(conversationId)) {
      setSelectedConversations((prev) =>
        prev.filter((id) => id !== conversationId)
      );
    } else {
      setSelectedConversations((prev) => [...prev, conversationId]);
    }
    console.log(selectedConversations);
  }

  function clearSelectedConversations(): void {
    setSelectedConversations([]);
  }

  return (
    <TranscriptContext.Provider
      value={{
        selectedConversations,
        selectConvoModeEnabled,
        setSelectConvoModeEnabled,
        addOrRemoveConversation,
        clearSelectedConversations
      }}
    >
      {props.children}
    </TranscriptContext.Provider>
  );
}
