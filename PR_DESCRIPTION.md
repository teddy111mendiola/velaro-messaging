# 🚨 CRITICAL SECURITY FIX - DO NOT MERGE TO PRODUCTION WITHOUT COMPLETING CHECKLIST BELOW

## ⚠️ BLOCKING ISSUES - MUST BE RESOLVED BEFORE PRODUCTION DEPLOYMENT

This PR fixes a **HIGH SEVERITY security vulnerability** where Azure Storage account credentials were hardcoded in source code.

**⛔ THIS PR CANNOT GO TO PRODUCTION UNTIL ALL ITEMS IN THE CHECKLIST ARE COMPLETED ⛔**

---

## 🔍 What Was Exposed

**Storage Account**: `velaroaitrainingdata`
**Access**: Full admin access to AI training data and crawler results
**Location**: `server/Velaro.Messaging/Services/FileStorageService.cs` line 96

**Hardcoded connection string** (now removed):
```csharp
AccountKey=eEG3xV8k/AscZPLH8WgPacboKkYG/GHQuhXt99gK43aNTgmiluO/rmtCWKH5g2kHaURhuDMcOzYh+AStcU4uWA==
```

---

## ✅ MANDATORY PRE-PRODUCTION CHECKLIST

**All items must be completed and checked off before merging to production:**

### 1. ✋ STOP - Identify Which Key Is Exposed (5 minutes)

**You MUST determine if the exposed key is key1 or key2 before proceeding.**

**Option A - Azure Portal:**
- [ ] Go to Azure Portal → Storage Accounts → `velaroaitrainingdata`
- [ ] Click "Access keys" in left menu
- [ ] Compare exposed key `eEG3xV8k/Asc...` with displayed key1 and key2
- [ ] Document which key is exposed: **key1** or **key2** → _____________

**Option B - Azure CLI:**
```bash
az storage account keys list \
  --account-name velaroaitrainingdata \
  --resource-group <YOUR-RESOURCE-GROUP-NAME> \
  --query "[].{KeyName:keyName, Value:value}" \
  --output table
```

---

### 2. 🔄 Rotate Storage Keys (10 minutes)

**IMPORTANT: Use the safe rotation method to avoid downtime.**

**Step 1: Rotate the NON-EXPOSED key first**
- [ ] If exposed key is **key1** → Rotate **key2** first
- [ ] If exposed key is **key2** → Rotate **key1** first

```bash
# Rotate the OTHER key (not the exposed one)
az storage account keys renew \
  --account-name velaroaitrainingdata \
  --resource-group <YOUR-RESOURCE-GROUP-NAME> \
  --key <key1 OR key2 - whichever is NOT exposed>
```

**Step 2: Copy the NEW connection string**
- [ ] Go to Azure Portal → Storage Accounts → `velaroaitrainingdata` → Access keys
- [ ] Click "Show" next to the key you just rotated
- [ ] Copy the **full connection string** (not just the key)

---

### 3. ⚙️ Update Application Configuration (15 minutes)

**This code now expects `AppSettings.AiDataSourceConnectionString` to be configured.**

**Development Environment:**
- [ ] Update `~/.velaro/messaging.development.config` or local secrets
- [ ] Add: `AiDataSourceConnectionString=<NEW-CONNECTION-STRING>`
- [ ] Test locally (see testing section below)

**Staging Environment:**
- [ ] Go to Azure Portal → App Service → Configuration → Application settings
- [ ] Add or update: `AppSettings__AiDataSourceConnectionString` = `<NEW-CONNECTION-STRING>`
- [ ] Click "Save" → Click "Continue" to restart app

**Production Environment:**
- [ ] Go to Azure Portal → App Service → Configuration → Application settings
- [ ] Add or update: `AppSettings__AiDataSourceConnectionString` = `<NEW-CONNECTION-STRING>`
- [ ] Click "Save" → **DO NOT RESTART YET**
- [ ] Schedule deployment during maintenance window

---

### 4. 🧪 Testing Requirements (20 minutes)

**You MUST test the web crawler functionality before deploying to production.**

**Test in Staging Environment:**
- [ ] Deploy this branch to staging
- [ ] Log into the application
- [ ] Navigate to web scraping/crawler feature
- [ ] Trigger a new web crawl with test URLs
- [ ] Verify crawl completes successfully
- [ ] Verify results are retrieved from blob storage
- [ ] Check logs for any connection errors

**Expected behavior:**
- Crawler should execute without errors
- Results should be stored in `velaroaitrainingdata` storage account
- Web scraping controller should retrieve JSON from blob storage successfully

**If tests fail:**
- Verify `AppSettings__AiDataSourceConnectionString` is set correctly in App Service Configuration
- Check the connection string format (should include `DefaultEndpointsProtocol=https;AccountName=...`)
- Verify the storage key is the newly rotated key, not the old one

---

### 5. 🔒 Invalidate Exposed Key (2 minutes)

**Only complete this step AFTER successful testing in staging.**

- [ ] Rotate the originally exposed key to make it useless

```bash
# Rotate the exposed key to invalidate it
az storage account keys renew \
  --account-name velaroaitrainingdata \
  --resource-group <YOUR-RESOURCE-GROUP-NAME> \
  --key <key1 OR key2 - whichever WAS exposed>
```

---

### 6. 📋 Production Deployment Checklist

- [ ] All staging tests passed successfully
- [ ] Both storage keys have been rotated
- [ ] New connection string is configured in Production App Service
- [ ] Deployment scheduled during maintenance window
- [ ] Rollback plan documented
- [ ] Team notified of deployment

---

## 📝 What Changed in This PR

### Code Changes
**File**: `server/Velaro.Messaging/Services/FileStorageService.cs`

**Before** (line 96):
```csharp
var blobServiceClient = new BlobServiceClient(
    "DefaultEndpointsProtocol=https;" +
    "AccountName=velaroaitrainingdata;" +
    "AccountKey=eEG3xV8k/AscZPLH8WgPacboKkYG/GHQuhXt99gK43aNTgmiluO/rmtCWKH5g2kHaURhuDMcOzYh+AStcU4uWA==;" +
    "EndpointSuffix=core.windows.net"
);
```

**After** (line 96):
```csharp
var blobServiceClient = new BlobServiceClient(AppSettings.AiDataSourceConnectionString);
```

### Documentation Added
- `docs/SECURITY_EXPOSED_STORAGE_KEY.md` - Comprehensive security analysis and remediation guide

### Pattern Alignment
This change aligns with the existing secure pattern used in `BlobStorageService.cs` (lines 77-82), which already uses `AppSettings.AiDataSourceConnectionString`.

---

## 🎯 Impact Analysis

### What This Fixes
- ✅ Removes hardcoded credentials from source code
- ✅ Prevents unauthorized access to AI training data
- ✅ Eliminates risk of data deletion or exfiltration
- ✅ Follows security best practices (secrets in config, not code)

### What This Affects
- ⚠️ **Web Scraping Controller** (`WebScrapingController.cs` line 35) - Uses `FileStorageService.GetJsonFromBlobAsync()`
- ⚠️ **Crawler Results Retrieval** - Reads JSON files from blob storage

### Zero Code Changes Required After Merge
Once the configuration is updated in App Service settings, **no additional code changes are needed**. The application will use the configured connection string automatically.

---

## ⚠️ Additional Security Notes

### Other Exposed Keys in Git History
There are 2 additional commented-out storage keys in `/server/Velaro.WebJobs.Messaging/appsettings.json` lines 2-4.

**These are neutralized by:**
1. Rotating all storage keys (as per this checklist)
2. Old keys become useless even if someone finds them in Git history

**Optional cleanup** (not blocking for this PR):
- Use BFG Repo Cleaner to remove from Git history
- See `docs/SECURITY_EXPOSED_STORAGE_KEY.md` for instructions

---

## 🚀 Deployment Order

**DO NOT SKIP STEPS - FOLLOW THIS EXACT ORDER:**

1. ✅ Complete all items in "MANDATORY PRE-PRODUCTION CHECKLIST" above
2. ✅ Merge this PR to master
3. ✅ Deploy to staging
4. ✅ Run full test suite in staging
5. ✅ Verify web crawler works in staging
6. ✅ Deploy to production during maintenance window
7. ✅ Verify web crawler works in production
8. ✅ Rotate the exposed key to invalidate it (if not already done)

---

## 📞 Questions or Issues?

**If you encounter any problems:**
1. Check the detailed documentation: `docs/SECURITY_EXPOSED_STORAGE_KEY.md`
2. Verify App Service configuration has `AppSettings__AiDataSourceConnectionString` set
3. Ensure connection string format is correct (includes AccountName, AccountKey, etc.)
4. Check App Service logs for connection errors

**Need help?** Review the comprehensive guide in the `docs/SECURITY_EXPOSED_STORAGE_KEY.md` file included in this PR.

---

## ⛔ FINAL REMINDER

**THIS PR CANNOT BE MERGED TO PRODUCTION UNTIL:**
- All checklist items above are completed and checked off
- Staging tests pass successfully
- Storage keys are rotated
- App Service configuration is updated
- Team lead approves deployment

**Merging without completing these steps WILL break the web crawler functionality in production.**
