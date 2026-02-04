import { ContactContext } from "@/context/ContactContext";
import useApi from "@/hooks/useApi";
import useContactId from "@/hooks/useContactId";
import React, { useCallback, useEffect } from "react";

export default function ContactProvider({
  children
}: {
  children: React.ReactNode;
}) {
  const api = useApi();

  const { contactId, setContactId } = useContactId();

  const fetchContact = useCallback(async () => {
    const response = await api.messaging.post("Messenger/Contact", {
      contactId
    });
    setContactId(await response.json());
  }, [api.messaging, contactId, setContactId]);

  useEffect(() => {
    if (contactId) {
      return;
    }
    fetchContact();
  }, [contactId, fetchContact]);

  //will provide entire contact object eventually
  //right now is acting as a flag to indicate that we have a contactId
  return (
    <ContactContext.Provider value={{}}>
      {contactId && children}
    </ContactContext.Provider>
  );
}
