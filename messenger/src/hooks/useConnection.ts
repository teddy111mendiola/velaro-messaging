import React from "react";
import { ConnectionContext } from "@/context/ConnectionContext";

export default function useConnection() {
  return React.useContext(ConnectionContext);
}
