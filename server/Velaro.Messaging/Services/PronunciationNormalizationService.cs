using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services
{
    public interface IPronunciationNormalizationService
    {
        /// <summary>
        /// Normalizes speech input from users using pronunciation rules
        /// </summary>
        Task<string> NormalizeSpeechInputAsync(string input, int siteId, int? teamId = null);

        /// <summary>
        /// Normalizes TTS output to users using pronunciation rules
        /// </summary>
        Task<string> NormalizeTTSOutputAsync(string output, int siteId, int? teamId = null);

        /// <summary>
        /// Clears the cached pronunciation rules (call after updating rules in database)
        /// </summary>
        void ClearCache(int? siteId = null);
    }

    public class PronunciationNormalizationService : IPronunciationNormalizationService
    {
        private readonly MessagingContext _context;
        private readonly IMemoryCache _cache;
        private static readonly ILoggingService Logger = new LoggingService<PronunciationNormalizationService>();
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(15);

        public PronunciationNormalizationService(MessagingContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<string> NormalizeSpeechInputAsync(string input, int siteId, int? teamId = null)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            var rules = await GetPronunciationRulesAsync(siteId, teamId, LexiconType.Speech);
            return ApplyPronunciationRules(input, rules, "Speech Input");
        }

        public async Task<string> NormalizeTTSOutputAsync(string output, int siteId, int? teamId = null)
        {
            if (string.IsNullOrEmpty(output))
                return output;

            var rules = await GetPronunciationRulesAsync(siteId, teamId, LexiconType.TTS);
            return ApplyPronunciationRules(output, rules, "TTS Output");
        }

        public void ClearCache(int? siteId = null)
        {
            if (siteId.HasValue)
            {
                _cache.Remove($"pronunciation_rules_{siteId}_Speech");
                _cache.Remove($"pronunciation_rules_{siteId}_TTS");
                Logger.Info($"Cleared pronunciation cache for siteId={siteId}");
            }
            else
            {
                _cache.Remove("pronunciation_rules_global_Speech");
                _cache.Remove("pronunciation_rules_global_TTS");
                Logger.Info("Cleared global pronunciation cache");
            }
        }

        private async Task<Dictionary<string, string>> GetPronunciationRulesAsync(
            int siteId, int? teamId, LexiconType type)
        {
            var cacheKey = $"pronunciation_rules_{siteId}_{type}";

            if (_cache.TryGetValue(cacheKey, out Dictionary<string, string> cachedRules))
            {
                Logger.Info($"Using cached pronunciation rules for siteId={siteId}, type={type}, count={cachedRules.Count}");
                return cachedRules;
            }

            var rules = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                // Load global rules first (SiteId = null)
                var globalRules = await _context.PronunciationLexicons
                    .Where(x => x.SiteId == null && x.IsActive)
                    .Where(x => x.Type == type || x.Type == LexiconType.Both)
                    .OrderBy(x => x.Order)
                    .ToListAsync();

                Logger.Info($"Loaded {globalRules.Count} global pronunciation rules for type={type}");

                // Load customer-specific rules (override global)
                var customerRules = await _context.PronunciationLexicons
                    .Where(x => x.SiteId == siteId && x.IsActive)
                    .Where(x => x.Type == type || x.Type == LexiconType.Both)
                    .Where(x => teamId == null || x.TeamId == null || x.TeamId == teamId)
                    .OrderBy(x => x.Order)
                    .ToListAsync();

                Logger.Info($"Loaded {customerRules.Count} customer-specific pronunciation rules for siteId={siteId}, type={type}");

                // Build the dictionary: global rules first, then customer overrides
                foreach (var lexicon in globalRules.Concat(customerRules))
                {
                    if (string.IsNullOrWhiteSpace(lexicon.Misrecognitions))
                        continue;

                    var misrecognitions = lexicon.Misrecognitions
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(m => m.Trim())
                        .Where(m => !string.IsNullOrWhiteSpace(m));

                    foreach (var misrecognition in misrecognitions)
                    {
                        // Later entries override earlier ones (customer rules override global)
                        rules[misrecognition] = lexicon.CorrectedText;
                    }
                }

                Logger.Info($"Built pronunciation dictionary for siteId={siteId}, type={type}: {rules.Count} total mappings");

                // Cache the rules 
                _cache.Set(cacheKey, rules, CacheDuration);

                return rules;
            }
            catch (Exception ex)
            {
                Logger.Error($"GetPronunciationRulesAsync EXCEPTION - siteId={siteId}, type={type}, error={ex.Message}, stackTrace={ex.StackTrace}");
                // Return empty dictionary on error - don't break the IVR flow
                return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private string ApplyPronunciationRules(string text, Dictionary<string, string> rules, string context)
        {
            if (string.IsNullOrEmpty(text) || rules.Count == 0)
                return text;

            try
            {
                var normalized = text;
                var replacementsMade = 0;

                foreach (var rule in rules)
                {
                    // Use word boundary matching to avoid replacing parts of other words
                    var pattern = $@"\b{Regex.Escape(rule.Key)}\b";
                    var newNormalized = Regex.Replace(normalized, pattern, rule.Value, RegexOptions.IgnoreCase);

                    if (newNormalized != normalized)
                    {
                        Logger.Info($"{context}: Replaced '{rule.Key}' with '{rule.Value}' in text");
                        normalized = newNormalized;
                        replacementsMade++;
                    }
                }

                if (replacementsMade > 0)
                {
                    Logger.Info($"{context}: Applied {replacementsMade} pronunciation rules - Original: '{text}' -> Normalized: '{normalized}'");
                }

                return normalized;
            }
            catch (Exception ex)
            {
                Logger.Error($"ApplyPronunciationRules EXCEPTION - context={context}, error={ex.Message}, stackTrace={ex.StackTrace}");
                // Return original text on error
                return text ?? string.Empty;
            }
        }
    }
}
