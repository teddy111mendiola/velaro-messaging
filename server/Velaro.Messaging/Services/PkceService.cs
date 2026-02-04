using System;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Velaro.Messaging.Services
{
    public interface IPkceService
    {
        string GenerateVerifier();
        string GenerateChallenge(string verifier);
    }

    public class PkceService : IPkceService
    {
        public string GenerateVerifier()
        {
            const string chars = "abcdefghijklmnopqrstuvwxyz123456789";
            var random = new Random();
            var nonce = new char[128];

            for (var i = 0; i < nonce.Length; i++)
            {
                nonce[i] = chars[random.Next(chars.Length)];
            }

            return new string(nonce);
        }

        public string GenerateChallenge(string verifier)
        {
            using var sha256 = SHA256.Create();
            var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(verifier));
            var b64Hash = Convert.ToBase64String(hash);
            var code = Regex.Replace(b64Hash, "\\+", "-");
            code = Regex.Replace(code, "\\/", "_");
            code = Regex.Replace(code, "=+$", "");
            return code;
        }
    }
}
