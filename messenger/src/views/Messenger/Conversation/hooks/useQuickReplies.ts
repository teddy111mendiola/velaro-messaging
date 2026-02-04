import useSubscribe from "@/hooks/useSubscribe";
import { HubMessages } from "@/types";
import { useEffect, useState } from "react";

export default function useQuickReplies(initialValue?: string[]) {
  const subscribe = useSubscribe();
  const [quickReplies, setQuickReplies] = useState<string[]>(
    initialValue || []
  );

  useEffect(
    () =>
      subscribe(
        "receive-quick-replies",
        (data: HubMessages.ReceiveQuickReplies) => {
          setQuickReplies(data.quickReplies);
        }
      ),
    [subscribe]
  );

  useEffect(
    () =>
      subscribe("automation-done", (data: HubMessages.AutomationDone) => {
        setQuickReplies([]);
      }),
    [subscribe]
  );

  useEffect(() => {
    const unsubMessage = subscribe("receive-message", (data: HubMessages.ReceiveMessage) => {
      if (data.message.type === "user") {
        setQuickReplies([]);
      }
    });

    const unsubAssign = subscribe("conversation-assigned", (data: HubMessages.ConversationAssigned) => {
      if (!data.conversation.aiConversation) {
        setQuickReplies([]);
      }
    });

    return () => {
      unsubMessage();
      unsubAssign();
    };
  }, [subscribe]);

  return { quickReplies, setQuickReplies };
}
