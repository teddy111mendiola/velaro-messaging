import { MessageListener } from "@/types";
import React from "react";

interface Props {
  sendMessage(message: any): void;
  addListener(callback: MessageListener): void;
  removeListener(callback: MessageListener): void;
}

export const MessengerContext = React.createContext<Props>({
  sendMessage: () => {
    console.warn("No MessengerFrameProvider available");
  },
  addListener: () => {
    console.warn("No MessengerFrameProvider available");
  },
  removeListener: () => {
    console.warn("No MessengerFrameProvider available");
  }
});
