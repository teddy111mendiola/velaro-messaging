using Velaro.Messaging.Services;
using Xunit;

namespace Velaro.Messaging.Tests.Services
{
    public class RandomNameGeneratorTests
    {
        [Fact]
        public void GenerateShouldCreateName()
        {
            for (var i = 0; i < 1000; i++)
            {
                var name = RandomNameGenerator.Generate();
                Assert.Contains("-", name);
            }
        }
    }
}
