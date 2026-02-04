/* eslint-disable @typescript-eslint/no-unused-vars */

import { HubMessages } from "@/types";

const eventMap = {
  "receive-message": (message: HubMessages.ReceiveMessage) => {},
  "receive-quick-replies": (message: HubMessages.ReceiveQuickReplies) => {},
  "receive-requested-data": (message: HubMessages.ReceiveRequestedData) => {},
  "conversation-resolved": (message: HubMessages.ConversationResolved) => {},
  "conversation-assigned": (message: HubMessages.ConversationAssigned) => {},
  "conversation-unassigned": (
    message: HubMessages.ConversationUnassigned
  ) => {},
  "conversation-missed": (message: HubMessages.ConversationMissed) => {},
  "delete-attachment": (message: HubMessages.DeleteAttachment) => {},
  "is-typing": (message: HubMessages.IsTyping) => {},
  "message-read": (message: HubMessages.MessageRead) => {},
  "call-state-updated": (message: HubMessages.CallStateUpdated) => {},
  "automation-done": (message: HubMessages.AutomationDone) => {},
  "cobrowse-request": (message: HubMessages.CobrowseRequest) => {},
  "stop-cobrowse": (message: HubMessages.StopCobrowse) => {},
  "language-changed": (message: HubMessages.LanguageChanged) => {}
};

export default eventMap;
