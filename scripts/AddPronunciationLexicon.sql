-- =============================================
-- Pronunciation Lexicon Migration Script
-- Description: Adds PronunciationLexicon table and seeds with default global rules
-- Date: 2025-12-16
-- =============================================

-- Create the PronunciationLexicons table
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[PronunciationLexicons]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[PronunciationLexicons](
        [Id] [int] IDENTITY(1,1) NOT NULL,
        [SiteId] [int] NULL,
        [TeamId] [int] NULL,
        [CorrectedText] [nvarchar](256) NOT NULL,
        [Misrecognitions] [nvarchar](2048) NOT NULL,
        [Type] [int] NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [Order] [int] NOT NULL DEFAULT 0,
        [Notes] [nvarchar](512) NULL,
        [CreatedAt] [datetimeoffset](7) NOT NULL DEFAULT SYSDATETIMEOFFSET(),
        [UpdatedAt] [datetimeoffset](7) NULL,
        [CreatedBy] [nvarchar](128) NULL,
        [UpdatedBy] [nvarchar](128) NULL,
        CONSTRAINT [PK_PronunciationLexicons] PRIMARY KEY CLUSTERED ([Id] ASC)
    )

    PRINT 'Created PronunciationLexicons table'
END
ELSE
BEGIN
    PRINT 'PronunciationLexicons table already exists'
END
GO

-- Create index for efficient lookups
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_PronunciationLexicons_SiteId_Type_IsActive' AND object_id = OBJECT_ID('PronunciationLexicons'))
BEGIN
    CREATE NONCLUSTERED INDEX [IX_PronunciationLexicons_SiteId_Type_IsActive]
    ON [dbo].[PronunciationLexicons] ([SiteId] ASC, [Type] ASC, [IsActive] ASC)

    PRINT 'Created index IX_PronunciationLexicons_SiteId_Type_IsActive'
END
GO

-- Add foreign key constraint to Teams table
IF NOT EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_PronunciationLexicons_Teams_TeamId')
BEGIN
    ALTER TABLE [dbo].[PronunciationLexicons]
    ADD CONSTRAINT [FK_PronunciationLexicons_Teams_TeamId]
    FOREIGN KEY([TeamId]) REFERENCES [dbo].[Teams]([Id])

    PRINT 'Created foreign key FK_PronunciationLexicons_Teams_TeamId'
END
GO

-- =============================================
-- Seed Default Global Pronunciation Rules
-- =============================================

-- Type enum values:
-- 1 = Speech (input from user)
-- 2 = TTS (output to user)
-- 3 = Both (input and output)

-- Insert global rules (SiteId = NULL) for common technical terms
-- These will apply to all customers unless overridden

-- Global TTS rules for common technical terms
INSERT INTO [dbo].[PronunciationLexicons]
    ([SiteId], [TeamId], [CorrectedText], [Misrecognitions], [Type], [IsActive], [Order], [Notes], [CreatedBy])
VALUES
    -- Technical acronyms
    (NULL, NULL, 'A P I', 'api', 2, 1, 10, 'Technical term - TTS pronunciation', 'System'),
    (NULL, NULL, 'A I', 'ai', 2, 1, 11, 'Technical term - TTS pronunciation', 'System'),
    (NULL, NULL, 'H T T P', 'http', 2, 1, 12, 'Technical term - TTS pronunciation', 'System'),
    (NULL, NULL, 'H T T P S', 'https', 2, 1, 13, 'Technical term - TTS pronunciation', 'System'),
    (NULL, NULL, 'J S O N', 'json', 2, 1, 14, 'Technical term - TTS pronunciation', 'System'),
    (NULL, NULL, 'A P I key', 'api key', 2, 1, 15, 'Technical term - TTS pronunciation', 'System'),
    (NULL, NULL, 'O A U T H token', 'OAuth token,oauth token', 2, 1, 16, 'Technical term - TTS pronunciation', 'System'),

    -- Company/Product names
    (NULL, NULL, 'Eleven Labs', 'elevenlabs', 2, 1, 20, 'Company name pronunciation', 'System'),
    (NULL, NULL, 'velaro', 'velaro', 3, 1, 21, 'Company name pronunciation', 'System')
GO

PRINT 'Seeded global pronunciation rules'
GO

-- =============================================
-- Example: Customer-Specific Rules
-- =============================================
-- Uncomment and modify for specific customer needs
-- Example for Casino M8trix (SiteId would need to be determined):

/*
DECLARE @CasinoM8trixSiteId INT = NULL -- Replace with actual SiteId

IF @CasinoM8trixSiteId IS NOT NULL
BEGIN
    INSERT INTO [dbo].[PronunciationLexicons]
        ([SiteId], [TeamId], [CorrectedText], [Misrecognitions], [Type], [IsActive], [Order], [Notes], [CreatedBy])
    VALUES
        -- Casino M8trix pronunciation rules for both speech input and TTS output
        (@CasinoM8trixSiteId, NULL, 'matrix', 'm8trix,m 8 trix,m eight trix,m8 trix', 3, 1, 100, 'Casino M8trix company name pronunciation', 'Migration')

    PRINT 'Seeded Casino M8trix pronunciation rules'
END
ELSE
BEGIN
    PRINT 'WARNING: Casino M8trix SiteId not specified - skipping customer-specific rules'
    PRINT 'To add Casino M8trix rules later, run:'
    PRINT 'INSERT INTO PronunciationLexicons (SiteId, CorrectedText, Misrecognitions, Type, IsActive, [Order], Notes, CreatedBy)'
    PRINT 'VALUES (<SiteId>, ''matrix'', ''m8trix,m 8 trix,m eight trix,m8 trix'', 3, 1, 100, ''Casino M8trix company name'', ''Admin'')'
END
*/

-- =============================================
-- Verification
-- =============================================
SELECT
    COUNT(*) as TotalRules,
    SUM(CASE WHEN SiteId IS NULL THEN 1 ELSE 0 END) as GlobalRules,
    SUM(CASE WHEN SiteId IS NOT NULL THEN 1 ELSE 0 END) as CustomerSpecificRules
FROM [dbo].[PronunciationLexicons]

SELECT
    Id,
    CASE WHEN SiteId IS NULL THEN 'GLOBAL' ELSE CAST(SiteId AS NVARCHAR) END as SiteId,
    CorrectedText,
    Misrecognitions,
    CASE Type
        WHEN 1 THEN 'Speech'
        WHEN 2 THEN 'TTS'
        WHEN 3 THEN 'Both'
    END as Type,
    IsActive,
    [Order],
    Notes
FROM [dbo].[PronunciationLexicons]
ORDER BY [Order], SiteId, CorrectedText

PRINT ''
PRINT 'Migration completed successfully!'
PRINT 'Note: Customer-specific rules must be added manually with the correct SiteId'
