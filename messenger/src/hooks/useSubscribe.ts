import React from "react";
import { HubConnectionState } from "@microsoft/signalr";
import emitter from "@/hub/emitter";
import eventMap from "@/hub/eventMap";
import useConnection from "./useConnection";

function subscribe<E extends keyof typeof eventMap>(
  event: E,
  listener: (typeof eventMap)[E]
) {
  console.log("Adding listener for %c" + event, "color: #bada55");
  emitter.on(event, listener);

  return () => {
    console.log("Removing listener for %c" + event, "color: #bada55");
    emitter.off(event, listener);
  };
}

export default function useSubscribe() {
  const { connection, start } = useConnection();

  // Lazily start the connection. We don't want to create a connection
  // for every single visitor that sees the chat widget.

  React.useEffect(() => {
    if (connection === undefined) {
      return;
    }

    if (connection.value?.state !== HubConnectionState.Disconnected) {
      return;
    }

    start();
  }, [connection, start]);

  return subscribe;
}
