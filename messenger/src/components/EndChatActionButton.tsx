import useApi from "@/hooks/useApi";
import useConversationBase from "@/hooks/useConversationBase";
import { useCallback } from "react";
import { ActionButton } from "./ActionButton";
import React from "react";
import { LogOut02 } from "@velaro/velaro-component-lib";
import useConversations from "@/hooks/useConversations";

export function EndChatActionButton() {
  const { setRecentConversations } = useConversations();
  const { conversationBase, update } = useConversationBase();
  const api = useApi();

  // Defensive: never show if conversation already ended
  if (conversationBase.status !== "Open" || conversationBase.contactStatus !== "Joined") {
    return null;
  }

  const exitChat = useCallback(async () => {
    await api.messaging.post(
      `Messenger/Activity/VisitorLeftChat/${conversationBase.id}`
    );
    update({ contactStatus: "Exited" });

    setRecentConversations((conversations) => {
      const index = conversations.findIndex(
        (conversation) => conversation.id === conversationBase.id
      );

      if (index === -1) {
        return conversations;
      }

      const clone = [...conversations];
      clone[index].contactStatus = "Exited";
      return clone;
    });
  }, [api.messaging, conversationBase.id, setRecentConversations, update]);

  return <ActionButton onClick={exitChat} icon={LogOut02} text={"End Chat"} />;
}
