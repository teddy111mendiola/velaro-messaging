using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;

namespace Velaro.Messaging.Services
{
    public interface ITwitterRequestTokenService
    {
        Task PersistTokenAsync(int userId, string token);
        Task<bool> VerifyTokenAsync(int userId, string token);
    }

    public class TwitterRequestTokenService(MessagingContext context) : ITwitterRequestTokenService
    {
        public async Task PersistTokenAsync(int userId, string token)
        {
            await CleanupAsync();

            var requestToken = new TwitterRequestToken
            {
                UserId = userId,
                Token = token
            };

            await context.TwitterRequestTokens.AddAsync(requestToken);
            await context.SaveChangesAsync();
        }

        public async Task<bool> VerifyTokenAsync(int userId, string token)
        {
            var requestToken = await context.TwitterRequestTokens
                .Where(x => x.UserId == userId)
                .FirstOrDefaultAsync(x => x.Token == token);

            if (requestToken == null)
            {
                return false;
            }

            context.TwitterRequestTokens.Remove(requestToken);
            await context.SaveChangesAsync();

            return true;
        }

        private async Task CleanupAsync()
        {
            var tokens = await context.TwitterRequestTokens
                .Where(x => x.CreatedAt < DateTimeOffset.UtcNow.AddDays(-1))
                .ToListAsync();

            context.TwitterRequestTokens.RemoveRange(tokens);
            await context.SaveChangesAsync();
        }
    }
}
