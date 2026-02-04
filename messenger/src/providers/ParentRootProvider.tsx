import React from "react";
import { Logger, LogLevel } from "@/logging";
import { RootContext } from "@/context/RootContext";
import useStorage from "@/hooks/useStorage";

interface Props {
  children: React.ReactNode;
}

const config = (window as any).__velaro;

//Root provider for parent page
export function ParentRootProvider(props: Props) {
  const storage = useStorage();
  const contactIdStr = storage.get("contactId");

  const [contactId, setContactId] = React.useState<number | undefined>(
    contactIdStr ? parseInt(contactIdStr) : undefined
  );

  React.useEffect(() => {
    Logger.log(LogLevel.Trace, `updating contact id cookie ${contactId}`);

    if (contactId) {
      storage.set("contactId", JSON.stringify(contactId));
    } else {
      storage.remove("contactId");
    }
  }, [contactId, storage]);

  return (
    <RootContext.Provider
      value={{
        siteId: config.siteId,
        contactId,
        deploymentId: config.deploymentId,
        href: window.location.href,
        setContactId
      }}
    >
      {props.children}
    </RootContext.Provider>
  );
}
