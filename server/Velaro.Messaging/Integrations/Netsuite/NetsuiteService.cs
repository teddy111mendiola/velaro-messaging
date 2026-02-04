// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using Microsoft.EntityFrameworkCore;
// using Velaro.Messaging.Data;
//
// namespace Velaro.Messaging.Integrations.Netsuite
// {
//     public interface INetsuiteService
//     {
//         public Task<NetsuiteResponse<List<NetsuiteProperty>>> GetFieldsAsync(NetsuiteToken netsuiteToken,
//             string recordType);
//
//         public Task<NetsuiteResponse<List<NetsuiteRoleResponse>>> GetRolesAsync(string email, string password);
//         public Task<NetsuiteResponse<NetsuiteToken>> RequestTokenAsync(NetsuiteTokenRequest tokenRequest, int userId);
//         public Task<NetsuiteToken> GetTokenForConfigurationAsync(int id, int userId, int siteId);
//     }
//     public class NetsuiteService : INetsuiteService
//     {
//         private readonly ApplicationDbContext _context;
//         private readonly INetsuiteWebClient _webClient;
//         public NetsuiteService(INetsuiteWebClient webClient, ApplicationDbContext context)
//         {
//             _webClient = webClient;
//             _context = context;
//         }
//         
//         public async Task<NetsuiteResponse<List<NetsuiteProperty>>> GetFieldsAsync(NetsuiteToken netsuiteToken, string recordType)
//         {
//             var result = new NetsuiteResponse<List<NetsuiteProperty>>();
//             var recordRequest = await _webClient.RetrieveNetsuiteRecordDefinition(netsuiteToken, recordType);
//             if (recordRequest.HasError)
//             {
//                 result.NetsuiteError = recordRequest.NetsuiteError;
//                 return result;
//             }
//             
//             var simpleProperties = GetSimpleProperties(recordRequest.Response);
//             result.Response =  InitializeProperties(simpleProperties);
//             return result;
//         }
//         
//         public async Task<NetsuiteResponse<List<NetsuiteRoleResponse>>> GetRolesAsync(string email, string password)
//         {
//             return await _webClient.GetRolesAsync(email, password);
//         }
//
//         public async Task<NetsuiteResponse<NetsuiteToken>> RequestTokenAsync(NetsuiteTokenRequest tokenRequest, int userId)
//         {
//             var request = await _webClient.RequestTokenAsync(tokenRequest);
//             if (request.HasError)
//             {
//                 return new NetsuiteResponse<NetsuiteToken>()
//                 {
//                     NetsuiteError = request.NetsuiteError
//                 };
//             }
//
//             var tokenResponse = request.Response;
//             tokenResponse.AccountId = tokenRequest.RoleInformation.NetsuiteAccount.InternalId;
//             var nsToken = new NetsuiteToken
//             {
//                 AccountId = tokenResponse.AccountId,
//                 AppName = tokenResponse.AppName,
//                 RoleId = tokenResponse.RoleId,
//                 TokenId = tokenResponse.TokenId,
//                 TokenSecret = tokenResponse.TokenSecret,
//                 TenantUserId = userId,
//                 AccountType = tokenRequest.RoleInformation.NetsuiteAccount.Type,
//                 RestDomain = tokenRequest.RoleInformation.NetsuiteDataCenterUrLs.RestDomain.ToString(),
//                 SystemDomain = tokenRequest.RoleInformation.NetsuiteDataCenterUrLs.SystemDomain.ToString(),
//                 WebservicesDomain = tokenRequest.RoleInformation.NetsuiteDataCenterUrLs.WebservicesDomain.ToString()
//             };
//             _context.NetsuiteTokens.Add(nsToken);
//             await _context.SaveChangesAsync();
//             return new NetsuiteResponse<NetsuiteToken>
//             {
//                 Response = nsToken
//             };
//         }
//
//         public async Task<NetsuiteToken> GetTokenForConfigurationAsync(int configurationId, int userId, int siteId)
//         {
//             var config = await _context.NetsuiteConfigurations.FirstAsync(x => x.Id == configurationId && x.TenantId == siteId);
//             var user = await _context.TenantUsers
//                 .Include(x => x.NetsuiteTokens)
//                 .FirstAsync(x => x.Id == userId);
//             return user.NetsuiteTokens.First(x => x.AccountId == config.AccountId);
//         }
//
//         private List<NetsuiteProperty> InitializeProperties(
//             List<KeyValuePair<string, NetsuitePropertyDefinition>> properties)
//         {
//             return properties.Select(x => new NetsuiteProperty
//             {
//                 Description = x.Value.Description,
//                 Format = x.Value.Format,
//                 Title = x.Value.Title,
//                 Type = x.Value.Type,
//                 FieldName = x.Key
//             }).ToList();
//
//         }
//
//         private List<KeyValuePair<string, NetsuitePropertyDefinition>> GetSimpleProperties(NetsuiteSchema recordDefinition)
//         {
//             var simpleProperties = new List<string> { NetsuiteInputTypes.String, NetsuiteInputTypes.Boolean };
//             return recordDefinition.Properties.Where(x => simpleProperties.Contains(x.Value.Type)).ToList();
//         }
//
//     }
// }