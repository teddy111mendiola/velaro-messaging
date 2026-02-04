/* eslint-disable @typescript-eslint/no-namespace */

import { BadgeColor } from "@velaro/velaro-shared/src/components/types";
import { uniqueId } from "lodash";

export type Theme = "light" | "dark";

export interface MessageUser {
  id: number;
  userName: string;
  name: string;
  picture: string;
  isDeleted: boolean;
}

export interface MessageContact {
  displayName: string | undefined;
  id: number;
  email: string;
  name: string;
  picture: string;
}

export interface MessageBot {
  id: number;
  name: string;
  picture: string;
}

export interface Message {
  id: number;
  conversationBaseId: number;
  timestamp: string;
  text: string;
  originalText?: string;
  language?: string;
  attachments: MessageAttachment[];
  contact?: MessageContact;
  user?: MessageUser;
  bot?: MessageBot;
  isAutoResponse: boolean;
  type: "user" | "bot" | "contact" | "system" | "link";
  color?: string;
  link?: string;
}

export interface MessageAttachment {
  id: number;
  type: string;
  url: string;
  fileName: string;
  contentType: string;
}

export interface Contact {
  id: number;
  picture: string;
  name: string;
  firstName?: string;
  lastName?: string;
  fallbackName?: string;
  email?: string;
  phone?: string;
  mobile?: string;
  city?: string;
  state?: string;
  country?: string;
  address?: string;
  zipCode?: string;
  jobTitle?: string;
  company?: string;
  companyUrl?: string;
  uniqueId?: string;
  displayName: string;
  lastActivity: string;
  facebookProfileUrl?: string;
  whatsAppProfileUrl?: string;
  linkedInProfileUrl?: string;
  dateCreated: string;
  lastConversationTimestamp: string;
  language?: string;
}

export const conversationSources = [
  "Twitter",
  "Facebook",
  "Web",
  "TwilioSms",
  "Email",
  "WhatsApp"
];

export const CONVERSATION_SOURCE = {
  TWITTER: "Twitter",
  FACEBOOK: "Facebook",
  WEB: "Web",
  TWILIO_SMS: "TwilioSms",
  EMAIL: "Email",
  WHATSAPP: "WhatsApp",
  TWILIO_IVR: "TwilioIvr"
} as const;

export type ConversationSource =
  (typeof CONVERSATION_SOURCE)[keyof typeof CONVERSATION_SOURCE];

export interface ConversationBase {
  id: number;
  topic: string;
  assignedUserId?: number;
  groupId: number | undefined;
  groupName: string;
  startTimestamp: string;
  endTimestamp: string;
  firstResponseTimestamp: string;
  automationJobId?: number;
  automationJobStatus?: AutomationJobStatus;
  assignedUser?: {
    id: number;
    name?: string;
    userName: string;
    picture?: string;
  };
  assignedBotName?: string;
  contact: Contact;
  source: ConversationSource;
  status: ConversationStatus;
  sentiment?: SentimentType;
  resolvedBy?: string;
  resolvedReason: "Agent-Closed" | "Auto-Closed" | "Bot-Closed";
  type: "Conversation" | "Call";
  contactStatus: "Joined" | "Exited";
  // Cobrowse fields
  cobrowseSessionId?: string;
  cobrowseState?: CobrowseState;
  cobrowseRootUrl?: string;
  geoCountryCode?: string;
  countryName?: string;
  ipAddress?: string;
  cityName?: string;
  latitude?: number;
  longitude?: number;
  ivrErrorCode?: string;
  ivrErrorMessage?: string;
  ivrErrorTimestamp?: string;
}

export interface Call {
  id: number;
  callState: string;
  contactName: string;
  contactPhone: string;
  contactPicture: string;
}

export interface InboxFilters {
  assignment: AssignmentStatus[];
  status: InboxStatus[];
  channel: ConversationSource[];
  agent: number[];
  team: number[];
}

export interface AssignmentFilter {
  assignments: string[];
}

export interface StatusFilter {
  statuses: string[];
}

export interface ChannelFilter {
  channels: ConversationSource[];
}

export interface AgentFilter {
  agents: string[];
}

export interface TeamFilter {
  teams: string[];
}

export interface ConversationBaseListItem {
  id: number;
  type: "Conversation" | "Call";
  teamId: number | undefined;
  contactName: string;
  contactPic: string;
  contactLanguage?: string;
  lastMessageText: string;
  lastMessageTimestamp: string;
  contactId: number;
  source: ConversationSource;
  assignedUserId?: number;
  automationJobId?: number;
  automationJobStatus?: AutomationJobStatus;
  workflowJobId?: number;
  workflowJobStatus?: AutomationJobStatus;
  startTimestamp: string;
  firstResponseTimestamp: string;
  unassignWarningTimestamp: string;
  unassignTime: number;
  status: ConversationStatus;
  agentName: string;
  assignmentStatus: AssignmentStatus;
  topic: string;
  inWorkflow: boolean;
  contactStatus: "Joined" | "Exited";
  resolvedReason: "Agent-Closed" | "Auto-Closed" | "Bot-Closed";
  geoCountryCode?: string;
  countryName?: string;
  ipAddress?: string;
  cityName?: string;
  latitude?: number;
  longitude?: number;
}

export const defaultProfile: Profile = {
  id: 0,
  email: "",
  picture: "",
  displayName: "",
  firstName: "",
  lastName: "",
  language: "en",
  country: "",
  timezone: "",
  phone: "",
  teamIds: [],
  skillIds: [],
  roles: [],
  soundUrl: "",
  soundEnabled: true,
  newConversationSound: "new_message_1.mp3",
  newMessageSound: "new_message_1.mp3",
  chatTranslationsEnabled: false,
  repeatAlertsEnabled: false
};

export interface Profile {
  [key: string]: any;
  id: number;
  email: string;
  picture: string;
  displayName: string;
  firstName: string;
  lastName: string;
  language: string;
  phone: string;
  country: string;
  timezone: string;
  teamIds: number[];
  skillIds: number[];
  roles: string[];
  soundUrl: string;
  soundEnabled: boolean;
  newConversationSound: string;
  newMessageSound: string;
  chatTranslationsEnabled: boolean;
  repeatAlertsEnabled: boolean;
}

export interface TeamListItem {
  id: number;
  name: string;
  autoRoute: boolean;
  routingType: string;
  isDefault: boolean;
  autoUnassign: boolean;
  unassignWarningTime: number;
  unassignTime: number;
}

export interface SkillListItem {
  id: number;
  name: string;
  autoRoute: boolean;
  routingType: string;
  isDefault: boolean;
  autoUnassign: boolean;
  unassignWarningTime: number;
  unassignTime: number;
}

export interface FormListItem {
  id: string;
  name: string;
  totalSubmissions: number;
  url: string;
  deleted: string;
}

export interface FormList {
  forms: FormListItem[];
}

export type AutomationJobStatus = "in_progress" | "done";

export type AssignmentStatus = "Assigned" | "Incoming" | "BotChat";

export type ConversationStatus = "Open" | "Resolved" | "Missed" | "Abandoned";

export type InboxStatus =
  | "New"
  | "Open"
  | "AutoClosed"
  | "ContactExited"
  | "Resolved";

export type SentimentType = "positive" | "negative" | "neutral";

export type UserStatusType = "Available" | "Away" | "Offline";

export type CobrowseState = "Pending" | "Recording" | "Stopped" | "Declined";

export interface NotificationSettings {
  newConversations: boolean;
  newMessages: boolean;
  unassignWarning: boolean;
  textAlerts: boolean;
  conversationAssigned: boolean;
}

export interface ToastAlertSettings {
  stickyAlerts: boolean;
  stickyDuration: number;
}

export interface Agent {
  id: number;
  userName: string;
  displayName: string;
  picture: string;
  email: string;
  status: UserStatusType;
}

export namespace HubMessages {
  export interface ConversationResolved {
    conversation: ConversationBaseListItem;
    resolvedReason: string;
  }

  export interface ConversationReopened {
    conversation: ConversationBaseListItem;
  }

  export interface UserListItem {
    id: number;
    userName: string;
    email: string;
    name: string;
    picture: string;
  }

  export interface ConversationAssigned {
    conversation: ConversationBaseListItem;
    user: UserListItem;
    assigningUser: UserListItem;
    previousAssignedUserId: number | undefined;
  }

  export interface ConversationUnassigned {
    unassignedUserId: number;
    conversation: ConversationBaseListItem;
  }

  export interface ConversationCreated {
    conversationBase: ConversationBaseListItem;
  }

  export interface ReceiveMessage {
    assignedUserId: number;
    assignedBotId: number;
    conversationBaseId: number;
    message: Message;
    inWorkflow: boolean;
  }

  export interface ReceiveInvitation {
    conversation: ConversationBaseListItem;
  }

  export interface DeleteAttachment {
    conversationBaseId: number;
    messageId: number;
    attachmentId: number;
  }

  export interface AssignGroup {
    conversationBaseId: number;
    groupId: number | undefined;
  }

  export interface ContactNoteAdded {
    contactId: number;
    note: Note;
  }

  export interface ContactTagsUpdated {
    contactId: number;
    allTags: Tag[];
    selectedTags: Tag[];
  }

  export interface ConversationNoteAdded {
    conversationBaseId: number;
    note: Note;
  }

  export interface ConversationTagsUpdated {
    conversationBaseId: number;
    allTags: Tag[];
    selectedTags: Tag[];
  }

  export interface UnassignWarning {
    conversation: ConversationBaseListItem;
    unassignTime: string;
  }

  export interface AutomationDone {
    conversation: ConversationBaseListItem;
  }

  export interface IsTyping {
    id: number;
  }

  export interface SkillAssigned {
    conversation: ConversationBaseListItem;
    skillId: number;
    assigningUser: UserListItem;
  }

  export interface TeamAssigned {
    conversation: ConversationBaseListItem;
    teamId: number;
    assigningUser: UserListItem;
  }

  export interface CallUpdated {
    call: Call;
  }

  export interface ContactExited {
    id: number;
  }

  export interface UserStatusUpdated {
    user: {
      id: number;
      status: UserStatusType;
    };
  }

  export interface CobrowseStateUpdated {
    conversationId: number;
    cobrowseState: CobrowseState;
    cobrowseSessionId?: string;
  }

  export interface CobrowseRequest {
    conversationId: number;
    sessionId: string;
    rootUrl: string;
  }

  export interface StopCobrowse {
    conversationId: number;
  }
}

export type AppEvent = "connected" | "reconnected";

export const inboxTypes = ["mine", "all"] as const;

export type InboxTabType = (typeof inboxTypes)[number];

export interface CrmConfigDetail {
  id: number;
  displayName: string;
  type: CrmType;
}

export type CrmType = "NetSuite" | "Salesforce";

export type InboxSortBy =
  | "newest"
  | "oldest"
  | "longest"
  | "priority"
  | "agent";

export type InboxGroupBy = "none" | "channel" | "status" | "agent";

export interface InboxTab {
  count: number;
  conversations: ConversationBaseListItem[];
  page: number;
}

export interface InboxTabs {
  mine: InboxTab;
  //incoming: InboxTab;
  all: InboxTab;
}

export interface InboxContent {
  tabs: InboxTabs;
}

export interface InboxSettings {
  selectedTab: InboxTabType;
  filters: InboxFilters; // Current tab's active filters
  tabFilters?: Record<InboxTabType, InboxFilters>; // Store filters for each tab
  sortBy: InboxSortBy;
  groupBy: InboxGroupBy;
}

export interface Note {
  id: number;
  text: string;
  user: string;
  date: string;
}

export interface Tag {
  id: number;
  name: string;
  color: BadgeColor;
}

export interface Attribute {
  id: number;
  name: string;
  value: string;
}

export interface SurveySubmission {
  id: number;
  name: string;
  type: string;
  answers: SurveyAnswer[];
}

export interface SurveyAnswer {
  id: number;
  question: string;
  answer: string;
}

export interface SoundModel {
  label: string;
  fileName: string;
}

export type SoundType = "newConversation" | "newMessage";

export interface RealtimeLog {
  event: string;
  date: string;
  data: any;
}

// Re-export translation types for convenience
export type { TranslatedMessage, TranslateRequest } from "./types/translation";
