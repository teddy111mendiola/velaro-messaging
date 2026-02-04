using System;
using System.Text.RegularExpressions;
using Velaro.Shared.Services;
using Velaro.Shared.Utilities;

namespace Velaro.Messaging.Utilities
{
    public static partial class InputValidator
    {
        private static readonly ILoggingService Logger = new LoggingService<InputValidatorLogger>();

        //text, number, email, phone
        public static bool IsValid(string type, string input, bool required = false, int? characterLimit = null,
            bool blockPersonalEmails = false)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return !required;
            }

            // Note: characterLimit=0 is treated as "no limit" due to the > 0 check
            // This provides defensive behavior if 0 is stored instead of null
            if (characterLimit.HasValue && characterLimit.Value > 0 && input.Length > characterLimit.Value)
            {
                return false;
            }

            var result = type switch
            {
                "email" => IsValidEmail(input, blockPersonalEmails),
                "phone" => IsValidPhone(input),
                "number" => IsValidNumber(input),
                _ => true
            };

            // Log if an unknown validation type is used (for debugging/monitoring)
            if (type != "email" && type != "phone" && type != "number" && type != "text")
            {
                Logger.Info($"Unknown validation type '{type}' - defaulting to accept input");
            }

            return result;
        }

        private static bool IsValidEmail(string email, bool blockPersonalEmails)
        {
            try
            {
                if (blockPersonalEmails)
                {
                    if (BlockedEmailDomains.IsBlocked(email))
                    {
                        return false;
                    }
                }

                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch (Exception ex)
            {
                Logger.Warn($"Email validation failed for '{email}': {ex.Message}");
                return false;
            }
        }

        [GeneratedRegex("^\\d{10}$")]
        private static partial Regex PhoneRegex();

        private static bool IsValidPhone(string phone)
        {
            return PhoneRegex().IsMatch(phone);
        }

        private static bool IsValidNumber(string number)
        {
            return double.TryParse(number, out _);
        }
    }

    // Helper class for logging from static InputValidator
    internal class InputValidatorLogger { }
}