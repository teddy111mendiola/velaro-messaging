import { ConnectionEvent } from "./../types";
import { HubConnection } from "@microsoft/signalr";
import React from "react";

interface Props {
  connection: { value: HubConnection | undefined };
  start(): Promise<void>;
  disconnectDetected: boolean;
  testDisconnect(): void;
  testReconnect(): void;
  on: (event: ConnectionEvent, callback: () => void) => void;
  off: (event: ConnectionEvent, callback: () => void) => void;
}

export const ConnectionContext = React.createContext<Props>({
  connection: { value: undefined },
  start: () => Promise.resolve(),
  disconnectDetected: false,
  testDisconnect: () => {},
  testReconnect: () => {},
  on: () => {},
  off: () => {}
});
