-- ============================================================================
-- IVR Voice Configuration Settings Management Script
-- ============================================================================
-- This script helps you view and update IVR voice configuration settings
-- to troubleshoot interruption issues and optimize speech detection.
--
-- Usage:
--   1. Run the SELECT queries to view current settings
--   2. Uncomment and customize the UPDATE statements as needed
--   3. Always test changes on a single configuration before applying broadly
-- ============================================================================

-- ============================================================================
-- STEP 1: View Current Configuration Settings
-- ============================================================================

-- View all IVR integrations and their voice configurations
SELECT
    ti.Id AS IntegrationId,
    ti.PhoneNumber,
    ti.IsIvr,
    ti.IVRVoiceConfigurationId,
    ivc.Name AS ConfigName,
    ivc.InterruptSensitivity,
    ivc.Interruptible,
    ivc.ReportInputDuringAgentSpeech,
    ivc.DtmfDetection,
    ivc.SpeechTimeout,
    ivc.SilenceDuration,
    ivc.MaxSpeechTime,
    ivc.EndOfSpeechTimeout,
    ivc.TranscriptionProvider,
    ivc.SpeechModel,
    ivc.VocabularyHints
FROM TwilioIntegrations ti
LEFT JOIN IVRVoiceConfiguration ivc ON ti.IVRVoiceConfigurationId = ivc.Id
WHERE ti.IsIvr = 1
ORDER BY ti.PhoneNumber;

-- View detailed voice configuration only
SELECT
    Id,
    Name,
    -- ElevenLabs TTS Settings
    VoiceId,
    Model,
    Speed,
    Stability,
    Similarity,
    -- Interruption Settings
    InterruptSensitivity,        -- "low", "medium", "high" (default: "low")
    Interruptible,                -- "false", "true", "speech" (default: "false")
    ReportInputDuringAgentSpeech, -- true/false (default: false) - NOTE: Was hardcoded to false (now fixed)
    DtmfDetection,                -- true/false (default: true)
    -- Speech Detection Settings
    SpeechTimeout,                -- seconds (default: 5, recommended: 15 for slow speakers)
    SilenceDuration,              -- milliseconds (default: 1000, recommended: 2000)
    MaxSpeechTime,                -- seconds (default: 60, recommended: 180)
    EndOfSpeechTimeout,           -- seconds (default: 1.5, recommended: 3.5)
    -- Transcription Settings
    TranscriptionProvider,        -- "Deepgram" (default)
    TranscriptionLanguage,        -- "en-US" (default)
    SpeechModel,                  -- "nova-3-general" (default), "nova-2-general" (less aggressive)
    VocabularyHints               -- Comma-separated custom vocabulary
FROM IVRVoiceConfiguration
ORDER BY Name;

-- ============================================================================
-- STEP 2: Recommended Settings for Interruption Issues
-- ============================================================================

/*
   COMMON INTERRUPTION PROBLEMS AND FIXES:

   Problem: Users feel interrupted while speaking
   Fix: Increase EndOfSpeechTimeout, SilenceDuration, and SpeechTimeout

   Problem: System responds to background noise
   Fix: Keep InterruptSensitivity = "low", set Interruptible = "false"

   Problem: System picks up "uh", "um", etc. as commands
   Fix: Already filtered in code - no config change needed

   Problem: User can't interrupt long AI messages
   Fix: Set Interruptible = "speech" (allows interruption during bot speech)
        Note: This may introduce new issues if not carefully tuned

   Problem: Deepgram too sensitive
   Fix: Switch SpeechModel from "nova-3-general" to "nova-2-general"
        Or increase confidence threshold in code (currently 0.5)
*/

-- ============================================================================
-- STEP 3: UPDATE Statements (UNCOMMENT AND CUSTOMIZE AS NEEDED)
-- ============================================================================

-- Example: Update settings for a specific configuration by ID
-- Replace @ConfigId with the actual IVRVoiceConfiguration.Id value

/*
DECLARE @ConfigId INT = 1; -- CHANGE THIS TO YOUR CONFIG ID

UPDATE IVRVoiceConfiguration
SET
    -- Interruption Control (prevent false interruptions)
    InterruptSensitivity = 'low',                -- "low" prevents accidental interruptions
    Interruptible = 'false',                     -- "false" disables user interruptions during bot speech
    ReportInputDuringAgentSpeech = 0,            -- false (0) = don't report user input while bot is speaking
    DtmfDetection = 1,                           -- true (1) = enable keypad input

    -- Speech Detection (increase for slow speakers / reduce false positives)
    SpeechTimeout = 15,                          -- Wait 15s before assuming no speech (up from default 5s)
    SilenceDuration = 2500,                      -- Require 2500ms silence to end speech (up from 1000ms)
    MaxSpeechTime = 180,                         -- Allow up to 180s of continuous speech (up from 60s)
    EndOfSpeechTimeout = 4.0,                    -- Wait 4s after speech ends before processing (up from 1.5s)

    -- Transcription Model (consider switching to less aggressive model)
    SpeechModel = 'nova-3-general'               -- OR 'nova-2-general' for less aggressive detection

WHERE Id = @ConfigId;

SELECT 'Updated configuration ID: ' + CAST(@ConfigId AS VARCHAR(10)) AS Result;
*/

-- ============================================================================
-- STEP 4: Create a New Voice Configuration (Template)
-- ============================================================================

/*
-- Conservative settings optimized for slow speakers and reducing interruptions
INSERT INTO IVRVoiceConfiguration (
    Name,
    VoiceId,
    Model,
    Speed,
    Stability,
    Similarity,
    InterruptSensitivity,
    Interruptible,
    ReportInputDuringAgentSpeech,
    DtmfDetection,
    SpeechTimeout,
    SilenceDuration,
    MaxSpeechTime,
    EndOfSpeechTimeout,
    TranscriptionProvider,
    TranscriptionLanguage,
    SpeechModel,
    VocabularyHints
)
VALUES (
    'Conservative - Slow Speaker Friendly',  -- Name
    '21m00Tcm4TlvDq8ikWAM',                  -- VoiceId (Rachel)
    'eleven_turbo_v2_5',                     -- Model
    1.0,                                     -- Speed
    1.0,                                     -- Stability
    1.0,                                     -- Similarity
    'low',                                   -- InterruptSensitivity - prevents false interruptions
    'false',                                 -- Interruptible - user cannot interrupt bot
    0,                                       -- ReportInputDuringAgentSpeech - false
    1,                                       -- DtmfDetection - true
    15,                                      -- SpeechTimeout - 15 seconds
    2500,                                    -- SilenceDuration - 2500ms
    180,                                     -- MaxSpeechTime - 180 seconds
    4.0,                                     -- EndOfSpeechTimeout - 4 seconds
    'Deepgram',                              -- TranscriptionProvider
    'en-US',                                 -- TranscriptionLanguage
    'nova-2-general',                        -- SpeechModel - less aggressive than nova-3
    'matrix, velaro, API, webhook'           -- VocabularyHints
);

-- Get the new config ID
SELECT SCOPE_IDENTITY() AS NewConfigId;

-- Assign to a specific integration (optional)
-- UPDATE TwilioIntegrations SET IVRVoiceConfigurationId = SCOPE_IDENTITY() WHERE Id = <IntegrationId>;
*/

-- ============================================================================
-- STEP 5: Quick Fixes for Common Issues
-- ============================================================================

-- Quick Fix: Disable interruptions completely for all IVR configs
/*
UPDATE IVRVoiceConfiguration
SET
    InterruptSensitivity = 'low',
    Interruptible = 'false',
    ReportInputDuringAgentSpeech = 0
WHERE Id IN (
    SELECT DISTINCT IVRVoiceConfigurationId
    FROM TwilioIntegrations
    WHERE IsIvr = 1 AND IVRVoiceConfigurationId IS NOT NULL
);
*/

-- Quick Fix: Increase speech detection timeouts for all IVR configs (slow speaker friendly)
/*
UPDATE IVRVoiceConfiguration
SET
    SpeechTimeout = 15,
    SilenceDuration = 2500,
    MaxSpeechTime = 180,
    EndOfSpeechTimeout = 4.0
WHERE Id IN (
    SELECT DISTINCT IVRVoiceConfigurationId
    FROM TwilioIntegrations
    WHERE IsIvr = 1 AND IVRVoiceConfigurationId IS NOT NULL
);
*/

-- Quick Fix: Switch to less aggressive Deepgram model
/*
UPDATE IVRVoiceConfiguration
SET SpeechModel = 'nova-2-general'
WHERE Id IN (
    SELECT DISTINCT IVRVoiceConfigurationId
    FROM TwilioIntegrations
    WHERE IsIvr = 1 AND IVRVoiceConfigurationId IS NOT NULL
)
AND SpeechModel = 'nova-3-general';
*/

-- ============================================================================
-- STEP 6: Verify Changes
-- ============================================================================

-- After making updates, verify the changes took effect
/*
SELECT
    ti.PhoneNumber,
    ivc.Name,
    ivc.InterruptSensitivity,
    ivc.Interruptible,
    ivc.ReportInputDuringAgentSpeech,
    ivc.SpeechTimeout,
    ivc.SilenceDuration,
    ivc.EndOfSpeechTimeout,
    ivc.SpeechModel
FROM TwilioIntegrations ti
INNER JOIN IVRVoiceConfiguration ivc ON ti.IVRVoiceConfigurationId = ivc.Id
WHERE ti.IsIvr = 1;
*/
