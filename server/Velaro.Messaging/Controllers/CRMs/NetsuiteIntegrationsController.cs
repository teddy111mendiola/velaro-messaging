using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Integrations.Netsuite;
using Velaro.Messaging.Services.CRM.NetSuite;

namespace Velaro.Messaging.Controllers.CRMs
{
    public class NetsuiteIntegrationsController(INetSuiteApi netSuiteApi, MessagingContext context,
        INetSuiteWorkflowService netSuiteWorkflowService, INetSuiteUtils netSuiteUtils)
        : ClientControllerBase
    {
        [HttpGet("NetSuite/Integrations/")]
        public async Task<IActionResult> GetAsync()
        {
            var integrations = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Select(x => new
                {
                    x.Id,
                    x.Company,
                    x.DisplayName,
                    x.Token,
                    x.TokenSecret,
                    x.RestletUrl,
                    x.CreatedAt,
                })
                .ToListAsync();

            return Ok(integrations);
        }

        [HttpGet("NetSuite/Integrations/{id}")]
        public async Task<IActionResult> GetNetsuiteConfigAsync(int Id)
        {
            var integrations = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == Id)
                .Select(x => new
                {
                    x.Id,
                    x.Company,
                    x.DisplayName,
                    x.Token,
                    x.TokenSecret,
                    x.RestletUrl,
                    x.CreatedAt,
                })
                .ToListAsync();

            return Ok(integrations);
        }

        /// <summary>
        /// Encrypts a raw token value for manual database insertion.
        /// Usage: GET /NetSuite/Integrations/Encrypt?value=your-raw-token
        /// </summary>
        [AllowAnonymous]
        [HttpGet("NetSuite/Integrations/Encrypt")]
        public IActionResult EncryptToken([FromQuery] string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return BadRequest("Value is required");
            }
            var encrypted = Services.EncryptionService.Encrypt(value);
            return Ok(new { original = value, encrypted = encrypted });
        }

        /// <summary>
        /// Updates Token and TokenSecret for an existing NetSuite config.
        /// </summary>
        [HttpPut("NetSuite/Integrations/{id}/UpdateTokens")]
        public async Task<IActionResult> UpdateTokensAsync(int id, [FromBody] UpdateTokensRequest request)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                return NotFound("NetSuite config not found");
            }

            config.Token = request.Token;
            config.TokenSecret = request.TokenSecret;
            config.UpdatedBy = request.UpdatedBy ?? "api";
            config.UpdatedAt = DateTimeOffset.UtcNow;

            await context.SaveChangesAsync();

            return Ok(new { message = "Tokens updated successfully", id = config.Id });
        }

        [HttpGet("Netsuite/Integrations/GetTokens")]
        public async Task<IActionResult> GetTokensAsync()
        {
            throw new NotImplementedException();

            // var user = await _context.TenantUsers
            //     .Include(x => x.NetsuiteTokens)
            //     .SingleAsync(x => x.Id == UserId);
            //
            //
            // return Ok(user.NetsuiteTokens.Select(x => new NetsuiteTokenViewModel(x)));
        }

        [HttpGet("Netsuite/Integrations/GetFields")]
        public async Task<IActionResult> GetFieldsAsync(int Id, string recordType)
        {
            throw new NotImplementedException();
            // var token = await _netsuiteService.GetTokenForConfigurationAsync(Id, UserId, TenantId);
            // var fieldsRequest = await _netsuiteService.GetFieldsAsync(token, recordType);
            // return CreateResponse(fieldsRequest);
        }

        private IActionResult CreateResponse<T>(NetsuiteResponse<T> request)
        {
            if (request.HasError)
            {
                return BadRequest(request.NetsuiteError.Message);
            }

            return Ok(request.Response);
        }


        [HttpPost("Netsuite/Integrations/GetRoles")]
        public async Task<IActionResult> GetRolesAsync(NetsuiteRolesRequest model)
        {
            throw new NotImplementedException();
            // var rolesRequest = await _netsuiteService.GetRolesAsync(model.Email, model.Password);
            // return CreateResponse(rolesRequest);
        }

        [HttpPost("Netsuite/Integrations/RequestToken")]
        public async Task<IActionResult> RequestTokenAsync(NetsuiteTokenRequest tokenRequest)
        {
            throw new NotImplementedException();
            // var response =  await _netsuiteService.RequestTokenAsync(tokenRequest, UserId);
            // return CreateResponse(response);
        }

        [HttpPost("Netsuite/Integrations")]
        public async Task<IActionResult> PostAsync(NetsuiteConfigurationViewModel model)
        {
            throw new NotImplementedException();

            // var integration = new NetsuiteConfiguration
            // {
            //     Enabled = model.Enabled,
            //     TenantId = TenantId,
            //     AccountId = model.AccountId,
            //     NickName = model.NickName
            // };
            //
            // await _context.NetsuiteConfigurations.AddAsync(integration);
            // await _context.SaveChangesAsync();
            //
            // return Ok(new NetsuiteConfigurationViewModel(integration));
        }

        [HttpPost("Netsuite/Integrations/SaveRecord")]
        public async Task<IActionResult> PostAsync([FromBody] NetsuiteContactViewModel viewModel)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            var searchResult = await netSuiteApi.CreateCustomerAsync(config, viewModel.name, viewModel.subsidiary);
            return Ok(searchResult);
        }

        [HttpGet("Netsuite/Integrations/GetRecord")]
        public async Task<IActionResult> GetRecord(int id)
        {
            throw new NotImplementedException();

            // var record = _context.NetsuiteRecords.Include(x => x.NetsuiteConfiguration).Include(x => x.Fields)
            //     .FirstOrDefault(x => x.Id == id && x.NetsuiteConfiguration.TenantId == TenantId);
            //
            // if (record == null)
            // {
            //     return NotFound();
            // }
            //
            // return Ok(NetsuiteRecordMapper.MapToViewModel(record));
        }

        [HttpDelete("Netsuite/Integrations/{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {

            var integration = await context.NetSuiteConfigs
                 .Where(x => x.SiteId == SiteId)
                 .FirstOrDefaultAsync(x => x.Id == id);

            if (integration == null)
            {
                return NoContent();
            }

            context.NetSuiteConfigs.Remove(integration);
            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("Netsuite/Integrations/DeleteRecord/{id}")]
        public async Task<IActionResult> DeleteRecordAsync(int id)
        {
            throw new NotImplementedException();

            // var record = await _context.NetsuiteRecords
            //     .Where(x => x.NetsuiteConfiguration.TenantId == TenantId)
            //     .FirstOrDefaultAsync(x => x.Id == id);
            //
            // if (record == null)
            // {
            //     return NoContent();
            // }
            //
            // _context.NetsuiteRecords.Remove(record);
            // await _context.SaveChangesAsync();
            //
            // return NoContent();
        }

        [HttpPost("Netsuite/Integrations/GetSubsidiaryList")]
        public async Task<IActionResult> GetSubsidiaryListAsync()
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            var searchResult = await netSuiteApi.GetSubsidiaryListAsync(config);
            return Ok(searchResult);
        }

        [HttpGet("Netsuite/Integrations/GetMetadata/{recordType}")]
        public async Task<IActionResult> GetMetadataAsync(string recordType)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            var searchResult = await netSuiteApi.GetMetadataAsync(config, recordType);
            return Ok(searchResult);
        }

        [HttpPost ("Netsuite/Integrations/RelayToRestlet/{id:int}")]
        public async Task<object> Relay([FromBody] NetsuiteRestlet body, int id)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            var searchResult = await netSuiteApi.RelayAsync(config, body.RelayType, body.RecordType, body.Fields);
            return Ok(searchResult);
        }

        [HttpGet("NetSuite/Integrations/Mapping/{recordType}/{id}")]
        public async Task<IActionResult> GetMapping(string recordType, int id)
        {
            var mappings = await context.NetSuiteMappings
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.NetSuiteConfigId == id)
                .Where(x => x.RecordType == recordType)
                .ToListAsync();

            return Ok(mappings);
        }

        [HttpGet("NetSuite/Integrations/Mapping/{id}")]
        public async Task<IActionResult> GetMappingCount(int id)
        {
            var mappings = await context.NetSuiteMappings
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.NetSuiteConfigId == id)
                .ToListAsync();

            return Ok(mappings.Count);
        }

        [HttpGet("NetSuite/Integrations/Mapping")]
        public async Task<IActionResult> GetMappingsLastID()
        {
            var id = await context.NetSuiteMappings
                .Where(x => x.SiteId == SiteId)
                .OrderByDescending(x => x.Id)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();

            return Ok(id);
        }

        [HttpPost ("Netsuite/Integrations/Mapping/{id}")]
        public async Task<object> Map([FromBody] NetsuiteMappingViewModel body, int id)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            var mappedFields = new List<NetSuiteMapping>();
            foreach (var map in body.Mappings)
            {
                // Check if the record already exists
                var existingMap = await context.NetSuiteMappings
                    .Where(x => x.SiteId == SiteId)
                    .FirstOrDefaultAsync(x => x.Id == map.Id);
                if (existingMap != null) // Record exists, update the row
                {
                    existingMap.SiteId = config.SiteId;
                    existingMap.NetSuiteConfigId = config.Id;
                    existingMap.NetSuiteField = map.NetSuiteField;
                    existingMap.Label = map.Label;
                    existingMap.LinkedTo = map.LinkedTo;
                    existingMap.Create = map.Create;
                    existingMap.UsedForSearching = map.UsedForSearching;
                    existingMap.ShowWhenSelected = map.ShowWhenSelected;
                    existingMap.ShowInSearch = map.ShowInSearch;
                    existingMap.Control = map.Control;
                    existingMap.DefaultValue = map.DefaultValue;
                    existingMap.RecordType = map.RecordType;
                    context.NetSuiteMappings.Update(existingMap);
                } else { // Record does not exist, add new row
                    var mappedField = new NetSuiteMapping
                    {
                        SiteId = config.SiteId,
                        NetSuiteConfigId = config.Id,
                        NetSuiteField = map.NetSuiteField,
                        Label = map.Label,
                        LinkedTo = map.LinkedTo,
                        Create = map.Create,
                        UsedForSearching = map.UsedForSearching,
                        ShowWhenSelected = map.ShowWhenSelected,
                        ShowInSearch = map.ShowInSearch,
                        Control = map.Control,
                        DefaultValue = map.DefaultValue,
                        RecordType = map.RecordType
                    };
                    await context.NetSuiteMappings.AddAsync(mappedField);
                }
            }

            await context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("Netsuite/Integrations/Mapping/{id}")]
        public async Task<IActionResult> DeleteMappingAsync(int id)
        {
            var mapping = await context.NetSuiteMappings
                .Where(x => x.SiteId == SiteId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (mapping == null)
            {
                return NoContent();
            }

            context.NetSuiteMappings.Remove(mapping);
            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete("Netsuite/Integrations/Mapping/DeleteRecord/{recordType}")]
        public async Task<IActionResult> DeleteMappingByRecordTypeAsync(string recordType)
        {
            var mappings = await context.NetSuiteMappings
        .Where(x => x.SiteId == SiteId && x.RecordType == recordType)
        .ToListAsync();

            if (mappings == null)
            {
                return NoContent();
            }

            context.NetSuiteMappings.RemoveRange(mappings);
            await context.SaveChangesAsync();

            return Ok();
        }

        [HttpPost("Netsuite/Integrations/FileUpload/Upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadFileAsync([FromForm] FileUploadRequest request)
        {
            if (request.File == null || request.File.Length == 0)
            {
                return BadRequest("File is missing.");
            }

            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == 4)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                return BadRequest("NetSuite config missing");
            }

           // dynamic result = await netSuiteApi.ExecuteFileUploadRestAsync(config, request.File, request.FolderId);
            dynamic result = await netSuiteApi.RelayAsync(config, "uploadFile", new List<string> { "customer" }, null, file: request.File);
            return Ok(new { message = "File uploaded successfully!" });
        }

        [HttpPost("Netsuite/Integrations/AddUpdateRecord")]
        public async Task<IActionResult> AddUpdateRecordAsync([FromBody] dynamic data, int configId, string recordType)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == configId)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("NetSuite config missing");
            }

            var result = await netSuiteWorkflowService.NetSuiteAddRecordFromMessaging(config, data, recordType);
            return Ok(result);
        }


        [HttpPost("Netsuite/Integrations/GetFields/{id:int}")]
        public async Task<object> GetFieldsAsync([FromBody] RecordTypeRequest request, int id)
        {
            var config = await context.NetSuiteConfigs
                .Where(x => x.SiteId == SiteId)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            if (config == null)
            {
                throw new Exception("Accela config missing");
            }

            var fields = netSuiteUtils.GetFields(request.MetadataType);
            return Ok(fields);
        }
    }

    public class NetsuiteRecordViewModel
    {
        public int Id { get; set; }
        public string NickName { get; set; }
        public string RecordType { get; set; }
        public List<NetsuiteFieldViewModel> Fields { get; set; }

        public int NetsuiteConfigurationId { get; set; }
    }

    public class NetsuiteContactViewModel
    {
        public int id { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string name { get; set; }
        public string picture { get; set; }
        public string lastActivity { get; set; }
        public string subsidiary { get; set; }

        public int NetsuiteConfigurationId { get; set; }
    }

    public class NetsuiteFieldViewModel
    {
        public int Id { get; set; }
        public string FieldName { get; set; }
        public bool Editable { get; set; }
        public DefaultValueViewModel DefaultValue { get; set; }
        public int NetsuiteRecordId { get; set; }
        public string ParentFieldName { get; set; }
    }

    public class DefaultValueViewModel
    {
        public int NetsuiteFieldId { get; set; }
        public string Constant { get; set; }
        public List<DefaultLinkViewModel> Links { get; set; }
    }

    public class DefaultLinkViewModel
    {
        public string ObjectReference { get; set; }
        public string Key { get; set; }
    }

    public class NetsuiteRolesRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class NetsuiteRestlet
    {
        public string RelayType { get; set; }
        public List<string> RecordType { get; set; }
        public List<Object> Fields { get; set; }
    }

    public class NetsuiteMappingViewModel
    {
        public List<NetSuiteMapping> Mappings { get; set; }
    }

    // public class NetsuiteTokenViewModel
    // {
    //     public NetsuiteTokenViewModel(NetsuiteToken token)
    //     {
    //         RoleId = token.RoleId;
    //         AccountId = token.AccountId;
    //     }
    //
    //     public int RoleId { get; set; }
    //     public string AccountId { get; set; }
    // }

    public class NetsuiteConfigurationViewModel
    {
        // public NetsuiteConfigurationViewModel(NetsuiteConfiguration integration)
        // {
        //     Id = integration.Id;
        //     Enabled = integration.Enabled;
        //     NickName = integration.NickName;
        //     AccountId = integration.AccountId;
        // }
        //
        // public NetsuiteConfigurationViewModel()
        // {
        // }
        //
        // public int Id { get; set; }
        // public bool Enabled { get; set; }
        // public string NickName { get; set; }
        // public string AccountId { get; set; }
    }
    public class FileUploadRequest
    {
        [FromForm]
        public IFormFile File { get; set; }

        [FromForm]
        public int ConfigId { get; set; }

        [FromForm]
        public int FolderId { get; set; } = 1;
    }

    public class RecordTypeRequest
    {
        public string MetadataType { get; set; }
    }

    public class UpdateTokensRequest
    {
        public string Token { get; set; }
        public string TokenSecret { get; set; }
        public string UpdatedBy { get; set; }
    }
}