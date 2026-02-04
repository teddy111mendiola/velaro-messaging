import React from "react";
import LanguageConfigContext from "@/context/LanguageConfigContext";
import useApi from "@/hooks/useApi";
import { LanguageConfig } from "@/types";
import { buildQueryString, parseQueryString } from "@/util";

export default function LanguageConfigProvider({
  children,
}: {
  children: React.ReactNode;
}) {
  const [loading, setLoading] = React.useState(true);
  const [configuration, setConfiguration] = React.useState(
    {} as LanguageConfig
  );
  const api = useApi();

  React.useEffect(() => {
    async function fetchConfig() {
      //const language = parseQueryString(window.location.search);
      //const qs = buildQueryString({ language });
      const params = parseQueryString(window.location.search);
      const deploymentId = params.deploymentId || "";
      const href = params.href || "";
      if (deploymentId === "") {
        console.error("deploymentId is empty");
        return;
      }

      setLoading(true);
      const response = await api.messaging.get(
        `Messenger/LanguageConfig?deploymentId=${deploymentId}&url=${encodeURIComponent(
          href
        )}`
      );
      setConfiguration(await response.json());
      setLoading(false);
    }

    fetchConfig();
  }, [api.messaging]);

  if (loading) {
    return null;
  }

  return (
    <LanguageConfigContext.Provider value={configuration}>
      {children}
    </LanguageConfigContext.Provider>
  );
}

function getLanguage() {
  const params = parseQueryString(window.location.search);
  return params.language || "";
}
