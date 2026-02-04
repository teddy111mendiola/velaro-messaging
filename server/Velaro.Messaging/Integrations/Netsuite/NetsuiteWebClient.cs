// using System;
// using System.Collections.Generic;
// using System.Net.Http;
// using System.Net.Http.Headers;
// using System.Threading.Tasks;
// using System.Web;
// using Newtonsoft.Json;
// using Velaro.Messaging.Data;
//
// namespace Velaro.Messaging.Integrations.Netsuite
// {
//     public interface INetsuiteWebClient
//     {
//         public Task<NetsuiteResponse<List<NetsuiteRoleResponse>>> GetRolesAsync(string email, string password);
//
//         public Task<NetsuiteResponse<NetsuiteSchema>> RetrieveNetsuiteRecordDefinition(
//             NetsuiteToken netsuiteToken, string recordType);
//
//         public Task<NetsuiteResponse<NetsuiteTokenResponse>> RequestTokenAsync(
//             NetsuiteTokenRequest netsuiteTokenRequest);
//
//     }
//     public class NetsuiteWebClient: INetsuiteWebClient
//     {
//         private readonly Dictionary<string, string> _oauthParams = new();
//         private static readonly Uri RolesUri = new("https://rest.netsuite.com/rest/roles");
//         private string _oauthTokenSecret = "";
//
//         private readonly IHttpClientFactory _httpClientFactory;
//
//         public NetsuiteWebClient(IHttpClientFactory httpClientFactory)
//         {
//             _httpClientFactory = httpClientFactory;
//         }
//
//         public async Task<NetsuiteResponse<List<NetsuiteRoleResponse>>> GetRolesAsync(string email, string password)
//         {
//             var client = _httpClientFactory.CreateClient();
//             client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("NLAuth",
//                 $"nlauth_email={HttpUtility.UrlEncode(email)},nlauth_signature={HttpUtility.UrlEncode(password)}");
//             var response = await client.GetAsync(RolesUri);
//             return await CreateResultFromResponseAsync<List<NetsuiteRoleResponse>>(response);
//         }
//
//         public async Task<NetsuiteResponse<NetsuiteSchema>> RetrieveNetsuiteRecordDefinition(
//             NetsuiteToken netsuiteToken, string recordType)
//         {
//             var client = _httpClientFactory.CreateClient();
//             var url = $"{netsuiteToken.WebservicesDomain}services/rest/record/v1/metadata-catalog/{recordType}";
//             var auth =  .Generate(url, netsuiteToken.TokenSecret, netsuiteToken.TokenId,
//                 netsuiteToken.AccountId, "GET");
//             client.DefaultRequestHeaders.Authorization = AuthenticationHeaderValue.Parse(auth);
//             client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/schema+json"));
//             var response = await client.GetAsync(url);
//             return await CreateResultFromResponseAsync<NetsuiteSchema>(response);
//         }
//
//         public async Task<NetsuiteResponse<NetsuiteTokenResponse>> RequestTokenAsync(
//             NetsuiteTokenRequest netsuiteTokenRequest)
//         {
//             throw new NotImplementedException();
//
//             // var auth = $@"nlauth_email={HttpUtility.UrlEncode(netsuiteTokenRequest.Email)},
//             //         nlauth_signature={HttpUtility.UrlEncode(netsuiteTokenRequest.Password)},
//             //         nlauth_role={HttpUtility.UrlEncode(netsuiteTokenRequest.RoleInformation.NetsuiteRole.InternalId.ToString())},
//             //         nlauth_account={HttpUtility.UrlEncode(netsuiteTokenRequest.RoleInformation.NetsuiteAccount.InternalId)},
//             //         nlauth_otp={HttpUtility.UrlEncode(netsuiteTokenRequest.Otp)}";
//             // var client = _httpClientFactory.CreateClient();
//             // client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("NLAuth", auth);
//             // var response = await client.GetAsync(
//             //     $"{netsuiteTokenRequest.RoleInformation.NetsuiteDataCenterUrLs.RestDomain}rest/issuetoken?consumerKey={AppSettings.NetsuiteConsumerKey}");
//             //
//             // return await CreateResultFromResponseAsync<NetsuiteTokenResponse>(response);
//         }
//         
//         private static async Task<NetsuiteResponse<T>> CreateResultFromResponseAsync<T>(HttpResponseMessage response)
//         {
//             var content = await response.Content.ReadAsStringAsync();
//             var result = new NetsuiteResponse<T>();
//             if (response.IsSuccessStatusCode == false)
//             {
//                 try
//                 {
//                     var error = JsonConvert.DeserializeObject<NetsuiteError>(content);
//                     result.NetsuiteError = error;
//                 }
//                 catch (Exception ex)
//                 {
//                     result.NetsuiteError = new NetsuiteError
//                     {
//                         Message = "Unknown Error"
//                     };
//                 }
//             }
//             else
//             {
//                 try
//                 {
//                     result.Response = JsonConvert.DeserializeObject<T>(content);
//                 }
//                 catch (Exception ex)
//                 {
//                     result.NetsuiteError = new NetsuiteError
//                     {
//                         Message = "Unknown Error"
//                     };
//                 }
//             }
//
//             return result;
//         }
//
//     }
// }