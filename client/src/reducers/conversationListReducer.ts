import { ConversationBaseListItem } from "@/types";
import uniqBy from "lodash/uniqBy";

type PrependConversationAction = {
  type: "PREPEND_CONVERSATION";
  conversation: ConversationBaseListItem;
};

type PrependConversationsAction = {
  type: "PREPEND_CONVERSATIONS";
  conversations: ConversationBaseListItem[];
};

type AppendConversationAction = {
  type: "APPEND_CONVERSATION";
  conversation: ConversationBaseListItem;
};

type AppendConversationsAction = {
  type: "APPEND_CONVERSATIONS";
  conversations: ConversationBaseListItem[];
};

type RemoveConversationAction = {
  type: "REMOVE_CONVERSATION";
  id: number;
};

type UpdateLastMessageAction = {
  type: "UPDATE_LAST_MESSAGE";
  id: number;
  lastMessageText: string;
  lastMessageTimestamp: string;
};

type UpdateContactName = {
  type: "UPDATE_CONTACT_NAME";
  contactId: number;
  name: string;
};

export type ConversationListAction =
  | PrependConversationAction
  | PrependConversationsAction
  | AppendConversationAction
  | AppendConversationsAction
  | RemoveConversationAction
  | UpdateLastMessageAction
  | UpdateContactName;

export default function conversationListReducer(
  state: ConversationBaseListItem[],
  action: ConversationListAction
): ConversationBaseListItem[] {
  switch (action.type) {
    case "PREPEND_CONVERSATION": {
      return uniqBy([action.conversation, ...state], "id");
    }
    case "PREPEND_CONVERSATIONS": {
      return uniqBy([...action.conversations, ...state], "id");
    }
    case "APPEND_CONVERSATION": {
      return uniqBy([...state, action.conversation], "id");
    }
    case "APPEND_CONVERSATIONS": {
      return uniqBy([...state, ...action.conversations], "id");
    }
    case "REMOVE_CONVERSATION": {
      return state.filter((x) => x.id !== action.id);
    }
    case "UPDATE_LAST_MESSAGE": {
      const idx = state.findIndex((x) => x.id === action.id);

      if (idx === -1) {
        return state;
      }

      state = [...state];
      state[idx].lastMessageText = action.lastMessageText;
      state[idx].lastMessageTimestamp = action.lastMessageTimestamp;

      return state;
    }
    case "UPDATE_CONTACT_NAME": {
      state = [...state];

      state.forEach((conversation) => {
        if (conversation.contactId === action.contactId) {
          conversation.contactName = action.name;
        }
      });

      return state;
    }
    default: {
      throw new Error(`Unsupported action type: ${(action as any).type}`);
    }
  }
}
