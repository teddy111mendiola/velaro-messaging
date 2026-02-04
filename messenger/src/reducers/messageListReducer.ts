import { Message } from "@/types";

type SetMessagesAction = {
  type: "SET_MESSAGES";
  messages: Message[];
};

type AddOptimisticMessageAction = {
  type: "ADD_OPTIMISTIC_MESSAGE";
  text: string;
  tempId: string;
  conversationBaseId: number;
};

type AddMessageAction = {
  type: "ADD_MESSAGE";
  message: Message;
  tempId: string;
};

type AppendMessagesAction = {
  type: "PREPEND_MESSAGES";
  messages: Message[];
};

type DeleteAttachmentAction = {
  type: "DELETE_ATTACHMENT";
  messageId: number;
  attachmentId: number;
};

export type MessageListAction =
  | SetMessagesAction
  | AppendMessagesAction
  | DeleteAttachmentAction
  | AddMessageAction
  | AddOptimisticMessageAction;

export default function messageListReducer(
  state: Message[],
  action: MessageListAction
) {
  switch (action.type) {
    case "ADD_OPTIMISTIC_MESSAGE": {
      const message: Message = {
        tempId: action.tempId,
        type: "contact",
        text: action.text,
        conversationBaseId: action.conversationBaseId,
        timestamp: Date.now(),
        attachments: [],
        isAutoResponse: false,
        contactSentiment: null
      };
      return [...state, message];
    }

    case "ADD_MESSAGE": {
      const messageIndex = state.findIndex(
        (message) => message.tempId === action.tempId
      );
      if (messageIndex !== -1) {
        const newState = [...state];
        newState[messageIndex] = action.message;
        return newState;
      }
      return [...state, action.message];
    }
    case "SET_MESSAGES": {
      return [...action.messages];
    }
    case "PREPEND_MESSAGES": {
      return [...action.messages, ...state];
    }
    case "DELETE_ATTACHMENT": {
      return state.map((message) => {
        if (message.id === action.messageId) {
          return {
            ...message,
            attachments: message.attachments.filter(
              (attachment) => attachment.id !== action.attachmentId
            )
          };
        }
        return message;
      });
    }
    default: {
      throw new Error(`Unsupported action type: ${(action as any).type}`);
    }
  }
}
