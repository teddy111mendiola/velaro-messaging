import React, { useCallback, useEffect, useState } from "react";
import useApi from "@/hooks/useApi";
import ConversationBaseContext from "@/context/ConversationBaseContext";
import useConnection from "@/hooks/useConnection";
import useSubscribe from "@/hooks/useSubscribe";
import { useNavigate } from "react-router-dom";
import { LoadingSpinner } from "@velaro/velaro-component-lib";
import { Call, Conversation, ConversationBase } from "@/types";
import useConversations from "@/hooks/useConversations";

export default function ConversationBaseProvider(props: {
  conversationBaseId: number;
  children: React.ReactNode;
}) {
  const [conversationBaseLoading, setConversationBaseLoading] =
    React.useState(true);
  const navigate = useNavigate();
  const [conversationBase, setConversationBase] = useState<
    ConversationBase | undefined
  >();

  const api = useApi();
  const subscribe = useSubscribe();
  const { on, off } = useConnection();
  const { recentConversations, setRecentConversations } = useConversations();

  const loadConversationBase = useCallback(async () => {
    setConversationBaseLoading(true);
    try {
      const response = await api.messaging.get(
        `Messenger/ConversationBase/${props.conversationBaseId}`
      );

      if (response.status === 404) {
        navigate("/landing");
        return;
      }

      const fetchedConversationBase =
        (await response.json()) as ConversationBase;

      setConversationBase(fetchedConversationBase);

      const conversationMissingFromRecent = !recentConversations.some(
        (conversation) => conversation.id === fetchedConversationBase.id
      );
      if (conversationMissingFromRecent) {
        //update the recent conversations collection to keep the widgets in sync
        setRecentConversations([
          ...recentConversations,
          {
            contactStatus: "Joined",
            id: fetchedConversationBase.id,
            lastMessageText: "",
            lastMessageTimestamp: fetchedConversationBase.startTimestamp,
            source: "web"
          }
        ]);
      }
      setConversationBaseLoading(false);
    } catch (error) {
      console.log(error);
      setConversationBaseLoading(false);
    }
  }, [
    api.messaging,
    navigate,
    props.conversationBaseId
    // NOTE: Removed recentConversations/setRecentConversations to prevent refetch when resolved
  ]);

  useEffect(() => {
    loadConversationBase();

    on("connected", loadConversationBase);
    on("reconnected", loadConversationBase);

    return () => {
      off("connected", loadConversationBase);
      off("reconnected", loadConversationBase);
    };
  }, [loadConversationBase, off, on]);

  function update(data: Partial<Conversation | Call>) {
    setConversationBase((x) => {
      if (!x) {
        return;
      }
      return { ...x, ...data };
    });
  }

  useEffect(
    () =>
      subscribe("conversation-resolved", (message) => {
        if (message.id === props.conversationBaseId) {
          update({
            status: "Resolved",
            resolvedReason: message.resolvedReason
          });
        }
      }),
    [props.conversationBaseId, loadConversationBase, subscribe]
  );

  useEffect(
    () =>
      subscribe("conversation-assigned", (message) => {
        const conversation = message.conversation;
        if (conversation.id === props.conversationBaseId) {
          update(conversation);
        }
      }),
    [props.conversationBaseId, loadConversationBase, subscribe]
  );

  useEffect(
    () =>
      subscribe("conversation-unassigned", (message) => {
        if (
          message.conversation.conversationBaseId === props.conversationBaseId
        ) {
          update({ assignedUser: undefined });
        }
      }),
    [props.conversationBaseId, subscribe]
  );

  useEffect(
    () =>
      subscribe("conversation-missed", (message) => {
        if (
          message.conversation.conversationBaseId === props.conversationBaseId
        ) {
          update({ status: "Missed" });
        }
      }),
    [props.conversationBaseId, subscribe]
  );

  useEffect(
    () =>
      subscribe("call-state-updated", (message) => {
        if (message.callId === props.conversationBaseId) {
          update({ callState: message.callState });
        }
      }),
    [props.conversationBaseId, subscribe]
  );

  if (conversationBaseLoading || !conversationBase) {
    return (
      <div className="h-full flex justify-center items-center">
        <LoadingSpinner />
      </div>
    );
  }

  return (
    <ConversationBaseContext.Provider value={{ conversationBase, update }}>
      {props.children}
    </ConversationBaseContext.Provider>
  );
}
