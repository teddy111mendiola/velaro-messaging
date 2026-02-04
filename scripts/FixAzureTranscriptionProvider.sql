-- ============================================================================
-- Fix Azure TranscriptionProvider - Convert to Deepgram for Twilio Compatibility
-- ============================================================================
-- Problem: Twilio ConversationRelay does NOT support transcriptionProvider="Azure"
-- Error: "No enum constant for provided name: Azure" (Twilio Error 64101)
-- Solution: Change all "Azure" to "Deepgram" (supported by Twilio)
--
-- Twilio ONLY supports: "Deepgram" or "Google" for ConversationRelay STT
-- ============================================================================

-- ============================================================================
-- STEP 1: Find all configurations with "Azure" transcription provider
-- ============================================================================

SELECT
    Id,
    Name,
    TranscriptionProvider,
    SpeechModel,
    TranscriptionLanguage,
    VocabularyHints
FROM IVRVoiceConfiguration
WHERE TranscriptionProvider = 'Azure';

-- Check which integrations are affected
SELECT
    ti.Id AS IntegrationId,
    ti.PhoneNumber,
    ti.IsIvr,
    ivc.Id AS ConfigId,
    ivc.Name AS ConfigName,
    ivc.TranscriptionProvider,
    ivc.SpeechModel
FROM TwilioIntegrations ti
INNER JOIN IVRVoiceConfiguration ivc ON ti.IVRVoiceConfigurationId = ivc.Id
WHERE ti.IsIvr = 1
  AND ivc.TranscriptionProvider = 'Azure';

-- ============================================================================
-- STEP 2: Fix all "Azure" configurations by changing to "Deepgram"
-- ============================================================================

-- WARNING: This will update ALL configurations with TranscriptionProvider = 'Azure'
-- Uncomment the UPDATE statement below to apply the fix

/*
UPDATE IVRVoiceConfiguration
SET
    TranscriptionProvider = 'Deepgram',
    SpeechModel = CASE
        -- If SpeechModel is null or an Azure-specific model, set to Deepgram default
        WHEN SpeechModel IS NULL OR SpeechModel LIKE '%azure%' THEN 'nova-3-general'
        -- Otherwise keep existing model (might already be Deepgram-compatible)
        ELSE SpeechModel
    END,
    UpdatedAt = GETUTCDATE(),
    UpdatedBy = 'FixAzureTranscriptionProvider.sql'
WHERE TranscriptionProvider = 'Azure';

SELECT @@ROWCOUNT AS 'Rows Updated';
*/

-- ============================================================================
-- STEP 3: Verify the fix
-- ============================================================================

-- After running the UPDATE, verify the changes
/*
SELECT
    Id,
    Name,
    TranscriptionProvider,
    SpeechModel,
    UpdatedAt,
    UpdatedBy
FROM IVRVoiceConfiguration
WHERE UpdatedBy = 'FixAzureTranscriptionProvider.sql';
*/

-- ============================================================================
-- NOTES:
-- ============================================================================
-- 1. Deepgram-compatible models:
--    - nova-3-general (default, most accurate)
--    - nova-2-general (less aggressive, better for slow speakers)
--    - nova-3-phonecall
--    - nova-2-phonecall
--    - whisper-large
--    - whisper-medium
--
-- 2. If you also need to check Azure App Settings, look for:
--    ConversationRelay__TranscriptionProvider = "Azure"
--    This should be changed to "Deepgram" in Azure Portal
--
-- 3. Code defaults (when database config is null):
--    - TranscriptionProvider: "Deepgram"
--    - SpeechModel: "nova-3-general"
--    See: TwilioVoiceWebhookController.cs lines 203-205
-- ============================================================================
