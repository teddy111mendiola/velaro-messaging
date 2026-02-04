using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Velaro.Messaging.Tests.Helpers
{
    public class StubHelper
    {
        public static async Task<string> LoadAsync(string fileName)
        {
            var resourceStream = typeof(StubHelper).Assembly.GetManifestResourceStream($"Velaro.Messaging.Tests.Stubs.{fileName}");
            using var reader = new StreamReader(resourceStream!, Encoding.UTF8);
            return await reader.ReadToEndAsync();
        }
    }
}
