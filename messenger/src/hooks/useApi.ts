import React from "react";
import RestService from "../services/RestService";
import useContactId from "./useContactId";
import useSiteId from "./useSiteId";
import useDeploymentId from "./useDeploymentId";
import useHref from "./useHref";

export default function useApi() {
  const { contactId } = useContactId();
  const { siteId } = useSiteId();
  const { deploymentId } = useDeploymentId();
  const { href } = useHref();

  return React.useMemo(
    () => ({
      messaging: new RestService({
        rootUrl: import.meta.env.VITE_API_URL! as string,
        contactIdAccessor: () => contactId,
        siteIdAccessor: () => siteId,
        deploymentIdAccessor: () => deploymentId,
        hrefAccessor: () => href
      })
    }),
    [contactId, deploymentId, href, siteId]
  );
}
