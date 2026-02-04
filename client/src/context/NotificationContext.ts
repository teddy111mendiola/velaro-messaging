import {
  ConversationBase,
  ConversationBaseListItem,
  NotificationSettings
} from "@/types";
import React from "react";

interface Props {
  settings: NotificationSettings;
  updateSettings(updates: Partial<NotificationSettings>): void;

  setCurrentconversationBaseId: React.Dispatch<
    React.SetStateAction<number | null | undefined>
  >;
  displayReassignmentNotification(
    conversation: ConversationBaseListItem,
    previousAssignedUser: string,
    message: string,
    teamName: string
  ): void;
}

const NotificationContext = React.createContext<Props>({
  setCurrentconversationBaseId() {},
  settings: {
    newConversations: false,
    newMessages: false,
    unassignWarning: false,
    textAlerts: false,
    conversationAssigned: false
  },
  updateSettings() {},
  displayReassignmentNotification() {}
});

export default NotificationContext;
