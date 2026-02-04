import ChatWindowContext from "@/context/ChatWindowContext";
import React from "react";

export default function useChatWindow() {
  return React.useContext(ChatWindowContext);
}
