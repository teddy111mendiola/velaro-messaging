import { MessageListAction } from "@/reducers/messageListReducer";
import {
  Message,
  MessageBot,
  MessageContact,
  MessageType,
  MessageUser
} from "@/types";
import React from "react";

interface Props {
  messages: Message[];
  groupedMessages: {
    contact: MessageContact | undefined;
    user: MessageUser | undefined;
    bot: MessageBot | undefined;
    timestamp: number;
    messages: Message[];
    senderId: number | undefined;
    name: string | undefined;
    picture: string | undefined;
    isAutoResponse: boolean;
    messageType: MessageType;
  }[];
  loadingMessages: boolean;
  loadMoreMessages: () => Promise<void>;
  dispatch: React.Dispatch<MessageListAction>;
}

const MessagesContext = React.createContext<Props>({
  messages: [],
  groupedMessages: [],
  loadingMessages: false,
  loadMoreMessages: async () => {},
  dispatch: () => {}
});

export default MessagesContext;
