using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services.CRM.Accela;
using Velaro.Messaging.Data.Context;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.Controllers.Accela
{
    public class AccelaCivicIntegrationsController(MessagingContext context, IAccelaUtils accelaUtils) : ClientControllerBase
    {
        [HttpGet("Accela/Integrations/")]
        public async Task<IActionResult> GetAsync()
        {
            var integrations = await context.AccelaCivicConfigs
                .Select(x => new
                {
                    x.Id,
                    x.EmailAddress,
                    x.AgencyName,
                    x.ClientId,
                    x.ClientSecret,
                    x.CreatedAt,
                    x.AccessToken,
                    x.RefreshToken,
                    x.TokenExpireAt,
                    x.RefreshTokenExpireAt,
                    x.AccelaBaseUrl,
                    x.Scope,
                    x.TeamId
                })
                .ToListAsync();

            return Ok(integrations);
        }

        [HttpGet("Accela/Integrations/{id}")]
        public async Task<IActionResult> GetAcceConfigAsync(int Id)
        {
            var integrations = await context.AccelaCivicConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == Id)
                .Select(x => new
                {
                    x.Id,
                    x.EmailAddress,
                    x.AgencyName,
                    x.ClientId,
                    x.ClientSecret,
                    x.CreatedAt,
                    x.AccessToken,
                    x.RefreshToken,
                    x.TokenExpireAt,
                    x.RefreshTokenExpireAt,
                    x.AccelaBaseUrl,
                    x.Scope,
                    x.TeamId
                })
                .ToListAsync();

            return Ok(integrations);
        }

        [HttpDelete("Accela/Integrations/{id}")]
        public async Task<IActionResult> DeleteAccelaConfigAsync(int id)
        {
            var config = await context.AccelaCivicConfigs
                .FirstOrDefaultAsync(x => x.Id == id && x.SiteId == SiteId);

            if (config == null)
            {
                return NotFound(new { message = "Configuration not found." });
            }

            context.AccelaCivicConfigs.Remove(config);
            await context.SaveChangesAsync();

            return Ok(new { message = "Configuration deleted successfully." });
        }

        [HttpDelete("Accela/Integrations/Mapping/{id}")]
        public async Task<IActionResult> DeleteMappingAsync(int id)
        {
            var mapping = await context.AccelaMappings
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (mapping == null)
            {
                return NoContent();
            }

            context.AccelaMappings.Remove(mapping);
            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("Accela/Integrations/Mapping/DeleteRecord/{scopeType}")]
        public async Task<IActionResult> DeleteMappingByRecordTypeAsync(string scopeType)
        {
            var mappings = await context.AccelaMappings
                .Where(x => x.SiteId == SiteId && x.ScopeType == scopeType)
                .ToListAsync();

            if (mappings == null)
            {
                return NoContent();
            }

            context.AccelaMappings.RemoveRange(mappings);
            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("Accela/Integrations/GetAccelaFields/{id:int}")]
        public async Task<object> GetAccelaFieldsAsync([FromBody] string scopeType, int id)
        {
            var config = await context.AccelaCivicConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("Accela config missing");
            }

            var fields = accelaUtils.GetAccelaFields(scopeType);
            return Ok(fields);
        }

        [HttpGet("Accela/Integrations/Mapping")]
        public async Task<IActionResult> GetMappingsLastID()
        {
            var id = await context.AccelaMappings
                .Where(x => x.SiteId == SiteId)
                .OrderByDescending(x => x.Id)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            return Ok(id);
        }

        [HttpGet("Accela/Integrations/Mapping/{scopeType}/{id}")]
        public async Task<IActionResult> GetMapping(string scopeType, int id)
        {
            var mappings = await context.AccelaMappings
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.AccelaConfigId == id)
                .Where(x => x.ScopeType == scopeType)
                .ToListAsync();

            return Ok(mappings);
        }

        [HttpPost("Accela/Integrations/Mapping/{id}")]
        public async Task<object> Map([FromBody] AccelaMappingViewModel body, int id)
        {
            var config = await context.AccelaCivicConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("Accela config missing");
            }

            var mappedFields = new List<AccelaMapping>();
            foreach (var map in body.Mappings)
            {
                var existingMap = await context.AccelaMappings
                    .Where(x => x.SiteId == SiteId)
                    .FirstOrDefaultAsync(x => x.Id == map.Id);
                if (existingMap != null)
                {
                    existingMap.SiteId = config.SiteId;
                    existingMap.AccelaConfigId = config.Id;
                    existingMap.AccelaField = map.AccelaField;
                    existingMap.Create = map.Create;
                    existingMap.UsedForSearching = map.UsedForSearching;
                    existingMap.ShowWhenSelected = map.ShowWhenSelected;
                    existingMap.ShowInSearch = map.ShowInSearch;
                    existingMap.DefaultValue = map.DefaultValue;
                    existingMap.UpdatedAt = DateTimeOffset.Now;
                    existingMap.UpdatedBy = User.Identity?.Name;
                    context.AccelaMappings.Update(existingMap);
                }
                else
                {
                    var mappedField = new AccelaMapping
                    {
                        SiteId = config.SiteId,
                        AccelaConfigId = config.Id,
                        AccelaField = map.AccelaField,
                        Create = map.Create,
                        UsedForSearching = map.UsedForSearching,
                        ShowWhenSelected = map.ShowWhenSelected,
                        ShowInSearch = map.ShowInSearch,
                        DefaultValue = map.DefaultValue,
                        ScopeType = map.ScopeType
                    };
                    await context.AccelaMappings.AddAsync(mappedField);
                }
            }

            await context.SaveChangesAsync();
            return Ok();
        }

    }

    public class AccelaMappingViewModel
    {
        public List<AccelaMapping> Mappings { get; set; }
    }
}
