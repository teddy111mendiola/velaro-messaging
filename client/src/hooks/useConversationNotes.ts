import { Note } from "@/types";
import { useCallback, useEffect, useState } from "react";
import useApi from "./useApi";
import useSubscribe from "./useSubscribe";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

export default function useConversationNotes(conversationBaseId: number) {
  const [loading, setLoading] = useState(true);
  const [data, setData] = useState<Note[]>([]);
  const api = useApi();
  const subscribe = useSubscribe();
  const toastAlert = useToastAlert();

  useEffect(() => {
    async function fetchNotes() {
      const resp = await api.messaging.get(
        `ConversationNotes/List?conversationBaseId=${conversationBaseId}`
      );

      if (resp.ok) {
        setData(await resp.json());
      } else {
        toastAlert.displayToast(
          Severity.Error,
          "An unexpected error occurred while loading conversation notes"
        );
        console.error("error loading conversation notes");
      }
      setLoading(false);
    }

    fetchNotes();
  }, [api.messaging, conversationBaseId, toastAlert]);

  const add = useCallback(
    async (text: string) => {
      const resp = await api.messaging.post(`ConversationNotes`, {
        conversationBaseId,
        text
      });

      if (!resp.ok) {
        toastAlert.displayToast(Severity.Error, "An unexpected error occurred");
      }
    },
    [api.messaging, conversationBaseId, toastAlert]
  );

  useEffect(
    () =>
      subscribe("conversation-note-added", (message) => {
        if (message.conversationBaseId === conversationBaseId) {
          setData((data) => [...data, message.note]);
        }
      }),
    [conversationBaseId, subscribe]
  );

  return {
    data,
    loading,
    add
  };
}
