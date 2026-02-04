# Translation Inbox & Chat Implementation Plan

## Overview
This document outlines the implementation plan for enhancing the translation features in the inbox and customer chat.

## Requirements Summary

### 1. Inbox Message List (ConversationItem)
- **Show language indicator** only when customer's language differs from agent's
- **Display format**:
  ```
  [Message preview in customer language]
  (Spanish) [Translated message preview in agent's language]
  ```
- Example:
  ```
  Hola, tengo un problema con...
  (Spanish) Hello, I have a problem with...
  ```

### 2. Conversation Header - Translate Button
- **Position**: Between "Mark as resolved" and "Reassign Chat" buttons
- **Three modes**:
  1. **Off**: No translation
  2. **Auto-translate**: Show only translated messages
  3. **Original + Translation**: Show original on top, translation below in each message bubble
- **Button behavior**: Click to open dropdown menu with 3 options
- **Visual indicator**: Button shows current mode

### 3. Remove Language Dropdown from MessageForm
- Remove the existing language selector dropdown
- Translation is now controlled by the header button only

### 4. Browser Language Detection
- **Agent (Inbox)**: Already implemented via i18next in DisplayLanguageProvider
- **Customer (Chat)**: Need to add i18next integration

### 5. Customer Message Language Detection
- **Strategy**: Browser first, then message detection
- **Flow**:
  1. Initially use browser-detected language
  2. After customer sends 1-2 messages, detect language from message content
  3. If detected language differs from browser language, switch to detected language
  4. Only translate if customer's language ≠ agent's language

### 6. Customer Chat Display
- **For translated messages**: Show ONLY the translated text (hide original)
- **For non-translated**: Show original text

## Implementation Files & Changes

### Phase 1: Context & State Management ✅
**Status**: COMPLETED
- [x] Created `TranslateModeContext.ts`
- [x] Created `useTranslateMode.ts` hook
- [x] Updated `DisplayLanguageProvider.tsx` to include TranslateMode

### Phase 2: Conversation Header UI
**Files to modify**:
1. `client/src/pages/Conversations/ConversationHeader.tsx`
   - Add translate button between resolve and reassign
   - Add dropdown menu with 3 options
   - Connect to TranslateMode context

**New components to create**:
2. `client/src/components/TranslateMenu.tsx`
   - Dropdown menu component with 3 options
   - Visual indicators for each mode
   - Click outside to close behavior

### Phase 3: Message Display Logic
**Files to modify**:
1. `client/src/hooks/useMessages.ts`
   - Update to respect `translateMode` setting
   - For "off": Don't translate
   - For "auto": Translate and show only translated text
   - For "original-translation": Fetch both original and translation

2. `client/src/pages/Conversations/MessageList.tsx` (or similar)
   - Update message rendering to show:
     - Off mode: Original only
     - Auto mode: Translated only
     - Original+Translation mode: Stack vertically (original on top)

### Phase 4: Inbox Message Preview
**Files to modify**:
1. `client/src/pages/Conversations/ConversationItem.tsx`
   - Add language detection for last message
   - Show language indicator badge (e.g., "(Spanish)") when language ≠ agent's
   - Show translated preview below original preview
   - Fetch translation on-demand or cache from server

**Backend API needed**:
2. `server/Velaro.Messaging/Controllers/ConversationsController.cs`
   - Add endpoint: `GET /Conversations/{id}/LastMessage/Translate?targetLanguage={lang}`
   - Returns translated last message text

### Phase 5: Remove Language Dropdown
**Files to modify**:
1. `client/src/pages/Conversations/MessageForm.tsx`
   - Remove `LanguageSelector` component (lines 237, 417-553)
   - Remove language-related state and handlers
   - Keep translation functionality controlled by header button

### Phase 6: Language Detection API
**Backend files to create/modify**:
1. `server/Velaro.Messaging/Services/ILanguageDetectionService.cs`
   - Interface for language detection
   - Method: `DetectLanguage(string text) : string`

2. `server/Velaro.Messaging/Services/GoogleLanguageDetectionService.cs`
   - Implementation using Google Cloud Translation API
   - Detect language from text content

3. `server/Velaro.Messaging/Controllers/MessagesController.cs`
   - Add endpoint: `POST /Messages/DetectLanguage`
   - Body: `{ "text": "message text" }`
   - Returns: `{ "language": "es", "confidence": 0.95 }`

### Phase 7: Customer Chat Integration
**Files to modify**:
1. `messenger/chat.html`
   - Add i18next script imports
   - Initialize i18next with language detector

2. `messenger/src/Messenger.tsx`
   - Create DisplayLanguageProvider for customer chat
   - Wrap chat UI with provider

3. `messenger/src/hooks/useMessages.ts` (customer chat version)
   - Add language detection logic
   - After 1-2 messages, call `/Messages/DetectLanguage`
   - Update display language if different from browser

4. `messenger/src/components/MessageBubble.tsx` (or similar)
   - Show only translated text when translation is available
   - Hide original text for customers

### Phase 8: Message Language Storage
**Backend database changes**:
1. Add `Language` column to `Messages` table
   - Store detected/known language code
   - Nullable string field

2. Update `MessageViewModel.cs`
   - Add `Language` property
   - Return language code in API responses

## API Endpoints Summary

### New Endpoints Needed:
1. `POST /Messages/DetectLanguage`
   - Input: `{ "text": "message content" }`
   - Output: `{ "language": "es", "confidence": 0.95 }`

2. `GET /Conversations/{id}/LastMessage/Translate?targetLanguage={lang}`
   - Output: `{ "id": 123, "text": "translated text", "originalText": "original text", "language": "es" }`

### Existing Endpoints to Enhance:
3. `GET /Conversations/{id}/Messages?language={lang}`
   - Add `translateMode` query parameter
   - Values: "off" | "auto" | "original-translation"
   - Behavior:
     - off: Return original messages only
     - auto: Return translated text only
     - original-translation: Return both original and translated text

## UI/UX Flow

### Agent Inbox Flow:
1. Agent opens inbox
2. Browser language detected → agent's language = "en"
3. Inbox shows conversations
4. For messages in different languages:
   ```
   Hola, necesito ayuda
   (Spanish) Hello, I need help
   ```

### Agent Conversation View Flow:
1. Agent clicks on conversation
2. Translate button shows current mode (default: "Off")
3. Agent clicks translate button → dropdown appears
4. Agent selects "Auto-translate"
5. All customer messages translate to English
6. Agent types response in English
7. Customer receives response (optionally translated to their language)

### Customer Chat Flow:
1. Customer opens chat widget
2. Browser language detected → customer's language = "es" (Spanish)
3. Customer types in Spanish
4. System detects language after 1-2 messages → confirms "es"
5. Agent sees messages in English (if auto-translate is on)
6. Agent responds in English
7. Customer sees agent's response translated to Spanish

## Testing Checklist

### Unit Tests:
- [ ] TranslateModeContext provides correct values
- [ ] useTranslateMode hook returns expected functions
- [ ] Language detection service correctly identifies languages
- [ ] Translation service handles all modes correctly

### Integration Tests:
- [ ] Translate button toggles between 3 modes
- [ ] Messages display correctly in each mode
- [ ] Inbox preview shows language indicators
- [ ] Browser language detection works
- [ ] Message-based language detection works

### E2E Tests:
- [ ] Full conversation flow with translation
- [ ] Language switching mid-conversation
- [ ] Multiple customers with different languages
- [ ] Agent switches between conversations with different languages

## Migration & Deployment

### Database Migration:
```sql
ALTER TABLE Messages
ADD COLUMN Language VARCHAR(10) NULL;

CREATE INDEX IX_Messages_Language ON Messages(Language);
```

### Feature Flag:
- Reuse existing `ChatTranslationsEnabled` profile setting
- No new feature flags needed

### Rollout Strategy:
1. Deploy backend API changes first
2. Deploy frontend changes second
3. Run database migration during deployment window
4. Monitor translation API usage and costs
5. Gradually enable for teams (if using feature flags)

## Performance Considerations

### Caching:
- Cache translated inbox previews (Redis or memory cache)
- TTL: 5 minutes
- Cache key: `inbox:translation:{conversationId}:{language}`

### API Rate Limiting:
- Limit language detection API calls to 1 per conversation per minute
- Cache detection results
- Use confidence threshold to avoid unnecessary re-detection

### Lazy Loading:
- Load translations on-demand for inbox previews
- Don't translate all inbox items upfront
- Translate visible items first

## Open Questions

1. **Should we store translations in the database?**
   - Pros: Faster retrieval, reduced API costs
   - Cons: Storage overhead, potential staleness
   - **Recommendation**: Yes, store translations with TTL/version

2. **Should agent responses be auto-translated to customer language?**
   - Current scope: No
   - Future enhancement: Yes, add this feature

3. **What happens if Google Translate API fails?**
   - Fallback: Show original message
   - Log error for monitoring
   - Show error indicator to agent

4. **Should we show confidence score for detected languages?**
   - Not in initial release
   - Add to conversation details panel in future

## Next Steps

1. ✅ Complete Phase 1 (Context & State - DONE)
2. ⏳ Implement Phase 2 (Conversation Header UI - IN PROGRESS)
3. Implement remaining phases sequentially
4. Add unit tests for each component
5. Integration testing
6. User acceptance testing
7. Production deployment

---

**Document Version**: 1.0
**Last Updated**: 2026-01-06
**Author**: Claude Sonnet 4.5
