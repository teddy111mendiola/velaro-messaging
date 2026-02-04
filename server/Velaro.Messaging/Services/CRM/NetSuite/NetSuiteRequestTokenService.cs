using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services.CRM.NetSuite
{
    public interface INetSuiteRequestTokenService
    {
        Task PersistTokenSecretAsync(int userId, string tokenSecret);
        Task<string> GetTokenSecretAsync(int userId);
    }

    public class NetSuiteRequestTokenService(MessagingContext context) : INetSuiteRequestTokenService
    {
        public async Task PersistTokenSecretAsync(int userId, string tokenSecret)
        {
            await CleanupAsync();

            var requestToken = new NetSuiteRequestToken
            {
                UserId = userId,
                TokenSecret = tokenSecret
            };

            await context.NetSuiteRequestTokens.AddAsync(requestToken);
            await context.SaveChangesAsync();
        }

        public async Task<string> GetTokenSecretAsync(int userId)
        {
            var requestToken = await context.NetSuiteRequestTokens
                .Where(x => x.UserId == userId)
                .OrderByDescending(x=>x.Id)
                .FirstOrDefaultAsync();

            if (requestToken == null)
            {
                return null;
            }

            context.NetSuiteRequestTokens.Remove(requestToken);
            await context.SaveChangesAsync();

            return requestToken.TokenSecret;
        }

        private async Task CleanupAsync()
        {
            var tokens = await context.NetSuiteRequestTokens
                .Where(x => x.CreatedAt < DateTimeOffset.UtcNow.AddDays(-1))
                .ToListAsync();

            context.NetSuiteRequestTokens.RemoveRange(tokens);
            await context.SaveChangesAsync();
        }
    }
}
