# Claude Code Guidelines for Velaro Messaging

## CRITICAL: Debugging Best Practices

### ALWAYS TRACE THE ACTUAL CODE PATH FIRST

When debugging "random errors" or any bug:

1. **DO NOT GUESS** based on user descriptions
2. **DO NOT** suggest possible causes without reading the code
3. **TRACE THE FULL CODE PATH** from entry point to error:
   - Read the controller/entry point
   - Follow each method call
   - Check database queries for missing `.Include()` statements
   - Verify all required relationships are loaded

### The Boo-Boo (Learn From This Mistake)

On December 2025, Claude made a mistake debugging Twilio IVR errors:

- User reported "random system errors" in IVR
- Claude **guessed** it was channel switching, race conditions, etc.
- Claude added multiple fixes for **symptoms** instead of finding root cause
- **HOURS LATER** Claude finally read the actual code and found:

```csharp
// THE BUG - Missing Include() for WorkflowJob
var conversation = await context.Conversations
    .Include(c => c.Contact)  // Only Contact loaded!
    // MISSING: .Include(c => c.WorkflowJob)
    .FirstOrDefaultAsync(...);

// conversation.WorkflowJob was ALWAYS null
// Every input fell through to error handler
```

**If Claude had traced the code path FIRST, this would have been found in 5 minutes, not hours.**

### Checklist Before Suggesting Fixes:

- [ ] Did I read the actual code that's failing?
- [ ] Did I trace the full execution path?
- [ ] Did I check Entity Framework queries for missing `.Include()`?
- [ ] Am I fixing the ROOT CAUSE or just symptoms?

## Project-Specific Notes

### ElevenLabs Configuration

Settings can be overridden in Azure App Settings using double underscore:
- `ElevenLabs__VoiceId` - Voice ID (default: Rachel `21m00Tcm4TlvDq8ikWAM`)
- `ElevenLabs__Model` - Model (default: `eleven_turbo_v2_5`)
- `ElevenLabs__Speed` - Speed (default: `1.0`)
- `ElevenLabs__Stability` - Stability (default: `1.0`)
- `ElevenLabs__Similarity` - Similarity (default: `1.0`)

### IVR/Twilio Voice Flow

1. Twilio calls `/twilio/webhook/voice/start`
2. Controller creates conversation with WorkflowJob
3. Returns TwiML with ConversationRelay pointing to WebSocket
4. WebSocket at `/ws/elevenlabs/{conversationId}` handles speech/DTMF
5. **IMPORTANT**: WebSocket handlers MUST `.Include(WorkflowJob)` when loading conversation

## Commit Messages & File Content Guidelines

### Q&A Research vs. Committed Files

When asked questions like "what did this developer work on" or "how is this configured":
- **Answer in conversation** - provide full analysis, context, developer patterns, strategic thinking
- **DO NOT include in commit messages or files** - keep those focused on the code change itself

**Commit messages should contain:**
- ✓ What changed and why (technical rationale)
- ✓ Strategic architectural decisions
- ✓ Facts about the problem being solved
- ✗ Developer names or analysis
- ✗ Private discourse or opinions
- ✗ Customer-specific information

**Conversation research is for understanding:**
- Team activity patterns
- Who worked on what
- Configuration analysis
- Strategic decision context

**This research stays in the conversation and never goes into the codebase.**
