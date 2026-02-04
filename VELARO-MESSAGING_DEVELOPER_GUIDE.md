# Velaro Messaging - Developer Guide

**Welcome to the Velaro Messaging Platform!** This comprehensive guide will help you get up to speed with the codebase, architecture, and development workflows.

## Table of Contents

1. [Quick Start](#quick-start)
2. [Project Overview](#project-overview)
3. [Architecture](#architecture)
4. [Project Structure](#project-structure)
5. [Technologies](#technologies)
6. [Database Models](#database-models)
7. [API Routes & Endpoints](#api-routes--endpoints)
8. [Key Features & Modules](#key-features--modules)
9. [External Integrations](#external-integrations)
10. [Configuration](#configuration)
11. [Development Workflow](#development-workflow)
12. [Testing](#testing)
13. [Debugging Guidelines](#debugging-guidelines)
14. [Common Tasks](#common-tasks)
15. [Troubleshooting](#troubleshooting)

---

## Quick Start

### Prerequisites

- **.NET SDK 9.0+**
- **Node.js 18+** and npm
- **SQL Server** (local or remote)
- **Redis** (for caching and SignalR backplane)
- **Visual Studio 2022** or **VS Code**
- **Azurite** (for local Azure storage emulation)

### Setup Steps

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd velaro-messaging
   ```

2. **Configure backend settings**
   - Create `messaging.development.config` in your velaro folder
   - Set connection strings, Redis, and API keys

3. **Configure frontend environments**

   **client/.env.local:**
   ```env
   VITE_API_URL=https://localhost:5001
   VITE_SIGNALR_URL=https://localhost:5001
   ```

   **messenger/.env.local:**
   ```env
   VITE_API_URL=https://localhost:5001
   VITE_MESSAGING_CLIENT_URL=http://localhost:9002
   ```

4. **Install dependencies**
   ```bash
   # Backend
   cd server/Velaro.Messaging
   dotnet restore

   # Client (Admin App)
   cd ../../client
   npm install

   # Messenger (Customer Widget)
   cd ../messenger
   npm install
   ```

5. **Run database migrations**
   ```bash
   cd server/Velaro.Messaging
   dotnet ef database update --context MessagingContext
   ```

6. **Start all services**
   ```bash
   # From root directory
   ./run.bat
   ```

   This starts:
   - Backend API: https://localhost:5001
   - Client App: http://localhost:9001
   - Messenger Widget: http://localhost:9002

---

## Project Overview

Velaro Messaging is an **enterprise-grade, multi-channel customer communication platform** that enables businesses to engage with customers across:

- **Web Chat** - Real-time browser-based chat
- **SMS** - Text messaging via Twilio
- **Voice/IVR** - Interactive voice response with AI
- **Facebook Messenger** - Social messaging integration
- **Twitter DM** - Direct messages
- **WhatsApp Business** - WhatsApp messaging
- **Email** - Email conversations

### Core Capabilities

- **Multi-channel messaging** with unified conversation management
- **AI-powered automation** using OpenAI/Azure OpenAI
- **Workflow engine** for complex business logic
- **IVR/Voice** with speech recognition and text-to-speech
- **Real-time communication** via SignalR and WebSockets
- **CRM integrations** (NetSuite, Dynamics, Accela)
- **Translation** supporting 40+ languages
- **Co-browsing** for visual assistance
- **Analytics & Reporting** with sentiment analysis

---

## Architecture

### High-Level Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                         Clients                                  │
├─────────────────────────────────────────────────────────────────┤
│  Admin/Agent App    │   Customer Messenger   │   External APIs  │
│  (React + SignalR)  │   (React + SignalR)    │   (Webhooks)     │
└──────────┬──────────┴───────────┬─────────────┴─────────┬────────┘
           │                      │                        │
           └──────────────────────┴────────────────────────┘
                                  │
                    ┌─────────────▼──────────────┐
                    │   API Gateway / Routing    │
                    │   (ASP.NET Core)           │
                    └─────────────┬──────────────┘
                                  │
           ┌──────────────────────┼──────────────────────┐
           │                      │                      │
    ┌──────▼───────┐   ┌─────────▼────────┐   ┌────────▼────────┐
    │ SignalR Hubs │   │  REST API        │   │  WebSocket      │
    │              │   │  Controllers     │   │  Middleware     │
    │ - ClientHub  │   │                  │   │  (IVR Relay)    │
    │ - Messenger  │   │  - Channels      │   │                 │
    │ - Cobrowse   │   │  - Conversations │   └─────────────────┘
    └──────┬───────┘   │  - Messages      │
           │           │  - Workflows     │
           │           │  - CRMs          │
           │           └─────────┬────────┘
           │                     │
           └─────────────────────┘
                      │
         ┌────────────┼────────────┐
         │            │            │
    ┌────▼────┐  ┌───▼────┐  ┌───▼────────┐
    │ Service │  │ Logic  │  │ Integration│
    │ Layer   │  │ Rules  │  │ Services   │
    │         │  │        │  │            │
    └────┬────┘  └───┬────┘  └───┬────────┘
         │           │            │
         └───────────┴────────────┘
                     │
         ┌───────────┴───────────┐
         │                       │
    ┌────▼─────────┐    ┌───────▼─────┐
    │ Data Layer   │    │ External    │
    │              │    │ Services    │
    │ - EF Core    │    │             │
    │ - SQL Server │    │ - Twilio    │
    │ - Redis      │    │ - OpenAI    │
    │ - MongoDB    │    │ - Facebook  │
    └──────────────┘    │ - ElevenLabs│
                        │ - NetSuite  │
                        └─────────────┘
```

### Architectural Patterns

**Layered Architecture:**
- **Presentation Layer:** Controllers, SignalR Hubs, WebSocket Middleware
- **Service Layer:** Business logic, external service integrations
- **Data Access Layer:** Entity Framework, repositories
- **Cross-Cutting Concerns:** Logging, caching, authentication

**Key Patterns Used:**
- **Dependency Injection** - 65+ service registrations
- **Repository Pattern** - Via Entity Framework DbContext
- **Service Pattern** - Encapsulated business logic
- **Hub Pattern** - SignalR for real-time communication
- **Middleware Pattern** - Request/response pipeline customization
- **Strategy Pattern** - Multiple channel implementations

---

## Project Structure

```
velaro-messaging/
│
├── client/                          # Admin/Agent React Application
│   ├── src/
│   │   ├── components/             # Reusable UI components
│   │   ├── pages/                  # Page components
│   │   ├── services/               # API service clients
│   │   ├── store/                  # State management
│   │   ├── hooks/                  # React custom hooks
│   │   └── utils/                  # Utility functions
│   ├── public/                     # Static assets
│   ├── package.json
│   └── vite.config.ts
│
├── messenger/                       # Customer-Facing Chat Widget
│   ├── src/
│   │   ├── components/             # Widget UI components
│   │   ├── services/               # SignalR and API clients
│   │   ├── store/                  # Widget state
│   │   └── utils/
│   ├── public/
│   ├── package.json
│   └── vite.config.ts
│
├── server/                          # .NET Backend Services
│   ├── Velaro.Messaging/           # Main API Project
│   │   ├── Controllers/            # API Endpoints
│   │   │   ├── Channels/          # Channel-specific (Twilio, Facebook, etc.)
│   │   │   ├── CRMs/              # CRM integrations (NetSuite, Dynamics)
│   │   │   ├── Accela/            # Accela Civic CRM
│   │   │   └── *.cs               # Core controllers (Conversations, Messages, etc.)
│   │   │
│   │   ├── Services/              # Business Logic Layer
│   │   │   ├── Workflows/         # Workflow engine services
│   │   │   ├── AI/                # AI and automation services
│   │   │   ├── MessageService.cs
│   │   │   ├── ConversationService.cs
│   │   │   └── ...
│   │   │
│   │   ├── Integrations/          # Third-Party Service Integrations
│   │   │   ├── Twilio/           # SMS, Voice, IVR
│   │   │   ├── Facebook/         # Facebook Messenger
│   │   │   ├── Twitter/          # Twitter DM
│   │   │   ├── WhatsApp/         # WhatsApp Business
│   │   │   ├── Email/            # Email (Mailgun, SendGrid)
│   │   │   ├── AccelaCivic/      # Government CRM
│   │   │   └── ...
│   │   │
│   │   ├── Data/                  # Data Models & EF Context
│   │   │   ├── Context/          # DbContext classes
│   │   │   │   ├── MessagingContext.cs      # Main read/write context
│   │   │   │   └── ReadOnlyMessagingContext.cs
│   │   │   ├── Conversations/    # Conversation entities
│   │   │   ├── Workflows/        # Workflow entities
│   │   │   ├── Invitations/      # Invitation entities
│   │   │   └── ...
│   │   │
│   │   ├── Hubs/                  # SignalR Real-Time Hubs
│   │   │   ├── ClientHub.cs      # Agent/admin hub
│   │   │   ├── MessengerHub.cs   # Customer chat hub
│   │   │   └── CobrowseHub.cs    # Co-browsing hub
│   │   │
│   │   ├── Logic/                 # Business Rules & Validation
│   │   │   └── Rules/            # Workflow and trigger rules
│   │   │
│   │   ├── Extensions/            # Extension Methods
│   │   ├── Cache/                 # Caching Implementations
│   │   ├── Utilities/             # Helper Classes
│   │   ├── Middleware/            # Custom Middleware
│   │   │   └── RelayWebSocketMiddleware.cs  # IVR WebSocket handler
│   │   │
│   │   ├── Program.cs             # Application entry point
│   │   ├── Startup.cs             # Service configuration
│   │   └── appsettings.json       # Configuration
│   │
│   ├── Velaro.Messaging.Tests/    # Unit & Integration Tests
│   │   ├── Services/
│   │   ├── Logic/
│   │   └── Helpers/
│   │
│   └── Velaro.WebJobs.Messaging/  # Background Jobs (Hangfire)
│       ├── Functions/
│       └── Program.cs
│
├── deployment/                     # Deployment Configurations
│   ├── azure/                     # Azure deployment scripts
│   └── docker/                    # Docker configurations
│
├── docs/                           # Comprehensive Documentation
│   ├── architecture/
│   ├── ivr/
│   ├── api/
│   └── ...
│
├── scripts/                        # Utility Scripts
│   ├── AddPronunciationLexicon.sql
│   ├── start_local_ivr.ps1
│   └── ...
│
├── run.bat                         # Start all services
└── README.md
```

---

## Technologies

### Backend (.NET)

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 9.0 | Core framework |
| ASP.NET Core | 9.0 | Web API and middleware |
| Entity Framework Core | 9.0 | ORM for SQL Server |
| SignalR | 9.0 | Real-time communication |
| SQL Server | Latest | Primary database |
| Redis | Latest | Caching & SignalR backplane |
| Hangfire | Latest | Background job processing |
| NLog | Latest | Logging framework |

### Key NuGet Packages

```xml
<PackageReference Include="Azure.AI.OpenAI" Version="2.1.0-beta.2" />
<PackageReference Include="Twilio" Version="7.12.0" />
<PackageReference Include="MongoDB.Driver" Version="3.0.0" />
<PackageReference Include="SendGrid" Version="9.29.3" />
<PackageReference Include="MaxMind.GeoIP2" Version="5.4.1" />
<PackageReference Include="ChatGptNet" Version="3.3.9" />
<PackageReference Include="pythonnet" Version="3.1.0" />
<PackageReference Include="HtmlSanitizer" Version="8.2.871-beta" />
<PackageReference Include="StackExchange.Redis" Version="2.8.16" />
```

### Frontend

**Client (Admin App):**
```json
{
  "react": "^18.2.0",
  "typescript": "^5.6.3",
  "vite": "^6.0.1",
  "@microsoft/signalr": "^5.0.4",
  "tailwindcss": "^3.4.17",
  "@tremor/react": "^3.18.4",
  "react-quill": "^2.0.0",
  "i18next": "^24.1.0",
  "react-router-dom": "^6.28.0"
}
```

**Messenger (Customer Widget):**
```json
{
  "react": "^18.2.0",
  "typescript": "^5.6.3",
  "vite": "^6.0.1",
  "@microsoft/signalr": "^5.0.4",
  "tailwindcss": "^3.4.17",
  "dompurify": "^3.2.3"
}
```

---

## Database Models

### Entity Relationship Overview

The database uses **Entity Framework Core** with a **code-first** approach and supports **multi-tenancy** via `SiteId`.

### Core Entities

#### ConversationBase (Abstract)

```csharp
public abstract class ConversationBase
{
    public int Id { get; set; }
    public int SiteId { get; set; }              // Tenant ID
    public string Type { get; set; }             // "Conversation" or "Call"
    public string? Source { get; set; }          // "Web", "Facebook", "TwilioIvr", etc.
    public ConversationStatus Status { get; set; }
    public int? ContactId { get; set; }
    public Contact? Contact { get; set; }
    public int? AssignedUserId { get; set; }
    public WorkspaceUser? AssignedUser { get; set; }
    public int? TeamId { get; set; }
    public Team? Team { get; set; }
    public int? WorkflowJobId { get; set; }
    public WorkflowJob? WorkflowJob { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    // Navigation properties
    public List<Message> Messages { get; set; }
    public List<ConversationNote> Notes { get; set; }
    public List<ConversationTag> Tags { get; set; }
}
```

**Discriminator Pattern:**
- **Type**: `"Conversation"` or `"Call"`
- **Source** (for Conversations): `"Web"`, `"Facebook"`, `"Twitter"`, `"TwilioSms"`, `"TwilioIvr"`, `"Email"`, `"WhatsApp"`

#### Message

```csharp
public class Message
{
    public int Id { get; set; }
    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; }
    public string Body { get; set; }              // Message content
    public string? TranslatedBody { get; set; }   // Auto-translated text
    public string? Language { get; set; }         // Detected language
    public MessageDirection Direction { get; set; } // Incoming/Outgoing
    public int? SenderId { get; set; }            // User ID if sent by agent
    public WorkspaceUser? Sender { get; set; }
    public DateTime Timestamp { get; set; }
    public bool IsRead { get; set; }

    public List<MessageAttachment> Attachments { get; set; }
    public List<MessageTranslation> Translations { get; set; }
}
```

#### Contact

```csharp
public class Contact
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public Dictionary<string, object>? CustomFields { get; set; }

    public List<Conversation> Conversations { get; set; }
}
```

#### WorkflowJob

```csharp
public class WorkflowJob
{
    public int Id { get; set; }
    public int WorkflowId { get; set; }
    public Workflow Workflow { get; set; }
    public int? ConversationId { get; set; }
    public Conversation? Conversation { get; set; }
    public WorkflowJobStatus Status { get; set; }
    public string? CurrentNodeId { get; set; }
    public Dictionary<string, object>? Variables { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

### Channel-Specific Entities

#### TwilioIntegration

```csharp
public class TwilioIntegration
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public string PhoneNumber { get; set; }
    public string AccountSid { get; set; }
    public string AuthToken { get; set; }         // Encrypted
    public string? FriendlyName { get; set; }
    public IntegrationType Type { get; set; }     // SMS, Voice, WhatsApp
    public bool IsActive { get; set; }
}
```

#### IVRVoiceConfiguration

```csharp
public class IVRVoiceConfiguration
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public string Provider { get; set; }          // "ElevenLabs", "Azure"
    public string VoiceId { get; set; }           // Voice identifier
    public string Model { get; set; }             // TTS model
    public decimal Speed { get; set; }            // Speech rate (0.5-2.0)
    public decimal Stability { get; set; }        // Voice stability
    public decimal Similarity { get; set; }       // Voice similarity
    public bool UseConversationalMode { get; set; }
    public bool ReportInputDuringAgentSpeech { get; set; }
    public int InterruptionThresholdMs { get; set; }
}
```

### Entity Framework Features

**Encryption:** Sensitive fields use `EncryptedValueConverter`:
```csharp
builder.Property(e => e.AuthToken)
    .HasConversion(new EncryptedValueConverter());
```

**Indexes:** Optimized for tenant queries:
```csharp
builder.HasIndex(c => new { c.SiteId, c.Status, c.StartTime });
```

**Soft Deletes:** Many entities use status flags instead of deletion:
```csharp
public ConversationStatus Status { get; set; } // Active, Archived, Deleted
```

**Concurrency Tokens:**
```csharp
builder.Property(c => c.Status).IsConcurrencyToken();
```

---

## API Routes & Endpoints

### Base URL
- **Development:** `https://localhost:5001`
- **Production:** Configured in deployment

### Authentication
Most endpoints require JWT authentication:
```
Authorization: Bearer <jwt-token>
```

### Channel Controllers

#### Twilio Voice (IVR)

**[TwilioVoiceWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/TwilioVoiceWebhookController.cs)**

```
POST   /twilio/webhook/voice/start        - Start IVR call (creates conversation + TwiML)
POST   /twilio/webhook/voice/status       - Call status updates
POST   /twilio/webhook/voice/recording    - Handle call recordings
```

**WebSocket:**
```
WS     /ws/elevenlabs/{conversationId}    - Real-time voice streaming
```

#### Twilio SMS

**[TwilioWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/TwilioWebhookController.cs)**

```
POST   /twilio/webhook/incoming           - Receive SMS messages
POST   /twilio/webhook/status             - SMS delivery status
```

#### Facebook Messenger

**[FacebookWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/FacebookWebhookController.cs)**

```
GET    /facebook/webhook                  - Webhook verification
POST   /facebook/webhook                  - Receive messages/events
```

#### WhatsApp

**[WhatsAppWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/WhatsAppWebhookController.cs)**

```
GET    /whatsapp/webhook                  - Webhook verification
POST   /whatsapp/webhook                  - Receive messages/status
```

#### Email

**[EmailWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/EmailWebhookController.cs)**

```
POST   /email/webhook/incoming            - Receive inbound emails (Mailgun)
```

### Core API Controllers

#### Conversations

**[ConversationsController.cs](server/Velaro.Messaging/Controllers/ConversationsController.cs)**

```
GET    /api/conversations                 - List conversations (paginated)
GET    /api/conversations/{id}            - Get conversation details
POST   /api/conversations                 - Create new conversation
PUT    /api/conversations/{id}            - Update conversation
DELETE /api/conversations/{id}            - Archive conversation
POST   /api/conversations/{id}/assign     - Assign to agent/team
POST   /api/conversations/{id}/transfer   - Transfer conversation
POST   /api/conversations/{id}/close      - Close conversation
```

#### Messages

**[MessagesController.cs](server/Velaro.Messaging/Controllers/MessagesController.cs)**

```
GET    /api/messages/conversation/{id}    - Get messages for conversation
POST   /api/messages                      - Send message
POST   /api/messages/translate            - Translate message
POST   /api/messages/{id}/attachments     - Upload attachment
```

#### Contacts

**[ContactsController.cs](server/Velaro.Messaging/Controllers/ContactsController.cs)**

```
GET    /api/contacts                      - List contacts
GET    /api/contacts/{id}                 - Get contact details
POST   /api/contacts                      - Create contact
PUT    /api/contacts/{id}                 - Update contact
DELETE /api/contacts/{id}                 - Delete contact
POST   /api/contacts/search               - Search contacts
```

#### Users

**[UsersController.cs](server/Velaro.Messaging/Controllers/UsersController.cs)**

```
GET    /api/users                         - List workspace users
GET    /api/users/{id}                    - Get user details
POST   /api/users                         - Create user
PUT    /api/users/{id}                    - Update user
DELETE /api/users/{id}                    - Deactivate user
PUT    /api/users/{id}/availability       - Update availability status
```

### Configuration Controllers

#### IVR Voice Configuration

**[IVRVoiceConfigurationsController.cs](server/Velaro.Messaging/Controllers/IVRVoiceConfigurationsController.cs)**

```
GET    /api/ivrvoiceconfigurations        - Get voice config for site
POST   /api/ivrvoiceconfigurations        - Create voice config
PUT    /api/ivrvoiceconfigurations/{id}   - Update voice config
POST   /api/ivrvoiceconfigurations/test   - Test voice settings
```

#### Pronunciation Lexicons

**[PronunciationLexiconsController.cs](server/Velaro.Messaging/Controllers/PronunciationLexiconsController.cs)**

```
GET    /api/pronunciationlexicons         - List pronunciation rules
POST   /api/pronunciationlexicons         - Add pronunciation rule
PUT    /api/pronunciationlexicons/{id}    - Update rule
DELETE /api/pronunciationlexicons/{id}    - Delete rule
```

#### Workflows

**[WorkflowsController.cs](server/Velaro.Messaging/Controllers/WorkflowsController.cs)**

```
GET    /api/workflows                     - List workflows
GET    /api/workflows/{id}                - Get workflow definition
POST   /api/workflows                     - Create workflow
PUT    /api/workflows/{id}                - Update workflow
DELETE /api/workflows/{id}                - Delete workflow
POST   /api/workflows/{id}/activate       - Activate workflow
POST   /api/workflows/{id}/test           - Test workflow
```

### CRM Controllers

#### NetSuite

**[NetSuiteController.cs](server/Velaro.Messaging/Controllers/CRMs/NetSuiteController.cs)**

```
GET    /api/crms/netsuite/customers       - Search NetSuite customers
GET    /api/crms/netsuite/cases           - Get support cases
POST   /api/crms/netsuite/cases           - Create support case
```

#### Accela Civic

**[AccelaController.cs](server/Velaro.Messaging/Controllers/Accela/AccelaController.cs)**

```
GET    /api/accela/search                 - Search records
GET    /api/accela/record/{id}            - Get record details
POST   /api/accela/case                   - Create case
```

### SignalR Hubs

#### ClientHub (Agent/Admin)

**[ClientHub.cs](server/Velaro.Messaging/Hubs/ClientHub.cs)**

```
/ClientHub

Methods:
- JoinSite(siteId)                         - Join site room
- JoinConversation(conversationId)         - Monitor conversation
- SendTypingIndicator(conversationId)      - Send typing status
- UpdatePresence(status)                   - Update online/away/busy
```

**Server-to-Client Events:**
```csharp
- NewMessage(message)                      - New message received
- ConversationStatusChanged(conversation)  - Status updated
- ConversationAssigned(conversation)       - Conversation assigned
- AgentTyping(conversationId, userId)      - Agent typing indicator
```

#### MessengerHub (Customer)

**[MessengerHub.cs](server/Velaro.Messaging/Hubs/MessengerHub.cs)**

```
/MessengerHub

Methods:
- JoinConversation(conversationId, visitorId)
- SendMessage(conversationId, message)
- SendTypingIndicator(conversationId)
```

**Server-to-Client Events:**
```csharp
- ReceiveMessage(message)
- AgentJoined(agentName)
- AgentTyping()
- ConversationClosed()
```

---

## Key Features & Modules

### 1. IVR (Interactive Voice Response)

**Purpose:** Handle inbound phone calls with AI-powered voice conversations.

**Flow:**

1. **Call Initiation:**
   ```
   Twilio → POST /twilio/webhook/voice/start
   ```
   - Creates `TwilioIvrConversation`
   - Creates `WorkflowJob` if workflow configured
   - Returns TwiML with `<Connect><ConversationRelay>` pointing to WebSocket

2. **WebSocket Connection:**
   ```
   Twilio → WS /ws/elevenlabs/{conversationId}
   ```
   - Handled by [RelayWebSocketMiddleware.cs](server/Velaro.Messaging/Services/RelayWebSocketMiddleware.cs)
   - Validates Twilio signature
   - Loads conversation + WorkflowJob (MUST include `.Include(c => c.WorkflowJob)`)

3. **Voice Interaction:**
   - Customer speaks → Speech-to-text → Workflow processes input
   - Workflow generates response → Text-to-speech (ElevenLabs) → Customer hears

**Key Services:**
- **[TwilioIvrService.cs](server/Velaro.Messaging/Services/TwilioIvrService.cs)** - Core IVR logic
- **[RelayWebSocketMiddleware.cs](server/Velaro.Messaging/Services/RelayWebSocketMiddleware.cs)** - WebSocket handler
- **[PronunciationNormalizationService.cs](server/Velaro.Messaging/Services/PronunciationNormalizationService.cs)** - Text normalization for TTS

**Configuration:**
```csharp
IVRVoiceConfiguration:
- Provider: "ElevenLabs"
- VoiceId: "21m00Tcm4TlvDq8ikWAM" (Rachel)
- Model: "eleven_turbo_v2_5"
- Speed: 1.0
- Stability: 1.0
- Similarity: 1.0
- UseConversationalMode: true
- InterruptionThresholdMs: 250
```

**Voice Settings Override (Azure App Settings):**
```
ElevenLabs__VoiceId
ElevenLabs__Model
ElevenLabs__Speed
ElevenLabs__Stability
ElevenLabs__Similarity
```

### 2. Multi-Channel Messaging

**Supported Channels:**

| Channel | Integration | Entry Point |
|---------|-------------|-------------|
| Web Chat | SignalR | [MessengerHub.cs](server/Velaro.Messaging/Hubs/MessengerHub.cs) |
| SMS | Twilio | [TwilioWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/TwilioWebhookController.cs) |
| Voice | Twilio + ElevenLabs | [TwilioVoiceWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/TwilioVoiceWebhookController.cs) |
| Facebook | Graph API | [FacebookWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/FacebookWebhookController.cs) |
| WhatsApp | Twilio/Cloud API | [WhatsAppWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/WhatsAppWebhookController.cs) |
| Email | Mailgun/SendGrid | [EmailWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/EmailWebhookController.cs) |
| Twitter | Twitter API | [TwitterWebhookController.cs](server/Velaro.Messaging/Controllers/Channels/TwitterWebhookController.cs) |

**Unified Conversation Model:**
All channels use the same `Conversation` entity with different `Source` discriminators, enabling:
- Cross-channel conversation history
- Unified agent inbox
- Consistent workflow execution

### 3. Workflows

**Purpose:** Automate conversation flows with visual workflow builder.

**Components:**
- **[WorkflowService.cs](server/Velaro.Messaging/Services/Workflows/WorkflowService.cs)** - CRUD operations
- **[WorkflowJobRunner.cs](server/Velaro.Messaging/Services/Workflows/WorkflowJobRunner.cs)** - Executes workflow nodes
- **[WorkflowJobProcessor.cs](server/Velaro.Messaging/Services/Workflows/WorkflowJobProcessor.cs)** - Processes job queue

**Node Types:**
- **Message Node** - Send predefined or AI-generated message
- **Collect Data Node** - Gather customer input (text, DTMF, choice)
- **Condition Node** - Branch based on variables/rules
- **Integration Node** - Call external API (CRM, database, webhook)
- **Transfer Node** - Escalate to human agent or another workflow
- **Delay Node** - Wait before continuing
- **Script Node** - Execute custom JavaScript/Python

**Example Workflow:**
```json
{
  "id": 1,
  "name": "IVR Support Flow",
  "trigger": { "type": "InboundCall" },
  "nodes": [
    { "id": "1", "type": "Message", "text": "Welcome! Are you calling about an order?" },
    { "id": "2", "type": "CollectData", "variable": "reason", "options": ["Order", "Support", "Sales"] },
    { "id": "3", "type": "Condition", "variable": "reason", "branches": [...] },
    { "id": "4", "type": "Integration", "service": "NetSuite", "action": "SearchOrders" },
    { "id": "5", "type": "Transfer", "destination": "Agent" }
  ]
}
```

### 4. AI & Automation

**Services:**
- **[AIService.cs](server/Velaro.Messaging/Services/AIService.cs)** - OpenAI/Azure OpenAI integration
- **[OpenAIService.cs](server/Velaro.Messaging/Services/OpenAIService.cs)** - GPT chat completions
- **[SentimentAnalyzer.cs](server/Velaro.Messaging/Services/SentimentAnalyzer.cs)** - Sentiment analysis

**Automation Types:**
- **[WebAutomationService.cs](server/Velaro.Messaging/Services/Automations/WebAutomationService.cs)** - Web chat bots
- **[WhatsAppAutomationService.cs](server/Velaro.Messaging/Services/Automations/WhatsAppAutomationService.cs)** - WhatsApp bots
- **[IvrAutomationService.cs](server/Velaro.Messaging/Services/Automations/IvrAutomationService.cs)** - Voice bots

**Features:**
- GPT-4 integration for intelligent responses
- Context-aware conversations
- Function calling for tool use
- Vector search for knowledge base
- Custom action execution

### 5. Real-Time Communication

**SignalR Hubs:**

**ClientHub** - Agent/Admin real-time updates:
```typescript
// Client connects
connection.start().then(() => {
  connection.invoke("JoinSite", siteId);
  connection.invoke("JoinConversation", conversationId);
});

// Listen for events
connection.on("NewMessage", (message) => {
  // Update UI with new message
});

connection.on("ConversationAssigned", (conversation) => {
  // Notification: new conversation assigned
});
```

**MessengerHub** - Customer chat:
```typescript
// Customer connects
connection.start().then(() => {
  connection.invoke("JoinConversation", conversationId, visitorId);
});

// Send message
connection.invoke("SendMessage", conversationId, messageText);

// Receive messages
connection.on("ReceiveMessage", (message) => {
  // Display message in chat
});
```

**Features:**
- Typing indicators
- Online presence
- Message delivery receipts
- Real-time conversation updates
- Agent availability status

### 6. Translation System

**Service:** [GoogleTranslateService.cs](server/Velaro.Messaging/Services/GoogleTranslateService.cs)

**Supported Languages:** 40+ (English, Spanish, French, German, Chinese, Arabic, etc.)

**Flow:**
1. Customer sends message in their language
2. System detects language
3. Message auto-translated to agent's language
4. Agent responds in their language
5. Response auto-translated to customer's language

**Storage:**
```csharp
Message {
  Body: "Hola, necesito ayuda",           // Original
  TranslatedBody: "Hello, I need help",   // Translated
  Language: "es"                          // Detected
}

MessageTranslation {
  OriginalLanguage: "es",
  TargetLanguage: "en",
  TranslatedText: "Hello, I need help"
}
```

### 7. CRM Integrations

#### NetSuite

**Service:** [NetSuiteService.cs](server/Velaro.Messaging/Services/CRMs/NetSuiteService.cs)

**Authentication:** OAuth 1.0

**Capabilities:**
- Search customers by email/phone
- Retrieve customer details
- Create support cases
- Update cases
- RESTlet integration for custom operations

#### Microsoft Dynamics

**Service:** [DynamicsService.cs](server/Velaro.Messaging/Services/CRMs/DynamicsService.cs)

**Capabilities:**
- Contact lookup
- Case management
- Account information

#### Accela Civic (Government CRM)

**Location:** [AccelaCivicController.cs](server/Velaro.Messaging/Controllers/Accela/AccelaController.cs)

**Capabilities:**
- Record search (permits, inspections, etc.)
- Case creation
- Document retrieval
- Address validation

### 8. Co-Browsing

**Service:** [CobrowseService.cs](server/Velaro.Messaging/Services/CobrowseService.cs)

**Hub:** [CobrowseHub.cs](server/Velaro.Messaging/Hubs/CobrowseHub.cs) at `/EventHub`

**Features:**
- Screen sharing
- Agent cursor control
- Synchronized scrolling
- Session recording (rrweb)
- Element highlighting

**Flow:**
1. Customer initiates co-browse session
2. Agent accepts invitation
3. Customer's DOM events streamed to agent via SignalR
4. Agent views customer's screen in real-time
5. Agent can optionally take control

### 9. Routing & Assignment

**Service:** [RoutingService.cs](server/Velaro.Messaging/Services/RoutingService.cs)

**Routing Types:**
- **Skill-based** - Route to agents with specific skills
- **Team-based** - Route to specific teams
- **Round-robin** - Distribute evenly across agents
- **Availability-based** - Only route to available agents

**Configuration:**
```csharp
RoutingConfig {
  TeamId: 1,
  RoutingType: "SkillBased",
  MaxConversationsPerAgent: 5,
  OverflowAction: "Queue",      // or "Voicemail"
  SkillIds: [1, 2, 3]
}
```

---

## External Integrations

### Communication Services

#### Twilio
**Purpose:** SMS, Voice, WhatsApp messaging

**Configuration:**
```csharp
TwilioIntegration {
  AccountSid: "AC...",
  AuthToken: "***",              // Encrypted
  PhoneNumber: "+14155551234",
  Type: IntegrationType.Voice,   // or SMS, WhatsApp
  IsActive: true
}
```

**Webhook Validation:**
```csharp
// All Twilio webhooks validate signatures
var signature = Request.Headers["X-Twilio-Signature"];
var isValid = TwilioRequestValidator.Validate(url, parameters, signature, authToken);
```

#### ElevenLabs (Text-to-Speech)
**Purpose:** High-quality voice synthesis for IVR

**API:** Real-time WebSocket streaming

**Configuration:**
- API Key: Stored in Azure App Settings
- Voice IDs: Configured per site in `IVRVoiceConfiguration`

#### Facebook Messenger
**Purpose:** Social messaging integration

**Webhook Events:**
- `messages` - Incoming messages
- `messaging_postbacks` - Button clicks
- `message_deliveries` - Delivery receipts
- `message_reads` - Read receipts

#### WhatsApp Business
**Purpose:** WhatsApp messaging via Cloud API

**Features:**
- Text messages
- Media (images, videos, documents)
- Quick replies
- List messages
- Template messages

### AI/ML Services

#### OpenAI / Azure OpenAI
**Purpose:** GPT-4 powered conversations and automation

**Configuration:**
```csharp
OpenAIConfig {
  ApiKey: "sk-...",              // Or Azure endpoint + key
  Model: "gpt-4",
  MaxTokens: 500,
  Temperature: 0.7
}
```

**Usage:**
```csharp
var response = await aiService.GetChatCompletionAsync(
    messages: conversationHistory,
    functions: availableFunctions,
    temperature: 0.7
);
```

#### Google Cloud Translation
**Purpose:** Multi-language message translation

**API:** Cloud Translation API v3

**Configuration:**
- API Key: Stored in app settings
- Caching: Redis cache for frequent translations

### Infrastructure

#### Azure Services
- **SignalR Service** - Scalable real-time messaging
- **Blob Storage** - File attachments, recordings
- **App Service** - Hosting
- **SQL Database** - Primary data store

#### Redis
**Purpose:** Caching, SignalR backplane, Hangfire storage

**Configuration:**
```json
{
  "Redis": {
    "ConnectionString": "localhost:6379",
    "InstanceName": "VelaroMessaging:"
  }
}
```

**Cache Types:**
- **AppCache** - Application-level
- **MemoryCache** - In-memory
- **RedisCache** - Distributed

#### Hangfire
**Purpose:** Background job processing

**Jobs:**
- Rule evaluation
- Scheduled workflows
- Report generation
- Data cleanup
- External sync

**Dashboard:** `/hangfire` (requires authentication)

---

## Configuration

### Backend Configuration Files

#### appsettings.json
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "MessagingContext": "Server=...;Database=VelaroMessaging;...",
    "ReadOnlyMessagingContext": "Server=...;Database=VelaroMessaging;ApplicationIntent=ReadOnly;...",
    "ConfigContext": "Server=...;Database=VelaroConfig;..."
  },
  "Redis": {
    "ConnectionString": "localhost:6379",
    "InstanceName": "VelaroMessaging:"
  },
  "AzureSignalR": {
    "ConnectionString": "Endpoint=https://...;AccessKey=...;Version=1.0;"
  },
  "JWT": {
    "Secret": "your-secret-key-here-min-32-chars",
    "Issuer": "VelaroMessaging",
    "Audience": "VelaroMessaging",
    "ExpirationMinutes": 480
  },
  "OpenAI": {
    "ApiKey": "sk-...",
    "Organization": "org-..."
  },
  "Scraper": {
    "ApiUrl": "http://localhost:8000",
    "ApiKey": "velaro-scraper-dev-key-12345"
  }
}
```

#### messaging.development.config (Local Development)
This file should be created in your local velaro folder (not checked into source control):

```xml
<configuration>
  <connectionStrings>
    <add name="MessagingContext" connectionString="Server=localhost;Database=VelaroMessaging;Trusted_Connection=True;TrustServerCertificate=True;" />
    <add name="ReadOnlyMessagingContext" connectionString="Server=localhost;Database=VelaroMessaging;Trusted_Connection=True;TrustServerCertificate=True;" />
  </connectionStrings>
  <appSettings>
    <add key="RedisConnectionString" value="localhost:6379" />
    <add key="JwtSecret" value="your-development-secret-key-here" />
    <add key="OpenAI:ApiKey" value="sk-..." />
    <add key="ElevenLabs:ApiKey" value="..." />
    <add key="Twilio:AccountSid" value="AC..." />
    <add key="Twilio:AuthToken" value="..." />
  </appSettings>
</configuration>
```

### Frontend Configuration

#### client/.env.local
```env
VITE_API_URL=https://localhost:5001
VITE_SIGNALR_URL=https://localhost:5001
VITE_ENVIRONMENT=development
```

#### messenger/.env.local
```env
VITE_API_URL=https://localhost:5001
VITE_MESSAGING_CLIENT_URL=http://localhost:9002
VITE_ENVIRONMENT=development
```

### Azure App Settings (Production)

Override settings without code changes:
```
ElevenLabs__VoiceId=21m00Tcm4TlvDq8ikWAM
ElevenLabs__Model=eleven_turbo_v2_5
ElevenLabs__Speed=1.0
ConnectionStrings__MessagingContext=Server=...
```

---

## Development Workflow

### Local Development Setup

1. **Database Setup**
   ```bash
   # Apply migrations
   cd server/Velaro.Messaging
   dotnet ef database update --context MessagingContext

   # Seed test data (if available)
   dotnet run --seed
   ```

2. **Start Redis**
   ```bash
   # Using Docker
   docker run -d -p 6379:6379 redis:latest

   # Or install locally
   # Windows: Memurai or Redis for Windows
   # Mac: brew install redis && brew services start redis
   ```

3. **Start Azurite (Azure Storage Emulator)**
   ```bash
   npm install -g azurite
   azurite --silent --location c:\azurite --debug c:\azurite\debug.log
   ```

4. **Start Backend**
   ```bash
   cd server/Velaro.Messaging
   dotnet run
   ```
   API available at: https://localhost:5001

5. **Start Client (Admin App)**
   ```bash
   cd client
   npm install
   npm run dev
   ```
   Client available at: http://localhost:9001

6. **Start Messenger (Customer Widget)**
   ```bash
   cd messenger
   npm install
   npm run dev
   ```
   Messenger available at: http://localhost:9002

### Testing SMS/Voice with Ngrok

For testing Twilio webhooks locally:

1. **Install ngrok**
   ```bash
   choco install ngrok
   # or download from https://ngrok.com/
   ```

2. **Start tunnel**
   ```bash
   ngrok http https://localhost:5001
   ```

3. **Configure Twilio**
   - Copy ngrok HTTPS URL (e.g., `https://abc123.ngrok.io`)
   - Go to Twilio Console → Phone Numbers
   - Set webhook URLs:
     - **SMS:** `https://abc123.ngrok.io/twilio/webhook/incoming`
     - **Voice:** `https://abc123.ngrok.io/twilio/webhook/voice/start`

4. **Test**
   - Send SMS to your Twilio number
   - Call your Twilio number
   - Watch Visual Studio debugger hit breakpoints

### Database Migrations

**Create Migration:**
```bash
cd server/Velaro.Messaging
dotnet ef migrations add <MigrationName> --context MessagingContext
```

**Apply Migration:**
```bash
dotnet ef database update --context MessagingContext
```

**Rollback Migration:**
```bash
dotnet ef database update <PreviousMigrationName> --context MessagingContext
```

**Generate SQL Script:**
```bash
dotnet ef migrations script --context MessagingContext --output migration.sql
```

### Code Formatting

**Backend (C#):**
- Follow standard .NET naming conventions
- Use EditorConfig settings
- Run code cleanup in Visual Studio

**Frontend (TypeScript/React):**
- ESLint + Prettier configured
- Run linting:
  ```bash
  npm run lint
  npm run lint:fix
  ```

### Git Workflow

1. **Create feature branch**
   ```bash
   git checkout -b feature/AM-1234_short-description
   ```

2. **Make changes and commit**
   ```bash
   git add .
   git commit -m "feat: add IVR voice configuration API

   - Added IVRVoiceConfigurationsController
   - Created voice config entity and migrations
   - Implemented ElevenLabs provider settings

   Co-Authored-By: Claude Sonnet 4.5 <noreply@anthropic.com>"
   ```

3. **Push and create PR**
   ```bash
   git push origin feature/AM-1234_short-description

   # Create PR using GitHub CLI
   gh pr create --title "Add IVR voice configuration API" --body "..."
   ```

---

## Testing

### Running Tests

**Backend Tests:**
```bash
cd server/Velaro.Messaging.Tests
dotnet test

# With coverage
dotnet test /p:CollectCoverage=true
```

**Frontend Tests:**
```bash
# Client
cd client
npm test

# Messenger
cd messenger
npm test
```

### Test Structure

**Backend:**
```
Velaro.Messaging.Tests/
├── Services/
│   ├── MessageServiceTests.cs
│   ├── ConversationServiceTests.cs
│   └── WorkflowServiceTests.cs
├── Logic/
│   └── Rules/
│       └── RuleEngineTests.cs
├── Integrations/
│   ├── TwilioApiTests.cs
│   ├── FacebookWebhookHandlerTests.cs
│   └── TwitterWebhookHandlerTests.cs
├── Helpers/
│   └── TestHelpers.cs
└── Stubs/
    └── MockServices.cs
```

**Example Test:**
```csharp
[TestClass]
public class MessageServiceTests
{
    private MessagingContext _context;
    private MessageService _messageService;

    [TestInitialize]
    public void Setup()
    {
        // Setup in-memory database
        var options = new DbContextOptionsBuilder<MessagingContext>()
            .UseInMemoryDatabase(databaseName: "TestDb")
            .Options;

        _context = new MessagingContext(options);
        _messageService = new MessageService(_context, ...);
    }

    [TestMethod]
    public async Task SendMessage_ValidMessage_Success()
    {
        // Arrange
        var conversation = new Conversation { Id = 1, SiteId = 1 };
        _context.Conversations.Add(conversation);
        await _context.SaveChangesAsync();

        // Act
        var result = await _messageService.SendMessageAsync(
            conversationId: 1,
            body: "Test message",
            senderId: 1
        );

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual("Test message", result.Body);
    }
}
```

### Integration Testing

For testing external integrations:
- Use stub services for Twilio, Facebook, etc.
- Mock HTTP responses with test data
- Use Twilio test credentials for sandbox testing

---

## Debugging Guidelines

### CRITICAL: Always Trace Code First

When debugging ANY bug, especially "random" or intermittent errors:

1. **DO NOT GUESS** based on user descriptions
2. **DO NOT** suggest possible causes without reading the code
3. **TRACE THE FULL CODE PATH** from entry point to error:
   - Read the controller/entry point
   - Follow each method call
   - Check database queries for missing `.Include()` statements
   - Verify all required relationships are loaded

### The Anti-Pattern: Guessing

**DON'T DO THIS:**
```
User: "I'm getting random system errors in IVR"
Developer: "It's probably a race condition or channel switching issue"
→ Hours wasted fixing symptoms
```

**DO THIS:**
```
User: "I'm getting random system errors in IVR"
Developer: "Let me trace the actual code path..."
→ Reads TwilioVoiceWebhookController.Start()
→ Follows to WebSocket handler
→ Checks database query
→ Finds: Missing .Include(c => c.WorkflowJob)
→ Root cause found in 5 minutes
```

### Entity Framework Debugging

**Common Bug: Missing `.Include()`**

```csharp
// BAD - WorkflowJob will be null
var conversation = await context.Conversations
    .Include(c => c.Contact)
    .FirstOrDefaultAsync(c => c.Id == id);

// conversation.WorkflowJob is null → NullReferenceException

// GOOD - WorkflowJob loaded
var conversation = await context.Conversations
    .Include(c => c.Contact)
    .Include(c => c.WorkflowJob)      // ✓ Include WorkflowJob
    .FirstOrDefaultAsync(c => c.Id == id);
```

**Checklist:**
- [ ] Did I read the actual code?
- [ ] Did I trace the full execution path?
- [ ] Did I check for missing `.Include()` in EF queries?
- [ ] Am I fixing ROOT CAUSE or symptoms?

### Logging

**Backend Logging:**
```csharp
// Use LoggingService<T>
private readonly LoggingService<MyService> _logger;

public MyService(LoggingService<MyService> logger)
{
    _logger = logger;
}

public void DoSomething()
{
    _logger.LogInformation("Doing something...");
    _logger.LogError(ex, "Something went wrong");
}
```

**Log Levels:**
- **Trace** - Very detailed, not in production
- **Debug** - Debugging information
- **Information** - General informational messages
- **Warning** - Warning messages
- **Error** - Error messages with exceptions
- **Critical** - Critical failures

**View Logs:**
- Development: Visual Studio Output window
- Production: Azure Application Insights or Loggly (configured in nlog.config)

---

## Common Tasks

### Add a New Channel Integration

1. **Create integration entity**
   ```csharp
   // Data/Integrations/MyChannelIntegration.cs
   public class MyChannelIntegration
   {
       public int Id { get; set; }
       public int SiteId { get; set; }
       public string ApiKey { get; set; }
       public bool IsActive { get; set; }
   }
   ```

2. **Add DbSet to context**
   ```csharp
   // Data/Context/MessagingContext.cs
   public DbSet<MyChannelIntegration> MyChannelIntegrations { get; set; }
   ```

3. **Create migration**
   ```bash
   dotnet ef migrations add AddMyChannelIntegration --context MessagingContext
   dotnet ef database update --context MessagingContext
   ```

4. **Create webhook controller**
   ```csharp
   // Controllers/Channels/MyChannelWebhookController.cs
   [ApiController]
   [Route("mychannel/webhook")]
   public class MyChannelWebhookController : ControllerBase
   {
       [HttpPost]
       public async Task<IActionResult> HandleWebhook([FromBody] WebhookPayload payload)
       {
           // Process incoming message
           // Create conversation if new
           // Send response
           return Ok();
       }
   }
   ```

5. **Create service**
   ```csharp
   // Services/MyChannelService.cs
   public class MyChannelService
   {
       public async Task SendMessageAsync(int conversationId, string text)
       {
           // Call external API to send message
       }
   }
   ```

6. **Register service in Startup.cs**
   ```csharp
   services.AddScoped<MyChannelService>();
   ```

### Add a New Workflow Node Type

1. **Define node model**
   ```csharp
   // Data/Workflows/WorkflowNode.cs
   public class MyCustomNode : WorkflowNode
   {
       public string CustomProperty { get; set; }
   }
   ```

2. **Implement node executor**
   ```csharp
   // Services/Workflows/Executors/MyCustomNodeExecutor.cs
   public class MyCustomNodeExecutor : INodeExecutor
   {
       public async Task<NodeExecutionResult> ExecuteAsync(
           WorkflowNode node,
           WorkflowJobContext context)
       {
           var customNode = (MyCustomNode)node;

           // Execute custom logic

           return new NodeExecutionResult
           {
               Success = true,
               NextNodeId = node.NextNodeId
           };
       }
   }
   ```

3. **Register executor**
   ```csharp
   // Services/Workflows/WorkflowJobRunner.cs
   _executors["MyCustomNode"] = new MyCustomNodeExecutor();
   ```

4. **Add to workflow builder UI** (client app)

### Add a Pronunciation Lexicon Rule

For IVR voice normalization:

```sql
-- scripts/AddPronunciationLexicon.sql
INSERT INTO PronunciationLexicons (SiteId, Original, Replacement, IsActive)
VALUES (1, 'M8TRIX', 'Matrix', 1);
```

Or via API:
```bash
POST /api/pronunciationlexicons
{
  "siteId": 1,
  "original": "M8TRIX",
  "replacement": "Matrix",
  "isActive": true
}
```

### Configure ElevenLabs Voice

**Via API:**
```bash
POST /api/ivrvoiceconfigurations
{
  "siteId": 1,
  "provider": "ElevenLabs",
  "voiceId": "21m00Tcm4TlvDq8ikWAM",
  "model": "eleven_turbo_v2_5",
  "speed": 1.0,
  "stability": 1.0,
  "similarity": 1.0,
  "useConversationalMode": true,
  "reportInputDuringAgentSpeech": true,
  "interruptionThresholdMs": 250
}
```

**Via Azure App Settings (Override):**
```
ElevenLabs__VoiceId=21m00Tcm4TlvDq8ikWAM
ElevenLabs__Speed=0.9
```

---

## Troubleshooting

### Common Issues

#### 1. SignalR Connection Fails

**Symptoms:** Client can't connect to hubs, console errors about SignalR

**Solution:**
- Check CORS configuration in [Startup.cs](server/Velaro.Messaging/Startup.cs)
- Verify SignalR connection string (Azure SignalR or local)
- Check firewall/proxy settings
- Ensure `@microsoft/signalr` version matches server

**Debug:**
```typescript
// Enable SignalR logging
connection.configureLogging(signalR.LogLevel.Debug);
```

#### 2. Entity Framework "Collection was modified" Error

**Symptoms:** `InvalidOperationException: Collection was modified; enumeration operation may not execute`

**Solution:**
- Don't modify collections during enumeration
- Use `.ToList()` before iterating if modifications needed

```csharp
// BAD
foreach (var item in conversation.Messages)
{
    conversation.Messages.Remove(item); // Error!
}

// GOOD
foreach (var item in conversation.Messages.ToList())
{
    conversation.Messages.Remove(item); // OK
}
```

#### 3. IVR "System Error" Message

**Symptoms:** IVR always says "I'm experiencing a system error"

**Root Cause:** Usually missing `.Include()` in conversation query

**Solution:**
```csharp
// Check RelayWebSocketMiddleware or TwilioIvrService
var conversation = await context.Conversations
    .Include(c => c.Contact)
    .Include(c => c.WorkflowJob)          // ← Don't forget this!
        .ThenInclude(wj => wj.Workflow)
    .FirstOrDefaultAsync(c => c.Id == conversationId);
```

#### 4. Translation Not Working

**Symptoms:** Messages not being translated

**Checklist:**
- Google Translation API key configured?
- Language detection enabled?
- Check `MessageTranslation` records created
- Verify agent and customer have different language preferences

#### 5. WebSocket Connection Closed Immediately

**Symptoms:** IVR WebSocket connects then disconnects

**Debug Steps:**
1. Check Twilio signature validation
2. Verify conversation exists and is active
3. Check ElevenLabs API key and voice configuration
4. Enable WebSocket logging:
   ```csharp
   _logger.LogInformation("WebSocket state: {0}", webSocket.State);
   ```

#### 6. Hangfire Jobs Not Running

**Symptoms:** Background jobs not executing

**Solution:**
- Check Hangfire dashboard: `/hangfire`
- Verify Redis connection
- Check `AppSettings.HangfireEnabled = true`
- Ensure Hangfire server is started in [Startup.cs](server/Velaro.Messaging/Startup.cs):
  ```csharp
  app.UseHangfireServer();
  ```

#### 7. Redis Connection Timeout

**Symptoms:** `StackExchange.Redis.RedisConnectionException: Timeout`

**Solution:**
- Verify Redis is running: `redis-cli ping` → should return `PONG`
- Check connection string in appsettings.json
- Increase timeout if needed:
  ```json
  "Redis": {
    "ConnectionString": "localhost:6379,connectTimeout=5000,syncTimeout=5000"
  }
  ```

---

## Deployment

### Azure Deployment

**Resources Required:**
- **App Service Plan** (P1V2 or higher)
- **SQL Database** (S2 or higher)
- **Azure SignalR Service** (Standard tier)
- **Azure Redis Cache** (C1 or higher)
- **Azure Blob Storage** (for attachments)
- **Application Insights** (for monitoring)

**Deployment Steps:**

1. **Build projects**
   ```bash
   # Backend
   cd server/Velaro.Messaging
   dotnet publish -c Release -o ./publish

   # Client
   cd ../../client
   npm run build

   # Messenger
   cd ../messenger
   npm run build
   ```

2. **Configure App Settings in Azure**
   ```
   ConnectionStrings__MessagingContext=<sql-connection>
   Redis__ConnectionString=<redis-connection>
   AzureSignalR__ConnectionString=<signalr-connection>
   AzureStorage__ConnectionString=<storage-connection>
   JWT__Secret=<jwt-secret>
   OpenAI__ApiKey=<openai-key>
   ElevenLabs__ApiKey=<elevenlabs-key>
   ```

3. **Deploy to App Service**
   ```bash
   # Using Azure CLI
   az webapp deployment source config-zip \
     --resource-group velaro-messaging \
     --name velaro-messaging-api \
     --src ./publish.zip
   ```

4. **Run migrations**
   ```bash
   # Via Kudu console or deployment script
   cd site/wwwroot
   dotnet ef database update --context MessagingContext
   ```

5. **Configure custom domains and SSL**

6. **Set up Application Insights**

### Docker Deployment

**Dockerfile (Backend):**
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["Velaro.Messaging/Velaro.Messaging.csproj", "Velaro.Messaging/"]
RUN dotnet restore "Velaro.Messaging/Velaro.Messaging.csproj"
COPY . .
WORKDIR "/src/Velaro.Messaging"
RUN dotnet build "Velaro.Messaging.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Velaro.Messaging.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Velaro.Messaging.dll"]
```

**docker-compose.yml:**
```yaml
version: '3.8'
services:
  api:
    build:
      context: ./server
      dockerfile: Dockerfile
    ports:
      - "5001:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__MessagingContext=${SQL_CONNECTION}
      - Redis__ConnectionString=redis:6379
    depends_on:
      - redis

  redis:
    image: redis:latest
    ports:
      - "6379:6379"

  client:
    build:
      context: ./client
      dockerfile: Dockerfile
    ports:
      - "9001:80"

  messenger:
    build:
      context: ./messenger
      dockerfile: Dockerfile
    ports:
      - "9002:80"
```

---

## Additional Resources

### Documentation

- **Architecture Docs:** [docs/architecture/](docs/architecture/)
- **IVR Documentation:** [docs/ivr/](docs/ivr/)
- **API Reference:** [docs/api/](docs/api/)
- **Translation System:** [docs/translation/](docs/translation/)

### External Resources

- **.NET Documentation:** https://docs.microsoft.com/dotnet/
- **Entity Framework Core:** https://docs.microsoft.com/ef/core/
- **SignalR:** https://docs.microsoft.com/aspnet/core/signalr/
- **Twilio Docs:** https://www.twilio.com/docs
- **ElevenLabs API:** https://elevenlabs.io/docs
- **React Documentation:** https://react.dev/

### Team Contacts

- **Architecture Questions:** [Team Lead]
- **IVR/Voice Issues:** [Voice Team]
- **Frontend Questions:** [Frontend Team]
- **DevOps/Deployment:** [DevOps Team]

---

## Conclusion

Welcome to the Velaro Messaging team! This guide should give you a solid foundation for understanding and contributing to the codebase. As you work with the system:

- **Always trace code paths before guessing** (see [Debugging Guidelines](#debugging-guidelines))
- **Read existing code** to understand patterns
- **Ask questions** when unclear
- **Document your changes** in commit messages and PR descriptions
- **Write tests** for new features
- **Follow coding standards** and existing patterns

Happy coding!

---

*Last updated: 2026-01-31*
*Document version: 1.0*