// using System;
// using System.Collections.Generic;
// using System.Net.Http;
// using System.Threading.Tasks;
// using Newtonsoft.Json.Linq;
// using Velaro.Messaging.Data;
// using Velaro.Messaging.Data.Context;
// using Velaro.Messaging.Services;
// using Xunit;
//
// namespace Velaro.Messaging.Tests.Services
// {
//     public class NetSuiteApiTests
//     {
//         private readonly NetSuiteConfig _config;
//         private readonly MessagingContext _context;
//         private readonly int _siteId = 1;
//         private readonly INetSuiteUtils _netSuiteUtils;
//
//         public NetSuiteApiTests(MessagingContext context, INetSuiteUtils netSuiteUtils)
//         {
//             _config = new NetSuiteConfig
//             {
//                 Company = Environment.GetEnvironmentVariable("NETSUITE_COMPANY"),
//                 Token = Environment.GetEnvironmentVariable("NETSUITE_TOKEN"),
//                 TokenSecret = Environment.GetEnvironmentVariable("NETSUITE_TOKEN_SECRET"),
//                 RestletUrl = "https://tstdrv923779.restlets.api.netsuite.com/app/site/hosting/restlet.nl?script=154&deploy=1"
//             };
//             _context = context;
//             _netSuiteUtils = netSuiteUtils;
//         }
//
//         [NetSuiteFact]
//         public async Task Search()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             var result = await service.SearchAsync(_config);
//         }
//
//         /*[NetSuiteFact]
//         public async Task CreateCustomer()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient);
//             var result = await service.CreateCustomerAsync(_config, "Unit Test", "17");
//         }
//
//         [NetSuiteFact]
//         public async Task GetSubsidiaries()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient);
//             var result = await service.GetSubsidiariesAsync(_config);
//         }*/
//
//         [NetSuiteFact]
//         public async Task UploadTranscript()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             await service.UploadTranscriptAsync(_config);
//         }
//         
//         [NetSuiteFact]
//         public async Task TestConnection()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             await service.GetCustomerListAsync(_config);
//         }
//         
//         [NetSuiteFact]
//         public async Task GetCustomer()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             await service.GetCustomerAsync(_config, "My Company 2");
//         }
//         
//         [NetSuiteFact]
//         public async Task CRUDCustomer()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             var createResult = await service.CreateCustomerAsync(_config, "Unit Test1", "17");
//             var getResult = await service.GetCustomerAsync(_config, "Unit Test");
//             var json = JObject.Parse(getResult.ToString())["items"];
//             var custId = json.First.SelectToken("id");
//             await service.DeleteCustomerAsync(_config, custId.ToString());
//             Console.WriteLine(getResult);
//         }
//
//         [NetSuiteFact]
//         public async Task SetCustomerTranscriptURL()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             await service.SetCustomerTranscriptURLAsync(_config, "38156","https://localhost:9001/dashboard/1/1");
//         }
//         
//         [NetSuiteFact]
//         public async Task SetCustomerTranscript()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             await service.SetCustomerTranscriptAsync(_config, "38156","Customer\nHello, I need help with buying hats\n\nAgent\nGreat, How can I help you?\n\nCustomer\nDo you have any nice hats?\n\nAgent\nYes we do!\n");
//         }
//         
//         [NetSuiteFact]
//         public async Task GetSubsidiaryList()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             await service.GetSubsidiaryListAsync(_config);
//         }
//         
//         [NetSuiteFact]
//         public async Task CreateCustomerRestletTest()
//         {
//             var httpClient = new HttpClient();
//             var service = new NetSuiteApi(httpClient, _context, _netSuiteUtils);
//             var fields = new List<object>();
//             fields.Add(new { name = "companyname", value = "Restlet Test12" });
//             fields.Add(new { name = "firstname", value = "Restlet12" });
//             fields.Add(new { name = "email", value = "restlet12@example.com" });
//             fields.Add(new { name = "subsidiary", value = "17" });
//             var recordTypes = new List<string>();
//             recordTypes.Add("customer");
//             await service.RelayAsync(_config, "create", recordTypes, fields);
//         }
//     }
//
//     public sealed class NetSuiteFact : FactAttribute
//     {
//         public NetSuiteFact()
//         {
//             var hasVars = Environment.GetEnvironmentVariable("NETSUITE_COMPANY") != null &&
//                           Environment.GetEnvironmentVariable("NETSUITE_TOKEN") != null &&
//                           Environment.GetEnvironmentVariable("NETSUITE_TOKEN_SECRET") != null;
//
//             if (!hasVars)
//             {
//                 Skip = "NetSuite Environment variables not set";
//             }
//         }
//     }
// }