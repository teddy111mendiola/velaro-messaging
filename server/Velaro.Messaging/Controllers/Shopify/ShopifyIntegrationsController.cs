using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Velaro.Messaging.Controllers.Shopify
{
    public class ShopifyIntegrationsController(MessagingContext context) : ClientControllerBase
    {
        [HttpGet("Shopify/Integrations")]
        public async Task<IActionResult> GetAsync()
        {
            var integrations = await context.ShopifyConfigs
                .Select(x => new
                {
                    x.Id,
                    x.StoreName,
                    x.Domain,
                    x.TeamId,
                    x.CreatedAt,
                    x.UpdatedAt
                })
                .ToListAsync();

            return Ok(integrations);
        }

        [HttpGet("Shopify/Integrations/{id}")]
        public async Task<IActionResult> GetShopifyConfigAsync(int id)
        {
            var config = await context.ShopifyConfigs
                .Where(x => x.Id == id)
                .Select(x => new
                {
                    x.Id,
                    x.StoreName,
                    x.AppClientID,
                    x.AppSecret,
                    x.Domain,
                    x.TeamId,
                    x.CreatedAt,
                    x.UpdatedAt
                })
                .FirstOrDefaultAsync();

            if (config == null)
                return NotFound(new { message = "Configuration not found." });

            return Ok(config);
        }

        [HttpDelete("Shopify/Integrations/{id}")]
        public async Task<IActionResult> DeleteShopifyConfigAsync(int id)
        {
            var config = await context.ShopifyConfigs.FirstOrDefaultAsync(x => x.Id == id);

            if (config == null)
            {
                return NotFound(new { message = "Configuration not found." });
            }

            context.ShopifyConfigs.Remove(config);
            await context.SaveChangesAsync();

            return Ok(new { message = "Configuration deleted successfully." });
        }

    }
}
