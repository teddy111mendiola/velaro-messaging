using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Velaro.Messaging.Hubs;

namespace Velaro.Messaging.Services
{
    public interface IMessageScrubberService
    {
        string ScrubMessage(string messageText);
    }

    public class MessageScrubberService : IMessageScrubberService
    {
        private readonly IHubContext<MessengerHub> _messengerHub;
        private readonly ILogger<MessageScrubberService> _logger;
        private readonly SensitiveDataPatterns _patterns;

        public MessageScrubberService(
            IHubContext<MessengerHub> messengerHub,
            ILogger<MessageScrubberService> logger)
        {
            _messengerHub = messengerHub ?? throw new ArgumentNullException(nameof(messengerHub));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _patterns = new SensitiveDataPatterns();
        }

        public string ScrubMessage(string messageText)
        {
            if (string.IsNullOrWhiteSpace(messageText))
                return messageText;

            try
            {
                string scrubbedText = messageText;
                var detections = new List<string>();

                // Check for danger phrases and scrub the entire message if found
                if (ContainsDangerPhrase(scrubbedText, out var detectedPhrase))
                {
                    LogSensitiveDataDetection("DangerPhrase", detectedPhrase, messageText.Length);
                    detections.Add("DangerPhrase");
                }

                // Apply pattern-based scrubbing (only scrubs matched sensitive data)
                scrubbedText = ApplyScrubbing(scrubbedText, detections);

                if (detections.Count > 0)
                {
                    LogSensitiveDataDetection(string.Join(", ", detections), null, messageText.Length);
                }

                return scrubbedText;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error scrubbing message. Returning original message for safety.");
                return messageText;
            }
        }

        private string ApplyScrubbing(string text, List<string> detections)
        {
            string result = text;

            // Apply danger phrase scrubbing
            result = ApplyDangerPhraseScrubbing(result, detections);

            // Apply pattern-based scrubbing
            result = ApplyPattern(result, _patterns.CreditCardRegex, "[redacted card]", "CreditCard", detections);
            result = ApplyPattern(result, _patterns.SsnRegex, "[redacted ssn]", "SSN", detections);
            result = ApplyPattern(result, _patterns.SinRegex, "[redacted sin]", "SIN", detections);

            if (_patterns.CardContextRegex.IsMatch(result))
            {
                result = ApplyPattern(result, _patterns.CvvRegex, "[redacted cvv]", "CVV", detections);
            }

            if (_patterns.BankContextRegex.IsMatch(result))
            {
                result = ApplyPattern(result, _patterns.BankAccountRegex, "[redacted account]", "BankAccount", detections);
            }

            return result;
        }

        private string ApplyDangerPhraseScrubbing(string text, List<string> detections)
        {
            string result = text;

            foreach (var phrase in _patterns.DangerPhrases)
            {
                // Case-insensitive replacement of danger phrases with the sensitive data after them
                var phraseIndex = result.IndexOf(phrase, StringComparison.OrdinalIgnoreCase);
                if (phraseIndex >= 0)
                {
                    // Find the text after the danger phrase (typically the sensitive value)
                    var afterPhrase = result.Substring(phraseIndex + phrase.Length).Trim();

                    // Extract the first word/token after the phrase (the sensitive value)
                    var match = Regex.Match(afterPhrase, @"^[\s:]*(\S+)");
                    if (match.Success)
                    {
                        var sensitiveValue = match.Groups[1].Value;
                        // Replace the danger phrase + sensitive value with danger phrase + redacted
                        result = result.Replace(phrase + match.Value, phrase + " [redacted]", StringComparison.OrdinalIgnoreCase);
                    }
                }
            }

            return result;
        }

        private string ApplyPattern(string text, Regex pattern, string replacement, string patternName, List<string> detections)
        {
            var matches = pattern.Matches(text);
            if (matches.Count > 0)
            {
                detections.Add(patternName);
                return pattern.Replace(text, replacement);
            }
            return text;
        }

        private bool ContainsDangerPhrase(string messageText, out string detectedPhrase)
        {
            foreach (var phrase in _patterns.DangerPhrases)
            {
                if (messageText.Contains(phrase, StringComparison.OrdinalIgnoreCase))
                {
                    detectedPhrase = phrase;
                    return true;
                }
            }
            detectedPhrase = null;
            return false;
        }

        private void LogSensitiveDataDetection(string detectionType, string phrase, int messageLength)
        {
            _logger.LogWarning(
                "Sensitive data detected and scrubbed. Type: {DetectionType}, Phrase: {Phrase}, MessageLength: {MessageLength}",
                detectionType,
                phrase ?? "N/A",
                messageLength);
        }
    }

    internal sealed class SensitiveDataPatterns
    {
        // Primary detection patterns
        public Regex CreditCardRegex { get; }
        public Regex CvvRegex { get; }
        public Regex SsnRegex { get; }
        public Regex SinRegex { get; }
        public Regex BankAccountRegex { get; }

        // Context detection patterns
        public Regex CardContextRegex { get; }
        public Regex BankContextRegex { get; }

        // Explicit danger phrases
        public string[] DangerPhrases { get; }

        public SensitiveDataPatterns()
        {
            // Compile all patterns once for performance
            CreditCardRegex = new Regex(
                @"\b\d{4}[\s-]?\d{4}[\s-]?\d{4}[\s-]?\d{4}\b",
                RegexOptions.Compiled,
                TimeSpan.FromSeconds(1));

            CvvRegex = new Regex(
                @"\b\d{3,4}\b",
                RegexOptions.Compiled,
                TimeSpan.FromSeconds(1));

            SsnRegex = new Regex(
                @"\b\d{3}-?\d{2}-?\d{4}\b",
                RegexOptions.Compiled,
                TimeSpan.FromSeconds(1));

            SinRegex = new Regex(
                @"\b\d{3}[\s-]?\d{3}[\s-]?\d{3}\b",
                RegexOptions.Compiled,
                TimeSpan.FromSeconds(1));

            BankAccountRegex = new Regex(
                @"\b\d{8,17}\b",
                RegexOptions.Compiled,
                TimeSpan.FromSeconds(1));

            CardContextRegex = new Regex(
                @"card|cvv|security code",
                RegexOptions.Compiled | RegexOptions.IgnoreCase,
                TimeSpan.FromSeconds(1));

            BankContextRegex = new Regex(
                @"account|bank|routing",
                RegexOptions.Compiled | RegexOptions.IgnoreCase,
                TimeSpan.FromSeconds(1));

            DangerPhrases = new[]
            {
                "my card number is",
                "my cvv is",
                "my social is",
                "my sin is",
                "my pin is",
                "my password is"
            };
        }
    }
}