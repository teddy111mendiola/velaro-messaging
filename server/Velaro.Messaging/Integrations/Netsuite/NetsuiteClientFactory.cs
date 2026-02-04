// using System.Net.Http;
//
// namespace Velaro.Messaging.Integrations.Netsuite
// {
//     public interface INetsuiteWebClientFactory
//     {
//         INetsuiteWebClient CreateClient();
//     }
//
//     public class NetsuiteWebClientFactory : INetsuiteWebClientFactory
//     {
//         private readonly IHttpClientFactory _httpClientFactory;
//
//         public NetsuiteWebClientFactory(IHttpClientFactory httpClientFactory)
//         {
//             _httpClientFactory = httpClientFactory;
//         }
//
//         public INetsuiteWebClient CreateClient()
//         {
//             return new NetsuiteWebClient(_httpClientFactory);
//         }
//     }
// }
