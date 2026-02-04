import React from "react";
import { RootContext } from "@/context/RootContext";
import { Logger, LogLevel } from "@/logging";
import { parseQueryString } from "@/util";
import useStorage from "@/hooks/useStorage";

interface Props {
  children: React.ReactNode;
}

//Root provider for within Main iframe
export function RootProvider(props: Props) {
  const siteId = React.useMemo(() => {
    const params = parseQueryString(window.location.search);

    if (!params.siteId) {
      throw new Error("siteId missing from querystring.");
    }

    return params.siteId;
  }, []);

  const deploymentId = React.useMemo(() => {
    const params = parseQueryString(window.location.search);

    if (!params.deploymentId) {
      throw new Error("deploymentId missing from querystring.");
    }

    return params.deploymentId;
  }, []);

  const href = React.useMemo(() => {
    const params = parseQueryString(window.location.search);
    return params.href;
  }, []);

  const storage = useStorage();
  const contactIdStr = storage.get("contactId");

  const [contactId, setContactId] = React.useState<number | undefined>(
    contactIdStr ? parseInt(contactIdStr) : undefined
  );

  React.useEffect(() => {
    Logger.log(LogLevel.Trace, `updating contact id to ${contactId}`);

    if (contactId) {
      storage.set("contactId", JSON.stringify(contactId));
    } else {
      storage.remove("contactId");
    }
  }, [contactId, storage]);

  return (
    <RootContext.Provider
      value={{ siteId: siteId, contactId, deploymentId, href, setContactId }}
    >
      {props.children}
    </RootContext.Provider>
  );
}
