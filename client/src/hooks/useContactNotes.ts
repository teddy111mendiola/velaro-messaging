import { Note } from "@/types";
import { useCallback, useEffect, useState } from "react";
import useApi from "./useApi";
import useSubscribe from "./useSubscribe";
import useToastAlert from "@/hooks/useToastAlert";
import { Severity } from "@velaro/velaro-shared/src/components/ToastAlert";

export default function useContactNotes(contactId: number) {
  const [loading, setLoading] = useState(true);
  const [data, setData] = useState<Note[]>([]);
  const api = useApi();
  const subscribe = useSubscribe();
  const toastAlert = useToastAlert();

  useEffect(() => {
    async function fetchNotes() {
      const resp = await api.messaging.get(
        `ContactNotes/List?contactId=${contactId}`
      );

      if (resp.ok) {
        setData(await resp.json());
      } else {
        console.error("error loading contact notes");
        toastAlert.displayToast(
          Severity.Error,
          "An unexpected error occurred while loading contact notes"
        );
      }
      setLoading(false);
    }

    fetchNotes();
  }, [api.messaging, contactId, toastAlert]);

  const add = useCallback(
    async (text: string) => {
      const resp = await api.messaging.post(`ContactNotes`, {
        contactId,
        text
      });

      if (!resp.ok) {
        toastAlert.displayToast(Severity.Error, "An unexpected error occurred");
      }
    },
    [api.messaging, contactId, toastAlert]
  );

  useEffect(
    () =>
      subscribe("contact-note-added", (message) => {
        if (message.contactId === contactId) {
          setData((data) => [...data, message.note]);
        }
      }),
    [contactId, subscribe]
  );

  return {
    data,
    loading,
    add
  };
}
