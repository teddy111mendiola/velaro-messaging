<#
.SYNOPSIS
    Tests IVR long response handling
.DESCRIPTION
    Simulates calling the IVR and providing long-form responses
    to verify the system can handle 60-180 second inputs
.PARAMETER PhoneNumber
    The Twilio IVR phone number to call
.PARAMETER Duration
    Target speech duration in seconds (60, 120, or 180)
.EXAMPLE
    .\Test-IVR-LongResponse.ps1 -PhoneNumber "+15551234567" -Duration 60
#>

param(
    [Parameter(Mandatory=$true)]
    [string]$PhoneNumber,

    [Parameter(Mandatory=$false)]
    [ValidateSet(60, 120, 180)]
    [int]$Duration = 60
)

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "   IVR Long Response Test" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Phone Number: $PhoneNumber" -ForegroundColor White
Write-Host "Target Duration: $Duration seconds" -ForegroundColor White
Write-Host ""

Write-Host "This test requires manual execution:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Call the IVR number: " -NoNewline
Write-Host $PhoneNumber -ForegroundColor Green
Write-Host "2. Navigate to the 'Long Response Test' node"
Write-Host "3. When prompted, speak continuously for $Duration seconds"
Write-Host ""

Write-Host "Speaking Tips:" -ForegroundColor Magenta
Write-Host "  - Read the sample script below at a natural pace"
Write-Host "  - Or describe your day in detail"
Write-Host "  - Or tell a story from your childhood"
Write-Host "  - Or count slowly: 'One Mississippi, Two Mississippi...'"
Write-Host ""

# Generate test script
Write-Host "==================================" -ForegroundColor Green
Write-Host "   Sample Script ($Duration seconds)" -ForegroundColor Green
Write-Host "==================================" -ForegroundColor Green
Write-Host ""

$baseScript = @"
I am now beginning the IVR long response test. This test is designed to verify that the
system can accurately capture and process extended user input lasting up to three minutes
or one hundred eighty seconds.

The purpose of this test is to ensure that users who need additional time to provide
detailed responses, such as those with accessibility needs or those providing complex
information, are not prematurely cut off by the system.

The current configuration allows for a maximum speech time of one hundred eighty seconds,
with an end of speech timeout of three point five seconds. This means that after I stop
speaking, the system will wait three and a half seconds before determining that my
response is complete and beginning to process what I have said.

This capability is particularly important for scenarios such as medical intake calls,
where patients may need to describe symptoms in detail, or customer service interactions
where detailed explanations of technical issues are required.
"@

$extendedScript = @"

To demonstrate the system's ability to handle natural pauses, I will now pause briefly.
[Pause for 2 seconds]

As you can see, the system did not prematurely end my input during that brief silence.
This is working as designed, as the end of speech timeout is configured to wait three
point five seconds before processing.

The system includes comprehensive logging to track speech confidence scores, duration,
filtering decisions, and interruption events. This data-driven approach allows us to
optimize the configuration based on real-world usage patterns rather than anecdotal
reports.

The speech recognition is powered by Deepgram's Nova Three General model, which provides
high accuracy for natural conversational speech. The system also includes vocabulary
hints for domain-specific terms to improve recognition accuracy for specialized use cases.
"@

$longScript = @"

I am now continuing to speak to reach the target duration for this extended test. The
Velaro messaging platform supports multiple conversation channels including web chat,
SMS, email, Facebook Messenger, WhatsApp, and voice through Twilio integration.

Each channel has its own unique characteristics and requirements. Voice channels like
this IVR system require real-time processing with low latency, while text channels
can handle asynchronous communication patterns.

The architecture uses Entity Framework Core for data persistence, with careful attention
to relationship loading through Include statements to avoid null reference errors. The
system uses a workflow engine that allows customers to design custom conversation flows
with branching logic, user input collection, and integration with external systems.

For voice specifically, we support both workflow-based interactions and AI-powered
conversations using OpenAI's GPT models. The AI configuration includes system prompts,
knowledge base integration through Azure Cognitive Search, and function calling for
dynamic integrations.

Error handling is critical in production voice systems. We track IVR-specific errors
with error codes, messages, and timestamps on the conversation record, allowing support
teams to diagnose issues quickly and improve the system over time.
"@

# Select script based on duration
if ($Duration -eq 60) {
    $script = $baseScript
} elseif ($Duration -eq 120) {
    $script = $baseScript + $extendedScript
} else {
    $script = $baseScript + $extendedScript + $longScript
}

# Add closing
$script += @"


I am now approaching the target duration for this test. The system should be capturing
every word I speak with full transcription accuracy. When I finish speaking and remain
silent for three point five seconds, the system will automatically process my input and
continue with the workflow.

This concludes the long response test. Thank you for your patience.
"@

Write-Host $script -ForegroundColor White
Write-Host ""

# Calculate expected word count
$wordCount = ($script -split '\s+').Count
$estimatedDuration = [Math]::Round($wordCount / 2.5, 1) # 2.5 words per second

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "   Script Statistics" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host "Words: $wordCount"
Write-Host "Estimated speaking time: $estimatedDuration seconds"
Write-Host "Target duration: $Duration seconds"
Write-Host ""

Write-Host "==================================" -ForegroundColor Green
Write-Host "   Expected Outcomes" -ForegroundColor Green
Write-Host "==================================" -ForegroundColor Green
Write-Host "✓ System captures full speech up to $Duration seconds" -ForegroundColor White
Write-Host "✓ No premature timeout during natural pauses (< 3.5s)" -ForegroundColor White
Write-Host "✓ Automatic processing after 3.5s of silence" -ForegroundColor White
if ($Duration -eq 180) {
    Write-Host "✓ Auto-processes at 180s limit without waiting for silence" -ForegroundColor White
}
Write-Host "✓ Logs show [WS-INTERRUPT-ACCEPTED] with accurate duration" -ForegroundColor White
Write-Host "✓ Transcript in database matches spoken content" -ForegroundColor White
Write-Host ""

Write-Host "==================================" -ForegroundColor Magenta
Write-Host "   Verification Steps" -ForegroundColor Magenta
Write-Host "==================================" -ForegroundColor Magenta
Write-Host ""
Write-Host "After completing the call, verify the results:" -ForegroundColor Yellow
Write-Host ""
Write-Host "1. Find your conversation in the database"
Write-Host "2. Check the message transcript"
Write-Host "3. Verify IVR metrics (if implemented)"
Write-Host "4. Review application logs for [WS-INTERRUPT] entries"
Write-Host ""

$proceed = Read-Host "Generate SQL verification queries? (Y/N)"

if ($proceed -eq 'Y' -or $proceed -eq 'y') {
    $sqlQueries = @"
-- =================================
-- IVR Long Response Test Verification
-- Generated: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
-- Target Duration: $Duration seconds
-- =================================

-- STEP 1: Find the most recent test conversation
SELECT TOP 10
    cb.Id AS ConversationId,
    cb.Source,
    cb.StartTimestamp,
    cb.EndTimestamp,
    DATEDIFF(SECOND, cb.StartTimestamp, COALESCE(cb.EndTimestamp, GETUTCDATE())) AS DurationSeconds,
    cb.Status,
    cb.IVRErrorCode,
    cb.IVRErrorMessage,
    c.Phone AS CallerPhone,
    ti.PhoneNumber AS IVRPhoneNumber
FROM ConversationBases cb
INNER JOIN Contacts c ON cb.ContactId = c.Id
LEFT JOIN TwilioIntegrations ti ON cb.TeamId = ti.TeamId AND ti.IsIvr = 1
WHERE cb.Source = 'TwilioIVR'
ORDER BY cb.StartTimestamp DESC;

-- Copy the ConversationId from above and set it here:
DECLARE @ConversationId BIGINT = 0; -- <<<< REPLACE WITH ACTUAL CONVERSATION ID

-- =================================
-- STEP 2: Check the conversation messages and transcript
-- =================================
SELECT
    m.Id,
    m.Type,
    m.Timestamp,
    m.Text,
    LEN(m.Text) AS CharacterCount,
    LEN(m.Text) - LEN(REPLACE(m.Text, ' ', '')) + 1 AS WordCount,
    CAST((LEN(m.Text) - LEN(REPLACE(m.Text, ' ', '')) + 1) / 2.5 AS DECIMAL(10,1)) AS EstimatedDurationSeconds
FROM Messages m
WHERE m.ConversationBaseId = @ConversationId
ORDER BY m.Timestamp;

-- =================================
-- STEP 3: Check IVR configuration used
-- =================================
SELECT
    cb.Id AS ConversationId,
    ti.PhoneNumber,
    ivc.Name AS ConfigName,
    ivc.MaxSpeechTime,
    ivc.SpeechTimeout,
    ivc.EndOfSpeechTimeout,
    ivc.SilenceDuration,
    ivc.SpeechModel,
    ivc.TranscriptionProvider
FROM ConversationBases cb
INNER JOIN TwilioIntegrations ti ON cb.TeamId = ti.TeamId
LEFT JOIN IVRVoiceConfiguration ivc ON ti.IVRVoiceConfigurationId = ivc.Id
WHERE cb.Id = @ConversationId;

-- =================================
-- STEP 4: Check IVR Metrics (if table exists)
-- =================================
IF OBJECT_ID('IVRMetrics', 'U') IS NOT NULL
BEGIN
    SELECT
        EventType,
        EventTimestamp,
        SpeechText,
        SpeechConfidence,
        SpeechDuration,
        SilenceBeforeSpeech,
        DuringAgentSpeech,
        Interrupted,
        WasFiltered,
        FilterReason,
        ProcessingTime,
        ResultStatus
    FROM IVRMetrics
    WHERE ConversationId = @ConversationId
    ORDER BY EventTimestamp;
END
ELSE
BEGIN
    SELECT 'IVRMetrics table not yet implemented' AS Note;
END

-- =================================
-- STEP 5: Test Results Analysis
-- =================================

-- Check if full speech was captured (should be > 150 words for 60s test)
DECLARE @ExpectedMinWords INT = $Duration * 2; -- 2 words per second minimum

SELECT
    @ConversationId AS ConversationId,
    '$Duration seconds' AS TargetDuration,
    SUM(LEN(m.Text) - LEN(REPLACE(m.Text, ' ', '')) + 1) AS ActualWordCount,
    @ExpectedMinWords AS ExpectedMinWords,
    CASE
        WHEN SUM(LEN(m.Text) - LEN(REPLACE(m.Text, ' ', '')) + 1) >= @ExpectedMinWords
        THEN 'PASS ✓'
        ELSE 'FAIL ✗ (Speech may have been cut off)'
    END AS TestResult,
    CASE
        WHEN cb.IVRErrorCode IS NOT NULL
        THEN 'FAIL ✗ (Error: ' + cb.IVRErrorCode + ')'
        ELSE 'PASS ✓'
    END AS ErrorCheck
FROM Messages m
INNER JOIN ConversationBases cb ON m.ConversationBaseId = cb.Id
WHERE m.ConversationBaseId = @ConversationId
  AND m.Type = 'Contact'
GROUP BY cb.IVRErrorCode;

-- =================================
-- STEP 6: Search application logs
-- =================================

-- Run these commands in your application log viewer or PowerShell:

/*
# Find the conversation in logs
grep -i "$($PhoneNumber -replace '\+', '\+')" application.log | tail -50

# Find speech events for this conversation
grep "\[WS-INTERRUPT\]" application.log | grep "conversationId=XXX" | tail -20

# Find any errors
grep -i "error\|exception" application.log | grep "conversationId=XXX"
*/

SELECT 'Verification queries generated. Run each step and document results in IVR_LONG_RESPONSE_TEST.md' AS Instructions;
"@

    $outputFile = "IVR_LongResponse_Test_Verification_$(Get-Date -Format 'yyyyMMdd_HHmmss').sql"
    $sqlQueries | Out-File -FilePath $outputFile -Encoding UTF8

    Write-Host ""
    Write-Host "✓ SQL verification queries saved to: $outputFile" -ForegroundColor Green
    Write-Host ""
}

Write-Host "==================================" -ForegroundColor Cyan
Write-Host "   Ready to Test!" -ForegroundColor Cyan
Write-Host "==================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Call " -NoNewline
Write-Host $PhoneNumber -ForegroundColor Green -NoNewline
Write-Host " now and read the script above."
Write-Host ""
Write-Host "Document your results in:" -ForegroundColor Yellow
Write-Host "  docs\IVR_LONG_RESPONSE_TEST.md" -ForegroundColor White
Write-Host ""
