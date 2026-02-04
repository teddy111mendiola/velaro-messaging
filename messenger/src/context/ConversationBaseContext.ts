import { Call, Conversation, ConversationBase } from "@/types";
import React from "react";

interface Props {
  conversationBase: ConversationBase;
  update: (data: Partial<Conversation | Call>) => void;
}

const ConversationBaseContext = React.createContext<Props>({
  conversationBase: {} as ConversationBase,
  update: () => {}
});

export default ConversationBaseContext;
