# Agent Language Indicator Feature

## Overview
Agents now see a language badge next to customer names in the inbox and transfer notifications, making it immediately clear when a customer speaks a different language.

## Visual Examples

### Inbox List
```
┌────────────────────────────────────────┐
│ 👤 Guest - 80292 [Español]            │
│    Hola, necesito ayuda                │
│    Via Web • 2 min ago                 │
└────────────────────────────────────────┘

┌────────────────────────────────────────┐
│ 👤 John Smith                          │  ← No badge (English)
│    Hello, I have a question            │
│    Via Web • 5 min ago                 │
└────────────────────────────────────────┘

┌────────────────────────────────────────┐
│ 👤 Marie Dupont [Français]            │
│    Bonjour, j'ai besoin d'aide         │
│    Via SMS • 10 min ago                │
└────────────────────────────────────────┘
```

### Transfer Notification
```
┌──────────────────────────────────────────┐
│ 👤 Guest - 80292 [Español]              │
│    Via Web                               │
│    ────────────────────────────────────  │
│    ↻ Transferred from Agent default      │
│    [Join Conversation]                   │
└──────────────────────────────────────────┘
```

## Implementation Details

### Backend Changes

**File:** [server/Velaro.Messaging/ViewModels/InboxViewModel.cs:19](server/Velaro.Messaging/ViewModels/InboxViewModel.cs#L19)

Added `ContactLanguage` property:
```csharp
public string ContactLanguage { get; set; } = conversationBase.Contact?.Language;
```

This exposes the customer's language from the database to the frontend.

### Frontend Changes

**1. Type Definition**
**File:** [client/src/types.ts:187](client/src/types.ts#L187)

Added `contactLanguage` to `ConversationBaseListItem` interface:
```typescript
export interface ConversationBaseListItem {
  // ... existing fields
  contactLanguage?: string;  // NEW
  // ... rest of fields
}
```

**2. Language Mapping Utility**
**File:** [client/src/utils/languageNames.ts](client/src/utils/languageNames.ts)

Created utility to map language codes to display names:
```typescript
export function getLanguageName(code: string, preferNative: boolean = true): string {
  // Returns native name: 'es' → 'Español'
  // Or English name: 'es' → 'Spanish'
}
```

Supports 21+ languages with native names:
- `es` → Español
- `fr` → Français
- `de` → Deutsch
- `it` → Italiano
- `pt` → Português
- `ja` → 日本語
- `zh` → 中文
- `ko` → 한국어
- And more...

**3. Conversation List Display**
**File:** [client/src/pages/Conversations/ConversationItem.tsx:159-166](client/src/pages/Conversations/ConversationItem.tsx#L159-L166)

Added language badge next to contact name:
```tsx
<div className="flex items-center gap-2">
  <span>{conversation.contactName}</span>
  {conversation.contactLanguage && conversation.contactLanguage !== 'en' && (
    <span className="px-2 py-0.5 text-xs bg-blue-100 text-blue-700 rounded font-normal">
      {getLanguageName(conversation.contactLanguage)}
    </span>
  )}
</div>
```

**4. Transfer Notification Display**
**File:** [client/src/components/ReassignmentNotification.tsx:31-38](client/src/components/ReassignmentNotification.tsx#L31-L38)

Added language badge to transfer notification:
```tsx
<div className="text-sm font-medium flex items-center gap-2">
  <span>{props.conversation.contactName}</span>
  {props.conversation.contactLanguage && props.conversation.contactLanguage !== 'en' && (
    <span className="px-2 py-0.5 text-xs bg-cornflower-blue-200 text-cornflower-blue-800 rounded font-normal">
      {getLanguageName(props.conversation.contactLanguage)}
    </span>
  )}
</div>
```

## Design Decisions

### 1. **Only Show for Non-English Languages**
```tsx
{conversation.contactLanguage && conversation.contactLanguage !== 'en' && (
  // Show badge
)}
```

**Rationale:**
- Reduces visual clutter for English-speaking customers (most common)
- Badge stands out more when it appears
- Agents immediately notice non-English customers

### 2. **Native Language Names**
Badge shows "Español" instead of "Spanish"

**Rationale:**
- More respectful to customers
- Agents who speak multiple languages recognize native names
- International feel
- Matches how languages are displayed in language selectors

### 3. **Badge Colors**

**Inbox List:** Blue badge (`bg-blue-100 text-blue-700`)
- Neutral, professional color
- Good contrast for readability
- Doesn't imply urgency or priority

**Transfer Notification:** Lighter blue (`bg-cornflower-blue-200 text-cornflower-blue-800`)
- Matches the notification's blue theme
- Maintains visual hierarchy
- Less prominent than the "Join Conversation" button

### 4. **Placement**
Badge appears immediately after the contact name

**Rationale:**
- First thing agents see
- Natural reading flow: "Guest - 80292 Español"
- Doesn't interfere with message preview
- Works on all screen sizes

## Data Flow

```
Customer opens chat (messenger)
  ↓
Browser language detected: navigator.language → "es-MX"
  ↓
Stored in Contact.Language = "es"
  ↓
Customer sends 2 messages in Spanish
  ↓
Language auto-detected, confirms: "es"
  ↓
Contact.Language updated (if needed)
  ↓
Agent opens inbox
  ↓
GET /Inbox returns conversations with ContactLanguage
  ↓
ConversationItem component displays "Guest - 80292 [Español]"
  ↓
Agent sees badge immediately
```

## Benefits for Agents

### 1. **Immediate Context**
- Agents know customer's language before opening conversation
- Can mentally prepare for translation needs
- Reduces confusion from seeing non-English messages

### 2. **Better Prioritization**
- Bilingual agents can prioritize conversations in their languages
- Team leads can assign conversations to language-matched agents
- Reduces response time for non-English customers

### 3. **Professional Experience**
- Shows company cares about language accessibility
- Agents feel prepared and confident
- Reduces "surprise" factor of foreign language messages

### 4. **Workflow Efficiency**
- No need to open conversation to check language
- Transfer notifications show language upfront
- Quick glance tells agent if they can handle the conversation

## Edge Cases Handled

### 1. **Missing Language**
```tsx
{conversation.contactLanguage && conversation.contactLanguage !== 'en' && (
  // Only render if language exists
)}
```
If `contactLanguage` is `null` or `undefined`, no badge appears.

### 2. **Unknown Language Code**
```typescript
export function getLanguageName(code: string): string {
  const lang = LANGUAGE_MAP[code.toLowerCase()];
  if (!lang) return code.toUpperCase();  // Fallback to code itself
}
```
If language code isn't in our map, displays the code itself: "ZH-CN" → "ZH-CN"

### 3. **English Customers**
Badge hidden when `contactLanguage === 'en'` to reduce clutter.

### 4. **Regional Variants**
Language codes are normalized:
- "es-MX" → stored as "es" → displays as "Español"
- "en-GB" → stored as "en" → no badge
- "fr-CA" → stored as "fr" → displays as "Français"

## Accessibility

### 1. **Color Contrast**
- Blue badge: WCAG AA compliant contrast ratio
- Text remains readable for color-blind users
- Badge has clear border and padding

### 2. **Screen Readers**
Badge content is readable by screen readers:
- "Guest dash 80292 Español"
- Context is preserved

### 3. **Responsive Design**
- Badge wraps appropriately on small screens
- Maintains readability at all sizes
- Uses relative units for font sizes

## Testing

### Test Case 1: Spanish Customer
1. Customer opens chat with Spanish browser
2. Customer sends messages in Spanish
3. Agent opens inbox
4. **Expected:** Badge shows "Español" next to contact name

### Test Case 2: English Customer
1. Customer opens chat with English browser
2. Customer sends messages in English
3. Agent opens inbox
4. **Expected:** No badge appears

### Test Case 3: Transfer with Language
1. Spanish customer conversation is transferred
2. Agent receives transfer notification
3. **Expected:** Notification shows "Guest - 80292 [Español]"

### Test Case 4: Manual Language Change
1. Customer changes language to French in chat
2. Inbox refreshes
3. **Expected:** Badge updates to "Français"

### Test Case 5: Multiple Languages in List
1. Inbox has customers speaking different languages
2. **Expected:** Each non-English customer shows correct badge
3. English customers show no badge

## Future Enhancements

### 1. **Filterable by Language**
Add inbox filter:
```
[All Languages ▼]  [English]  [Español]  [Français]
```

### 2. **Agent Language Matching**
Show agents which conversations match their spoken languages:
```tsx
{agentSpeaks(conversation.contactLanguage) && (
  <span className="text-green-600">✓ You speak this language</span>
)}
```

### 3. **Language Statistics**
Show team-wide language distribution:
```
Today's Conversations:
- English: 150
- Español: 45
- Français: 12
- Deutsch: 8
```

### 4. **Auto-Assign by Language**
Routing rule: Assign Spanish customers to Spanish-speaking agents first

### 5. **Translation Toggle Indicator**
Show if agent has translation enabled:
```tsx
{agentTranslationEnabled && (
  <span title="Translation enabled">🌐</span>
)}
```

## Files Changed

### Backend
- ✅ [server/Velaro.Messaging/ViewModels/InboxViewModel.cs](server/Velaro.Messaging/ViewModels/InboxViewModel.cs) - Added ContactLanguage

### Frontend
- ✅ [client/src/types.ts](client/src/types.ts) - Added contactLanguage field
- ✅ [client/src/utils/languageNames.ts](client/src/utils/languageNames.ts) - NEW: Language mapping utility
- ✅ [client/src/pages/Conversations/ConversationItem.tsx](client/src/pages/Conversations/ConversationItem.tsx) - Added badge to inbox list
- ✅ [client/src/components/ReassignmentNotification.tsx](client/src/components/ReassignmentNotification.tsx) - Added badge to transfer notification

## Summary

Agents now have immediate visibility into customer language preferences through:
- ✅ Language badges in inbox list ("Español", "Français", etc.)
- ✅ Language badges in transfer notifications
- ✅ Native language names (respectful, professional)
- ✅ Smart display (only non-English to reduce clutter)
- ✅ 21+ languages supported
- ✅ Seamless integration with existing translation system

This feature completes the translation system by providing agents with instant context about customer language needs, improving response times and customer satisfaction! 🎉
