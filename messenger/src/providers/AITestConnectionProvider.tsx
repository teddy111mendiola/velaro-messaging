import React, { useCallback, useEffect, useState } from "react";
import {
  HubConnection,
  HubConnectionBuilder,
  HubConnectionState,
  LogLevel
} from "@microsoft/signalr";
import { ConnectionContext } from "@/context/ConnectionContext";
import useSiteId from "@/hooks/useSiteId";
import useContactId from "@/hooks/useContactId";
import eventMap from "@/hub/eventMap";
import emitter from "@/hub/emitter";

export function AITestConnectionProvider(props: { children: React.ReactNode }) {
  //I wrapped this in an object so that we can easily
  //clone it for state updates without messing with the actual connection object
  const [connection, setConnection] = React.useState<{
    value: HubConnection | undefined;
  }>({ value: undefined });

  const [disconnectDetected, setDisconnectDetected] = useState(false);
  const { siteId } = useSiteId();

  const [enabled, setEnabled] = useState(false);

  //todo: add stop method

  //build the connection
  useEffect(() => {
    // if (!siteId || !contactId) {
    //   return;
    // }

    const url = `${import.meta.env.VITE_API_URL}/AITestHub`;

    const conn = new HubConnectionBuilder()
      .withUrl(url, {
        withCredentials: false
        // headers: {
        //   "vmsg-siteId": siteId
        // }
      })
      .withAutomaticReconnect({
        nextRetryDelayInMilliseconds: (retryContext) => {
          return 10000; // attempt to reconnect every 10 seconds
        }
      })
      .configureLogging(LogLevel.Debug)
      .build();

    setConnection({ value: conn });

    Object.keys(eventMap).forEach((event) => {
      console.log("adding event", event);
      conn.on(event, (...args) => {
        console.log("%c" + event, "color: #bada55", args);
        emitter.emit(event, ...args);
      });
    });

    return () => {
      if (conn.state !== HubConnectionState.Disconnected) {
        console.log("stopping connection");
        conn.stop();
      }
      Object.keys(eventMap).forEach((event) => {
        console.log("removing event", event);
        emitter.removeAllListeners(event);
        conn.off(event);
      });
    };
  }, []);

  const start = useCallback(async () => {
    if (connection.value === undefined) {
      return;
    }

    if (connection.value.state !== HubConnectionState.Disconnected) {
      return;
    }

    console.log("starting connection");
    setEnabled(true);
    await connection.value.start();
    console.log("connection started", connection.value.state);
    setConnection({ value: connection.value });
  }, [connection.value]);

  const restart = useCallback(async () => {
    if (connection.value === undefined || !enabled) {
      return;
    }

    start();
  }, [connection.value, enabled, start]);

  const checkDisconnect = useCallback(async () => {
    if (connection?.value?.state !== HubConnectionState.Disconnected) {
      if (connection?.value?.state === HubConnectionState.Connected) {
        setDisconnectDetected(false);
      }
      return;
    }
    setDisconnectDetected(true);
    restart();
  }, [connection?.value?.state, restart]);

  useEffect(() => {
    const interval = setInterval(() => {
      checkDisconnect();
    }, 1000);
    return () => clearInterval(interval);
  }, [checkDisconnect]);

  const testDisconnect = useCallback(async () => {
    console.log("test disconnect");
    setEnabled(false);
    await connection.value?.stop();
  }, [connection.value]);

  const testReconnect = useCallback(async () => {
    console.log("test reconnect");
    await start();
  }, [start]);

  return (
    <ConnectionContext.Provider
      value={{
        connection: connection,
        start,
        disconnectDetected,
        testDisconnect,
        testReconnect,
        on: () => null,
        off: () => null
      }}
    >
      {props.children}
    </ConnectionContext.Provider>
  );
}
