-- =============================================
-- Add Casino M8trix Pronunciation Rules
-- Description: Adds customer-specific pronunciation rules for Casino M8trix
-- Date: 2025-12-16
-- =============================================

-- Step 1: Find the Casino M8trix SiteId
DECLARE @CasinoM8trixSiteId INT

-- Look for Casino M8trix in the Tenants table
SELECT @CasinoM8trixSiteId = Id
FROM Tenants
WHERE CompanyName LIKE '%M8trix%' OR CompanyName LIKE '%Casino M8trix%' OR CompanyName LIKE '%M 8 trix%'

-- Display what we found
IF @CasinoM8trixSiteId IS NOT NULL
BEGIN
    PRINT 'Found Casino M8trix:'
    SELECT Id as SiteId, CompanyName, CreatedDate
    FROM Tenants
    WHERE Id = @CasinoM8trixSiteId
END
ELSE
BEGIN
    PRINT 'ERROR: Casino M8trix not found in Tenants table'
    PRINT 'Please search manually:'
    PRINT 'SELECT Id, CompanyName FROM Tenants WHERE CompanyName LIKE ''%m8trix%'''
    PRINT ''
    PRINT 'Then run this script again after setting @CasinoM8trixSiteId manually'
    RETURN
END

-- Step 2: Check if rules already exist
IF EXISTS (SELECT 1 FROM PronunciationLexicons WHERE SiteId = @CasinoM8trixSiteId)
BEGIN
    PRINT ''
    PRINT 'WARNING: Pronunciation rules already exist for this SiteId:'
    SELECT
        Id,
        CorrectedText,
        Misrecognitions,
        CASE Type WHEN 1 THEN 'Speech' WHEN 2 THEN 'TTS' WHEN 3 THEN 'Both' END as Type,
        IsActive,
        Notes
    FROM PronunciationLexicons
    WHERE SiteId = @CasinoM8trixSiteId
    ORDER BY [Order]

    PRINT ''
    PRINT 'Do you want to continue and add more rules? (Comment out the RETURN below to proceed)'
    -- RETURN  -- Uncomment to prevent duplicate insertion
END

-- Step 3: Insert Casino M8trix pronunciation rules
PRINT ''
PRINT 'Adding Casino M8trix pronunciation rules...'

INSERT INTO PronunciationLexicons
    (SiteId, TeamId, CorrectedText, Misrecognitions, Type, IsActive, [Order], Notes, CreatedAt, CreatedBy)
VALUES
    -- Main company name variations - apply to both speech input and TTS output
    (@CasinoM8trixSiteId, NULL, 'matrix', 'm8trix,m 8 trix,m eight trix,m8 trix,em eight tricks,matrix casino', 3, 1, 100,
     'Casino M8trix company name - all known variations', 'Migration'),

    -- Casino M8trix full name variations
    (@CasinoM8trixSiteId, NULL, 'Casino matrix', 'casino m8trix,casino m 8 trix,casino m eight trix', 3, 1, 101,
     'Casino M8trix full name variations', 'Migration'),

    -- Common misrecognitions in sentences
    (@CasinoM8trixSiteId, NULL, 'matrix', 'metrics,ma tricks,may tricks', 3, 1, 102,
     'Common speech recognition errors for m8trix', 'Migration')

PRINT 'Successfully added Casino M8trix pronunciation rules'

-- Step 4: Verify the rules were added
PRINT ''
PRINT 'Verification - Rules added for Casino M8trix (SiteId: ' + CAST(@CasinoM8trixSiteId AS NVARCHAR) + '):'
SELECT
    Id,
    CorrectedText,
    Misrecognitions,
    CASE Type
        WHEN 1 THEN 'Speech (Input)'
        WHEN 2 THEN 'TTS (Output)'
        WHEN 3 THEN 'Both'
    END as AppliesTo,
    IsActive,
    [Order],
    Notes,
    CreatedBy,
    CreatedAt
FROM PronunciationLexicons
WHERE SiteId = @CasinoM8trixSiteId
ORDER BY [Order]

-- Step 5: Test examples
PRINT ''
PRINT '=============================================='
PRINT 'Test Examples:'
PRINT '=============================================='
PRINT ''
PRINT 'Speech Input Test Cases:'
PRINT '  User says: "I want to visit m 8 trix"'
PRINT '  Should process as: "I want to visit matrix"'
PRINT ''
PRINT '  User says: "casino m eight trix"'
PRINT '  Should process as: "casino matrix"'
PRINT ''
PRINT 'TTS Output Test Cases:'
PRINT '  Bot text: "Welcome to m8trix casino"'
PRINT '  Should speak: "Welcome to matrix casino"'
PRINT ''
PRINT '  Bot text: "Visit Casino M8trix"'
PRINT '  Should speak: "Visit Casino matrix"'
PRINT ''
PRINT '=============================================='
PRINT 'Next Steps:'
PRINT '=============================================='
PRINT '1. Test with an actual IVR call to Casino M8trix'
PRINT '2. Monitor logs for pronunciation replacements'
PRINT '3. Add more variations if needed based on customer feedback'
PRINT '4. Cache will refresh within 15 minutes of this change'
PRINT ''
PRINT 'To add more variations later:'
PRINT 'UPDATE PronunciationLexicons'
PRINT 'SET Misrecognitions = Misrecognitions + '',new variation'''
PRINT 'WHERE SiteId = ' + CAST(@CasinoM8trixSiteId AS NVARCHAR) + ' AND CorrectedText = ''matrix'''
PRINT ''
