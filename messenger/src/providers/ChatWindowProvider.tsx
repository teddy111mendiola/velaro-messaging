import React from "react";
import useApi from "@/hooks/useApi";
import { ChatWindow } from "@/types";
import { parseQueryString } from "@/util";
import ChatWindowContext from "@/context/ChatWindowContext";

export default function ChatWindowProvider({
  children
}: {
  children: React.ReactNode;
}) {
  const [loading, setLoading] = React.useState(true);
  const [configuration, setConfiguration] = React.useState({} as ChatWindow);
  const api = useApi();

  React.useEffect(() => {
    async function fetchConfig() {
      const params = parseQueryString(window.location.search);
      const deploymentId = params.deploymentId || "";
      const href = params.href || "";

      if (deploymentId === "") {
        console.error("deploymentId is empty");
        return;
      }

      setLoading(true);
      const response = await api.messaging.get(
        `Messenger/ChatWindow?deploymentId=${deploymentId}&url=${encodeURIComponent(
          href
        )}`
      );
      // const testConfig = {
      //   backgroundColor: "#497dee",
      //   actionColor: "#3383EC",
      //   launcherPosition: "Right",
      //   sideSpacing: 10,
      //   bottomSpacing: 10,
      //   showAgentTyping: true,
      //   showAgentMessageStatus: true
      // } as StyleConfig;

      setConfiguration(await response.json());
      //setConfiguration(testConfig);
      setLoading(false);
    }

    fetchConfig();
  }, [api.messaging]);

  if (loading) {
    return null;
  }

  return (
    <ChatWindowContext.Provider value={configuration}>
      {children}
    </ChatWindowContext.Provider>
  );
}
