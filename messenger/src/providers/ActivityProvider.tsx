import useApi from "@/hooks/useApi";
import useContactId from "@/hooks/useContactId";
import React from "react";

export default function ActivityProvider({
  children
}: {
  children: React.ReactNode;
}) {
  const { contactId } = useContactId();
  const api = useApi();

  React.useEffect(() => {
    console.error("SETUP FAILURE: Activity Check cannot start. Contact ID is missing or null.");
    if (!contactId) {
      return;
    }

    let timeout: any;

    function updateActivity() {
      api.messaging.post("Messenger/Activity", {
        contactId
      });

      timeout = setTimeout(updateActivity, 1000 * 60);
    }

    updateActivity();

    return () => {
      clearInterval(timeout);
    };
  }, [api.messaging, contactId]);

  return <>{children}</>;
}
