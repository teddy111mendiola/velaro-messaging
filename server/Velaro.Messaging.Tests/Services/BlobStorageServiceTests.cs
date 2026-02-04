using System.IO;
using System.Text;
using System.Threading.Tasks;
using Velaro.Messaging.Services;
using Xunit;
using Xunit.Abstractions;

namespace Velaro.Messaging.Tests.Services
{
    public class BlobStorageServiceTests(ITestOutputHelper testOutputHelper)
    {
        [Fact]
        public async Task UploadPublicAsync()
        {
            var storage = new BlobStorageService();
            var stream = new MemoryStream(Encoding.UTF8.GetBytes("Hello World"));
            var uri = await storage.UploadPublicAsync("tenant/1/foo.txt", stream);
            testOutputHelper.WriteLine(uri.ToString());
        }

        [Fact]
        public async Task UploadPrivateAsync()
        {
            var storage = new BlobStorageService();
            var stream = new MemoryStream(Encoding.UTF8.GetBytes("Hello World"));
            var uri = await storage.UploadPrivateAsync("tenant/1/foo.txt", stream);
            testOutputHelper.WriteLine(uri.ToString());
        }
    }
}
