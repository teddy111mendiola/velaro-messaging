import React from "react";
import { MemoryRouter } from "react-router";
import PreviewParentProvider from "./providers/PreviewParentProvider";
import {
  ChatWindow,
  Conversation,
  ConversationListItem,
  ConversationStatus,
  LanguageConfig,
  Message,
  MessageBot,
  MessageContact,
  MessageUser,
  StyleConfig
} from "./types";
import LandingPreview from "./views/Messenger/Landing/Landing";
import ConversationsContext from "./context/ConversationsContext";
import ConversationList from "./views/Messenger/Landing/ConversationList";
import { UnassignedConversation } from "./views/Messenger/Conversation/UnassignedConversation";
import WhatsAppStart from "./views/Messenger/ConversationStart/WhatsAppStart";
import FacebookStart from "./views/Messenger/ConversationStart/FacebookStart";
import SMSStart from "./views/Messenger/ConversationStart/SMSStart";
import Calendly from "./views/Messenger/Landing/Calendly";
import AITestConversationContent from "./views/Messenger/Conversation/AITestConversationContent";
import ConversationBaseContext from "./context/ConversationBaseContext";
import useStorage from "./hooks/useStorage";
import { SubscriptionsContext } from "./context/SubscriptionsContext";
import { Subscription } from "./providers/SubscriptionsProvider";
import AssignedConversation from "./views/Messenger/Conversation/AssignedConversation";
import MessagesContext from "./context/MessagesContext";
import { MessageType } from "./types";
import MessengerConversationBaseLayout from "./views/Messenger/Conversation/MessengerConversationBaseLayout";
import SiteSettingsContext from "./context/SiteSettingsContext";
import ChatWindowContext from "./context/ChatWindowContext";
export default function PreviewMessenger() {
  const [preview, setPreview] = React.useState("");
  const [chatWindow, setChatWindow] = React.useState({} as ChatWindow);
  const [aiConfigId, setAIConfigId] = React.useState("");
  const storage = useStorage();
  const contactIdStr = storage.get("contactId");

  const openConvos: ConversationListItem[] = [
    {
      id: 1,
      lastMessageText: "Help with billing",
      lastMessageTimestamp: new Date().getTime(),
      source: "WebChat",
      contactStatus: "Joined"
    },
    {
      id: 2,
      lastMessageText: "Initial set up",
      lastMessageTimestamp: new Date().getTime(),
      source: "WebChat",
      contactStatus: "Joined"
    },
    {
      id: 3,
      lastMessageText: "Pricing and features",
      lastMessageTimestamp: new Date().getTime(),
      source: "SMS",
      contactStatus: "Joined"
    },
    {
      id: 4,
      lastMessageText: "Product tour",
      lastMessageTimestamp: new Date().getTime(),
      source: "WebChat",
      contactStatus: "Joined"
    }
  ];

  const mockMessages: Message[] = [
    {
      id: 1,
      conversationBaseId: 123,
      contact: {
        id: 1,
        name: "Jane Doe",
        picture: "/img/contact1.png",
        email: "jane.doe@example.com"
      },
      user: undefined,
      bot: undefined,
      timestamp: Date.now() - 600000,
      type: "contact",
      isAutoResponse: false,
      contactSentiment: null,
      text: "Hi, I need help with my order.",
      attachments: []
    },
    {
      id: 2,
      conversationBaseId: 123,
      contact: undefined,
      user: {
        id: 1,
        name: "John Smith",
        picture:
          "https://velaromessagingstaging.blob.core.windows.net/images/Headshot_M6.png",
        userName: "support_agent",
        isDeleted: false
      },
      bot: undefined,
      timestamp: Date.now() - 590000,
      type: "user",
      isAutoResponse: false,
      contactSentiment: null,
      text: "Sure, I’d be happy to help. What’s your order number?",
      attachments: []
    },
    {
      id: 3,
      conversationBaseId: 123,
      contact: {
        id: 1,
        name: "Jane Doe",
        picture: "/img/contact1.png",
        email: "jane.doe@example.com"
      },
      user: undefined,
      bot: undefined,
      timestamp: Date.now() - 580000,
      type: "contact",
      isAutoResponse: false,
      contactSentiment: null,
      text: "It’s #12345",
      attachments: []
    },
    {
      id: 4,
      conversationBaseId: 123,
      contact: undefined,
      user: {
        id: 1,
        name: "John Smith",
        picture:
          "https://velaromessagingstaging.blob.core.windows.net/images/Headshot_M6.png",
        userName: "support_agent",
        isDeleted: false
      },
      bot: undefined,
      timestamp: Date.now() - 570000,
      type: "user",
      isAutoResponse: false,
      contactSentiment: null,
      text: "Thanks! I see your order — let me check the status.",
      attachments: []
    },
    {
      id: 5,
      conversationBaseId: 123,
      contact: {
        id: 1,
        name: "Jane Doe",
        picture: "/img/contact1.png",
        email: "jane.doe@example.com"
      },
      user: undefined,
      bot: undefined,
      timestamp: Date.now() - 560000,
      type: "contact",
      isAutoResponse: false,
      contactSentiment: null,
      text: "Sounds good. Thanks!",
      attachments: []
    }
  ];

  const mockGroupedMessages: {
    contact: MessageContact | undefined;
    user: MessageUser | undefined;
    bot: MessageBot | undefined;
    timestamp: number;
    messages: Message[];
    senderId: number;
    name: string | undefined;
    picture: string | undefined;
    isAutoResponse: boolean;
    messageType: MessageType;
  }[] = [
    {
      contact: mockMessages[0].contact,
      user: undefined,
      bot: undefined,
      timestamp: mockMessages[0].timestamp,
      messages: [mockMessages[0]],
      senderId: 1,
      name: mockMessages[0].contact?.name,
      picture: mockMessages[0].contact?.picture,
      isAutoResponse: false,
      messageType: "contact" as const satisfies MessageType
    },
    {
      contact: undefined,
      user: mockMessages[1].user,
      bot: undefined,
      timestamp: mockMessages[1].timestamp,
      messages: [mockMessages[1]],
      senderId: 1,
      name: mockMessages[1].user?.name,
      picture: mockMessages[1].user?.picture,
      isAutoResponse: false,
      messageType: "user" as const satisfies MessageType
    },
    {
      contact: mockMessages[2].contact,
      user: undefined,
      bot: undefined,
      timestamp: mockMessages[2].timestamp,
      messages: [mockMessages[2]],
      senderId: 1,
      name: mockMessages[2].contact?.name,
      picture: mockMessages[2].contact?.picture,
      isAutoResponse: false,
      messageType: "contact" as const satisfies MessageType
    },
    {
      contact: undefined,
      user: mockMessages[3].user,
      bot: undefined,
      timestamp: mockMessages[3].timestamp,
      messages: [mockMessages[3]],
      senderId: 1,
      name: mockMessages[3].user?.name,
      picture: mockMessages[3].user?.picture,
      isAutoResponse: false,
      messageType: "user" as const satisfies MessageType
    },
    {
      contact: mockMessages[4].contact,
      user: undefined,
      bot: undefined,
      timestamp: mockMessages[4].timestamp,
      messages: [mockMessages[4]],
      senderId: 1,
      name: mockMessages[4].contact?.name,
      picture: mockMessages[4].contact?.picture,
      isAutoResponse: false,
      messageType: "contact" as const satisfies MessageType
    }
  ];

  const unassignedConvo = {
    id: 1,
    aiConversation: false,
    //endConversationButtonEnabled: false,
    transferToAgentButtonEnabled: false,
    startTimestamp: new Date().getTime(),
    status: "Open" as ConversationStatus,
    type: "Conversation",
    submittedPostchatSurvey: false
    // assignedUser?: {
    //   name: "Floyd Benson",
    //   picture: string;
    // };
    // automationJob?: {
    //   quickReplies: string[];
    //   requstedData: DataFieldRequest[];
    // };
  } as Conversation;

  const subscription: Subscription = {
    id: 0,
    siteId: 0,
    enableWeb: true,
    enableSms: true,
    enableEmail: true,
    enableWhatsapp: true,
    enableFacebook: true,
    enableNetsuite: true,
    enableAutomation: true,
    enableAI: true,
    enableWorkflowRules: true,
    enableFormstack: true,
    enableContacts: true,
    enableKnowledgeBase: true,
    enableInvitations: true,
    enableTicketing: true,
    enableClickToCall: true
  };

  function getPreview() {
    switch (preview) {
      case "Conversation":
        return (
          <ConversationsContext.Provider
            value={{
              joinedConversations: openConvos,
              recentConversations: [],
              loadingConversations: false,
              channels: ["WhatsApp", "Facebook", "SMS"],
              setRecentConversations: () => {}
            }}
          >
            {
              <ConversationBaseContext.Provider
                value={{
                  conversationBase: {
                    id: -1,
                    aiConversation: false,
                    //endConversationButtonEnabled: false,
                    transferToAgentButtonEnabled: false,
                    startTimestamp: new Date().getTime(),
                    status: "Open",
                    assignedUser: {
                      name: "John Smith",
                      picture:
                        "https://velaromessagingstaging.blob.core.windows.net/images/Headshot_M6.png"
                    },
                    automationJob: undefined,
                    submittedPostchatSurvey: false,
                    submittedUnavailableSurvey: false,
                    type: "Conversation"
                  },
                  update: () => {}
                }}
              >
                <MessagesContext.Provider
                  value={{
                    messages: mockMessages,
                    groupedMessages: mockGroupedMessages,
                    loadingMessages: false,
                    loadMoreMessages: async () => {},
                    dispatch: () => {}
                  }}
                >
                  <SiteSettingsContext.Provider
                    value={{
                      settings: {
                        dataDisclosureOptOut: false,
                        blockPersonalEmails: false,
                        enableContactSentimentAgents: false,
                        enableContactSentimentBots: false
                      }
                    }}
                  >
                    <MessengerConversationBaseLayout>
                      <AssignedConversation />
                    </MessengerConversationBaseLayout>
                  </SiteSettingsContext.Provider>
                </MessagesContext.Provider>
              </ConversationBaseContext.Provider>
            }
          </ConversationsContext.Provider>
        );
      case "Landing":
        return (
          <ConversationsContext.Provider
            value={{
              joinedConversations: [],
              recentConversations: [],
              loadingConversations: false,
              channels: ["WhatsApp", "Facebook", "SMS"],
              setRecentConversations: () => {}
            }}
          >
            <SubscriptionsContext.Provider
              value={{ subscription: subscription, loading: false }}
            >
              {<LandingPreview />}
            </SubscriptionsContext.Provider>
          </ConversationsContext.Provider>
        );
      case "LandingOpenConvos": {
        return (
          <ConversationsContext.Provider
            value={{
              joinedConversations: openConvos,
              recentConversations: openConvos,
              loadingConversations: false,
              channels: ["WhatsApp", "Facebook", "SMS"],
              setRecentConversations: () => {}
            }}
          >
            <SubscriptionsContext.Provider
              value={{ subscription: subscription, loading: false }}
            >
              {<LandingPreview />}
            </SubscriptionsContext.Provider>
          </ConversationsContext.Provider>
        );
      }
      case "ConvoList": {
        return (
          <ConversationsContext.Provider
            value={{
              joinedConversations: openConvos,
              recentConversations: openConvos,
              loadingConversations: false,
              channels: ["WhatsApp", "Facebook", "SMS"],
              setRecentConversations: () => {}
            }}
          >
            {<ConversationList />}
          </ConversationsContext.Provider>
        );
      }
      case "Connecting": {
        return (
          <ConversationBaseContext.Provider
            value={{ conversationBase: unassignedConvo, update: () => {} }}
          >
            <MessengerConversationBaseLayout>
              <UnassignedConversation />
            </MessengerConversationBaseLayout>
          </ConversationBaseContext.Provider>
        );
      }
      case "Calendly": {
        return <Calendly />;
      }
      case "WhatsApp": {
        return (
          <ConversationsContext.Provider
            value={{
              joinedConversations: openConvos,
              recentConversations: [],
              loadingConversations: false,
              channels: ["WhatsApp", "Facebook", "SMS"],
              setRecentConversations: () => {}
            }}
          >
            {<WhatsAppStart />}
          </ConversationsContext.Provider>
        );
      }
      case "Facebook": {
        return (
          <ConversationsContext.Provider
            value={{
              joinedConversations: openConvos,
              recentConversations: [],
              loadingConversations: false,
              channels: ["WhatsApp", "Facebook", "SMS"],
              setRecentConversations: () => {}
            }}
          >
            {<FacebookStart />}
          </ConversationsContext.Provider>
        );
      }
      case "SMS": {
        return (
          <ConversationsContext.Provider
            value={{
              joinedConversations: openConvos,
              recentConversations: [],
              loadingConversations: false,
              channels: ["WhatsApp", "Facebook", "SMS"],
              setRecentConversations: () => {}
            }}
          >
            {<SMSStart />}
          </ConversationsContext.Provider>
        );
      }
      case "AI": {
        const minCeiled = Math.ceil(-9999);
        const maxFloored = Math.floor(-1);
        const id = Math.floor(
          Math.random() * (maxFloored - minCeiled) + minCeiled
        );
        return (
          <ConversationsContext.Provider
            value={{
              joinedConversations: openConvos,
              recentConversations: [],
              loadingConversations: false,
              channels: ["WhatsApp", "Facebook", "SMS"],
              setRecentConversations: () => {}
            }}
          >
            {
              <AITestConversationContent
                conversation={{
                  id: id,
                  aiConversation: true,
                  //endConversationButtonEnabled: false,
                  transferToAgentButtonEnabled: false,
                  startTimestamp: new Date().getTime(),
                  status: "Open",
                  assignedUser: {
                    name: "AI Chatbot",
                    picture:
                      "https://assets.website-files.com/5d9bdb47e3398840df15bfe3/61789c30881c14228e8bae66_Live-Chat-customers-8.png"
                  },
                  automationJob: undefined,
                  submittedPostchatSurvey: false,
                  submittedUnavailableSurvey: false,
                  type: "Conversation"
                }}
                contactId={contactIdStr}
                aiConfigId={aiConfigId}
              />
            }
          </ConversationsContext.Provider>
        );
      }

      default:
        return null;
    }
  }

  return (
    <PreviewParentProvider
      onUpdatePreview={(p) => setPreview(p)}
      onUpdateChatWindow={(cw) => setChatWindow(cw)}
      onUpdateAiConfigId={(a) => setAIConfigId(a)}
    >
      <ChatWindowContext.Provider value={chatWindow}>
        <MemoryRouter>{getPreview()}</MemoryRouter>
      </ChatWindowContext.Provider>
    </PreviewParentProvider>
  );
}
