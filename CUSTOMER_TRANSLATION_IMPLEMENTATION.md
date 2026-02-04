# Customer Chat Translation Implementation

## Overview
This document describes the translation feature implementation for the customer-facing chat (messenger). The implementation enables automatic language detection and real-time message translation for customers.

## Features Implemented

### 1. Browser Language Detection ✅
**Location:** [messenger/src/views/Messenger/ConversationStart/index.tsx:26](messenger/src/views/Messenger/ConversationStart/index.tsx#L26)

- Automatically detects browser language when customer opens chat
- Extracts language code (e.g., 'en-US' → 'en')
- Sends detected language to backend when creating conversation
- Stored in `Contact.Language` database field

**Code:**
```typescript
const language = navigator.language; // Line 26
// Sent to backend on line 55
```

### 2. Display Language Provider ✅
**Location:** [messenger/src/providers/DisplayLanguageProvider.tsx](messenger/src/providers/DisplayLanguageProvider.tsx)

- Manages customer's display language preference
- Supports two translation modes:
  - `off` - Show original messages (default)
  - `auto` - Show translated messages
- Persists translation mode to localStorage
- Provides React context for all components

**Usage:**
```typescript
import { useDisplayLanguage } from '@/providers/DisplayLanguageProvider';

const { displayLanguage, setDisplayLanguage, translateMode, setTranslateMode } = useDisplayLanguage();
```

### 3. Translation Service ✅
**Location:** [messenger/src/services/TranslationService.ts](messenger/src/services/TranslationService.ts)

- Client-side service for translation API calls
- Methods:
  - `detectLanguage(text)` - Detects language with confidence score
  - `updateContactLanguage(language)` - Updates contact's language preference

**Usage:**
```typescript
import { TranslationService } from '@/services/TranslationService';

const translationService = new TranslationService(api);
const { language, confidence } = await translationService.detectLanguage(text);
await translationService.updateContactLanguage(language);
```

### 4. Backend API Endpoints ✅

#### Language Detection Endpoint
**Location:** [server/Velaro.Messaging/Controllers/Messenger/MessengerConversationsController.cs:211-234](server/Velaro.Messaging/Controllers/Messenger/MessengerConversationsController.cs#L211-L234)

**Endpoint:** `POST /Messenger/Conversations/DetectLanguage`

**Request:**
```json
{
  "text": "Hola, ¿cómo estás?"
}
```

**Response:**
```json
{
  "language": "es",
  "confidence": 0.95
}
```

#### Update Contact Language Endpoint
**Location:** [server/Velaro.Messaging/Controllers/Messenger/MessengerContactController.cs:46-72](server/Velaro.Messaging/Controllers/Messenger/MessengerContactController.cs#L46-L72)

**Endpoint:** `POST /Messenger/Contact/Language`

**Request:**
```json
{
  "language": "es"
}
```

#### Get Translated Messages Endpoint (Already Existed)
**Location:** [server/Velaro.Messaging/Controllers/Messenger/MessengerConversationsController.cs:149-173](server/Velaro.Messaging/Controllers/Messenger/MessengerConversationsController.cs#L149-L173)

**Endpoint:** `GET /Messenger/Conversations/{id}/Messages?language={lang}`

- Automatically returns translated messages if Contact.Language is set
- Uses existing GoogleTranslateService
- Caches translations in MessageTranslations table

### 5. Automatic Message-Based Language Detection ✅
**Location:** [messenger/src/providers/MessagesProvider.tsx:59-88](messenger/src/providers/MessagesProvider.tsx#L59-L88)

**How it works:**
1. Monitors incoming customer messages via SignalR
2. After customer sends 2 messages, detects language automatically
3. Only updates if confidence is >= 0.5
4. Updates Contact.Language in database
5. Automatically reloads messages with translations if translation mode is 'auto'

**Code Flow:**
```typescript
// After 2 customer messages
if (contactMessageCount >= 2) {
  const { language, confidence } = await translationService.detectLanguage(message.text);

  if (confidence >= 0.5) {
    await translationService.updateContactLanguage(language);
    setDisplayLanguage(language);

    // Reload messages with translations
    if (translateMode === 'auto') {
      // Re-fetch messages with ?language={detectedLang}
    }
  }
}
```

### 6. Translation Toggle in Header Menu ✅
**Location:** [messenger/src/components/Header.tsx:185-204](messenger/src/components/Header.tsx#L185-L204)

- Added translation toggle switch in header menu (ellipses menu)
- Toggle appears between "Popup window" and "Sounds" options
- Shows translate icon and label
- Persists state to localStorage

**UI:**
```
☰ Menu
  ├─ Send transcript
  ├─ Popup window
  ├─ 🌐 Translate [Toggle]  ← NEW
  └─ Sounds [Toggle]
```

### 7. Automatic Message Translation ✅
**Location:** [messenger/src/providers/MessagesProvider.tsx:94-115](messenger/src/providers/MessagesProvider.tsx#L94-L115)

**When messages are fetched:**
- If `translateMode === 'auto'` and `displayLanguage` is set:
  - Adds `?language={displayLanguage}` parameter to API calls
  - Backend automatically returns translated messages
  - Original text is preserved in backend for reference

**Code:**
```typescript
let url = `Messenger/Conversations/${conversationBase.id}/Messages`;
if (translateMode === 'auto' && displayLanguage) {
  url += `?language=${displayLanguage}`;
}
```

## Architecture

### Flow Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                    Customer Opens Chat                       │
└───────────────────────────┬─────────────────────────────────┘
                            │
                            ▼
              ┌─────────────────────────┐
              │  Detect Browser Language │
              │  (navigator.language)    │
              └────────────┬─────────────┘
                           │
                           ▼
              ┌─────────────────────────┐
              │ Send to Backend on      │
              │ Conversation Creation   │
              └────────────┬─────────────┘
                           │
                           ▼
              ┌─────────────────────────┐
              │ Store in Contact.Language│
              └────────────┬─────────────┘
                           │
        ┌──────────────────┴──────────────────┐
        │                                     │
        ▼                                     ▼
┌────────────────┐                   ┌────────────────┐
│ Customer sends │                   │ Agent sends    │
│ 2+ messages    │                   │ message        │
└───────┬────────┘                   └───────┬────────┘
        │                                     │
        ▼                                     │
┌────────────────┐                            │
│ Auto-detect    │                            │
│ language       │                            │
│ (confidence>0.5)│                           │
└───────┬────────┘                            │
        │                                     │
        ▼                                     │
┌────────────────┐                            │
│ Update Contact │                            │
│ Language       │                            │
└───────┬────────┘                            │
        │                                     │
        └─────────────┬───────────────────────┘
                      │
                      ▼
           ┌─────────────────────┐
           │ Translation Enabled? │
           └──────────┬───────────┘
                      │
              ┌───────┴───────┐
              │               │
          Yes │               │ No
              │               │
              ▼               ▼
    ┌─────────────────┐  ┌─────────────┐
    │ Translate via   │  │ Show        │
    │ GoogleTranslate │  │ Original    │
    │ Cache in DB     │  │ Message     │
    └────────┬────────┘  └─────────────┘
             │
             ▼
    ┌─────────────────┐
    │ Display         │
    │ Translated Msg  │
    └─────────────────┘
```

### Component Hierarchy

```
Messenger.tsx
├── DisplayLanguageProvider ← Translation state
│   ├── ContactProvider
│   └── ChatWindowProvider
│       └── MessagesProvider ← Message loading + language detection
│           └── Conversation
│               ├── Header ← Translation toggle
│               └── MessageList ← Displays translated messages
```

## Database Schema

### Contact Table
```sql
Contacts
  ├── Id (PK)
  ├── SiteId
  ├── Language (nvarchar(8), default '') ← Customer's detected language
  └── ...
```

### MessageTranslations Table
```sql
MessageTranslations
  ├── Id (PK)
  ├── SiteId
  ├── ConversationBaseId
  ├── MessageId
  ├── Language (e.g., 'es', 'fr', 'de')
  ├── Text (translated text)
  └── ...
```

## Configuration

### Backend Configuration
**Location:** `appsettings.json` or Azure App Settings

```json
{
  "GoogleTranslateApiKey": "YOUR_API_KEY_HERE"
}
```

### Supported Languages
**Location:** [server/Velaro.Messaging/Services/LanguageService.cs](server/Velaro.Messaging/Services/LanguageService.cs)

60+ languages supported including:
- English (en)
- Spanish (es)
- French (fr)
- German (de)
- Italian (it)
- Portuguese (pt)
- Japanese (ja)
- Chinese (zh)
- Korean (ko)
- Arabic (ar)
- Russian (ru)
- And 50+ more...

## User Experience

### Customer Flow

1. **Opens Chat**
   - Browser language detected automatically
   - Sent to backend, stored in Contact.Language

2. **Sends First 2 Messages**
   - Language auto-detected after 2nd message
   - If detected language differs from browser language:
     - Contact.Language updated
     - Messages automatically re-fetched with correct translations

3. **Translation Toggle**
   - Customer can manually enable/disable translation via menu
   - Setting persists across sessions (localStorage)

4. **Receives Agent Messages**
   - If translation is enabled: Shows translated version
   - If translation is disabled: Shows original message

### Agent Experience
- Agent sees customer messages in their own language (agent.Language)
- Agent types in their own language
- Customer receives translations in customer.Language
- **Note:** Agent translation features are in the client folder (separate implementation)

## Testing

### Manual Testing Steps

1. **Test Browser Language Detection**
   - Change browser language to Spanish (Settings → Languages)
   - Open chat window
   - Verify API call sends correct language code
   - Check database: `SELECT Language FROM Contacts WHERE Id = ?`

2. **Test Auto Language Detection**
   - Open chat with English browser
   - Send message: "Hola, ¿cómo estás?"
   - Send 2nd message: "Necesito ayuda"
   - Check console logs for detected language
   - Verify Contact.Language updated in database

3. **Test Translation Toggle**
   - Open chat
   - Click ellipses menu (☰) in header
   - Toggle translation switch on
   - Send/receive messages
   - Verify translations appear

4. **Test Message Translation**
   - Enable translation toggle
   - Have agent send message in English
   - Customer (with Spanish language) should see Spanish translation
   - Check network tab: `/Messages?language=es`

### API Testing

```bash
# Test language detection
curl -X POST https://your-domain.com/Messenger/Conversations/DetectLanguage \
  -H "Content-Type: application/json" \
  -d '{"text": "Bonjour, comment allez-vous?"}'

# Response: {"language": "fr", "confidence": 0.98}

# Test update contact language
curl -X POST https://your-domain.com/Messenger/Contact/Language \
  -H "Content-Type: application/json" \
  -H "Cookie: velaro-contact-id=12345; velaro-site-id=67890" \
  -d '{"language": "fr"}'

# Test get translated messages
curl https://your-domain.com/Messenger/Conversations/123/Messages?language=es \
  -H "Cookie: velaro-contact-id=12345; velaro-site-id=67890"
```

## Known Limitations

1. **Two Translation Modes Only**
   - Customer chat only has 'off' and 'auto' modes
   - No 'original-translation' mode (showing both versions)
   - Rationale: Simpler UX for customers

2. **Language Detection Delay**
   - Requires 2 customer messages before auto-detection
   - Rationale: Increases accuracy, avoids false positives

3. **Confidence Threshold**
   - Only updates language if confidence >= 0.5
   - May not detect for very short messages

4. **Browser Language Priority**
   - Initial language always comes from browser
   - May not match customer's actual language
   - Auto-detection corrects this after 2 messages

## Future Enhancements (Not Implemented)

1. **Manual Language Selector**
   - Dropdown for customer to manually select language
   - Would override auto-detection
   - Location: Could add to Header menu

2. **Language Indicator in Messages**
   - Show small badge if message language differs from customer language
   - Example: "Message in English" badge

3. **Pre-chat Survey Language Selection**
   - Add language dropdown to pre-chat survey
   - Set language before conversation starts

4. **Translation Quality Feedback**
   - Allow customer to report poor translations
   - Thumbs up/down on translated messages

## Troubleshooting

### Translation Not Working

**Issue:** Messages not translating
- **Check 1:** Is translation toggle enabled? (Header menu → Translate)
- **Check 2:** Is Contact.Language set? Query database
- **Check 3:** Is GoogleTranslateApiKey configured? Check app settings
- **Check 4:** Check console for API errors
- **Check 5:** Verify network request includes `?language=` parameter

### Language Not Detected

**Issue:** Auto-detection not updating language
- **Check 1:** Has customer sent 2+ messages?
- **Check 2:** Check console logs for detection API call
- **Check 3:** Verify confidence score >= 0.5
- **Check 4:** Check message has sufficient text (>5 characters recommended)

### Wrong Language Detected

**Issue:** Detected wrong language
- **Check 1:** Check confidence score in logs
- **Check 2:** Customer can manually toggle translation off
- **Check 3:** Future: Add manual language selector

## File Reference

### Frontend (Messenger)
- [messenger/src/providers/DisplayLanguageProvider.tsx](messenger/src/providers/DisplayLanguageProvider.tsx) - Translation state management
- [messenger/src/services/TranslationService.ts](messenger/src/services/TranslationService.ts) - API service
- [messenger/src/providers/MessagesProvider.tsx](messenger/src/providers/MessagesProvider.tsx) - Message loading + auto-detection
- [messenger/src/components/Header.tsx](messenger/src/components/Header.tsx) - Translation toggle UI
- [messenger/src/icons/IconTranslate.tsx](messenger/src/icons/IconTranslate.tsx) - Translation icon
- [messenger/src/Messenger.tsx](messenger/src/Messenger.tsx) - Provider hierarchy

### Backend (Server)
- [server/Velaro.Messaging/Controllers/Messenger/MessengerConversationsController.cs](server/Velaro.Messaging/Controllers/Messenger/MessengerConversationsController.cs) - Detect language, get messages
- [server/Velaro.Messaging/Controllers/Messenger/MessengerContactController.cs](server/Velaro.Messaging/Controllers/Messenger/MessengerContactController.cs) - Update contact language
- [server/Velaro.Messaging/Services/GoogleTranslateService.cs](server/Velaro.Messaging/Services/GoogleTranslateService.cs) - Translation service
- [server/Velaro.Messaging/Services/MessageService.cs](server/Velaro.Messaging/Services/MessageService.cs) - Message translation logic
- [server/Velaro.Messaging/Services/LanguageService.cs](server/Velaro.Messaging/Services/LanguageService.cs) - Language validation

## Summary

The customer chat translation feature is **fully implemented** and provides:
- ✅ Automatic browser language detection
- ✅ Message-based language detection (after 2 messages)
- ✅ Translation toggle in header menu
- ✅ Real-time message translation via Google Translate
- ✅ Translation caching to reduce API costs
- ✅ Backend API endpoints for language detection and updates

The implementation reuses the existing Google Translate infrastructure from the agent chat while providing a simpler, customer-focused UX.
