using System.Collections.Generic;
using System.Threading.Tasks;

namespace Velaro.Messaging.Integrations.Facebook
{
    public interface IFacebookClient
    {
        Task<string> GetAsync(string endpoint, string accessToken, IDictionary<string, string> data = null);
        Task<string> PostAsync(string endpoint, string accessToken, object data);
        Task<string> DeleteAsync(string endpoint, string accessToken);
    }
}
