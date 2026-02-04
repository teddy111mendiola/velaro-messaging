import ConversationBaseContext from "@/context/ConversationBaseContext";
import { useContext } from "react";

export default function useConversationBase() {
  return useContext(ConversationBaseContext);
}
