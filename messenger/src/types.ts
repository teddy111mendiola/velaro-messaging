/* eslint-disable @typescript-eslint/no-namespace */
export type FrameVisibility = "maximized" | "minimized" | "hidden";

export type MessengerMode = "embedded" | "preview" | "fullscreen";

export type CobrowseState = "Pending" | "Recording" | "Stopped" | "Declined";

export interface ChatWindow {
  styleConfig: StyleConfig;
  languageConfig: LanguageConfig;
}

export interface StyleConfig {
  backgroundColor: string;
  actionColor: string;
  launcherPosition: "Right" | "Left";
  sideSpacing: number;
  bottomSpacing: number;
  showAgentTyping: boolean;
  showAgentMessageStatus: boolean;
  logoUrl: string;
  queueGraphicUrl: string;
  headerTextColor: string;
  showLogo: boolean;
  bodyTextColor: string;
  useContrastedColorHeader: boolean;
  useContrastedColorBody: boolean;
  enableClickToCall: boolean;
}

export interface LanguageConfig {
  title: string;
  subtitle: string;
  startTitle: string;
  startSubtitle1: string;
  startSubtitle2: string;
  welcomeTitle: string;
  welcomeSubtitle: string;
  privacyTitle: string;
  privacyUrl: string;
  convoListTitle: string;
  convoListSubtitle: string;
  connectingTitle: string;
  connectingSubtitle: string;
  connectingMessage: string;
  connectingMessageLog: string;
  connectingSubmessage: string;
  connectingAnimation: string;
  whatsAppTitle: string;
  whatsAppSubTitle: string;
  whatsAppResponseTime: string;
  whatsAppFormHeader: string;
  whatsAppFormFooter: string;
  whatsAppButton: string;
  smsTitle: string;
  smsSubTitle: string;
  smsResponseTime: string;
  smsFormHeader: string;
  smsFormFooter: string;
  smsButton: string;
  facebookTitle: string;
  facebookSubTitle: string;
  facebookResponseTime: string;
  facebookFormHeader: string;
  facebookFormFooter: string;
  facebookButton: string;
  calendlyEnabled: boolean;
  calendlyTitle: string;
  calendlySubTitle: string;
  calendlyUrl: string;
  offlineTitle: string;
  offlineMessage: string;
  clickToCallTitle: string;
  clickToCallMessage: string;
  clickToCallButton: string;
}

export interface MessageUser {
  id: number;
  userName: string;
  name: string;
  picture: string;
  isDeleted: boolean;
}

export interface MessageBot {
  id: number;
  name: string;
  picture: string;
}

export interface MessageContact {
  id: number;
  email: string;
  name: string;
  picture: string;
}

export interface Message {
  id?: number;
  tempId?: string;
  conversationBaseId: number;
  timestamp: number;
  text: string;
  originalText?: string; // For showing original + translation
  language?: string; // Language of the message
  attachments: MessageAttachment[];
  contact?: MessageContact;
  user?: MessageUser;
  bot?: MessageBot;
  isAutoResponse: boolean;
  type: MessageType;
  link?: string;
  contactSentiment: "positive" | "negative" | null;
}

export type MessageSender = MessageContact | MessageUser | MessageBot;

export interface GroupedMessage {
  senderId?: number;
  user?: MessageUser;
  contact?: MessageContact;
  timestamp: number;
  name?: string;
  picture?: string;
  messages: Message[];
  isAutoResponse: boolean;
  messageType: MessageType;
}

export interface MessageAttachment {
  id: number;
  type: string;
  url: string;
  fileName: string;
  contentType: string;
}

export interface ConversationListItem {
  id: number;
  lastMessageText: string;
  lastMessageTimestamp: number;
  source: string;
  contactStatus: ContactStatus;
}

export type ConversationBaseType = "Call" | "Conversation";
export type ConversationStatus = "Open" | "Resolved" | "Missed";
export type ContactStatus = "Joined" | "Exited";

export type MessageType = "user" | "contact" | "bot" | "system" | "link";

export interface Profile {
  name: string;
  picture: string;
}

export interface ConversationBase {
  id: number;
  type: ConversationBaseType;
  startTimestamp: number;
  status: ConversationStatus;
  assignedUser?: Profile;
  aiConversation: boolean;
  transferToAgentButtonEnabled: boolean;
  submittedPostchatSurvey: boolean;
  submittedUnavailableSurvey: boolean;
  contactStatus?: ContactStatus;
  contactLanguage?: string;
  resolvedReason?: string;
  automationJob?: {
    quickReplies: string[];
    requstedData: DataFieldRequest[];
  };
  workflowJob?: {
    quickReplies: string[];
    requstedData: DataFieldRequest[];
  };
  ivrErrorCode?: string;
  ivrErrorMessage?: string;
  ivrErrorTimestamp?: string;
}

export interface Conversation extends ConversationBase {
  contactStatus: ContactStatus;
}

export interface Call extends ConversationBase {
  callState: string;
}

export interface Participant {
  id: number;
  name: string;
  pic: string;
}

export interface DataFieldRequest {
  name: string;
  type: "string" | "email" | "number" | "set";
}

export namespace HubMessages {
  export interface ReceiveMessage {
    message: Message;
    tempId: string;
  }

  export interface ReceiveQuickReplies {
    quickReplies: string[];
  }

  export interface ReceiveRequestedData {
    requestedData: DataFieldRequest[];
  }

  export interface ConversationResolved {
    id: number;
    resolvedReason?: string;
  }

  export interface UserListItem {
    name: string;
    picture: string;
  }

  export interface ConversationAssigned {
    conversation: ConversationBase;
    user: UserListItem;
  }

  export interface ConversationUnassigned {
    conversation: { conversationBaseId: number };
  }

  export interface ConversationMissed {
    conversation: { conversationBaseId: number };
  }

  export interface DeleteAttachment {
    conversationBaseId: number;
    messageId: number;
    attachmentId: number;
  }

  export interface IsTyping {
    id: number;
  }

  export interface MessageRead {
    id: number;
  }

  export interface CallStateUpdated {
    callId: number;
    callState: string;
  }

  export interface AutomationDone {}

  export interface CobrowseRequest {
    conversationId: number;
    sessionId: string;
    rootUrl: string;
  }

  export interface StopCobrowse {
    conversationId: number;
  }

  export interface LanguageChanged {
    language: string;
  }
}

export type InvitationStatus =
  | "loading"
  | "no-invite"
  | "displaying"
  | "closed";

export interface Invitation {
  id: number;
  type: string;
  timeOnPageSeconds?: number; //the time the contact needs to be on the page before the invitation is shown
}

export interface BubbleInvitation extends Invitation {
  type: "bubble";
  messages: string[];
  messageDelaySeconds: number;
}

export type ConnectionEvent = "connected" | "reconnected";

export type MessageListener = (message: MessageEvent) => void;

export interface SiteSettings {
  dataDisclosureOptOut: boolean;
  blockPersonalEmails: boolean;
  enableContactSentimentAgents: boolean;
  enableContactSentimentBots: boolean;
}

export const defaultSiteSettings: SiteSettings = {
  dataDisclosureOptOut: false,
  blockPersonalEmails: false,
  enableContactSentimentAgents: false,
  enableContactSentimentBots: false
};

interface BaseEvent {
  message: string;
}

interface ResizeEvent extends BaseEvent {
  message: "resize" | "screenSize";
  width: number;
  height: number;
}

interface VisibilityEvent extends BaseEvent {
  message: "visibility_changed";
  frameVisibility: FrameVisibility;
}

// Union type for all possible events
export type MessengerEvent = ResizeEvent | VisibilityEvent;
