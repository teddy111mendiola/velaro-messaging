using System;
using System.Threading.Tasks;
using Velaro.Messaging.Data;
using Velaro.Messaging.Services;
using Xunit;

namespace Velaro.Messaging.Tests
{
    public class TranscriptTests
    {

        public TranscriptTests()
        {
        }

        [Fact]
        public async Task InsertTranscript()
        {
            var transcript = new Transcript
            {
                Id = Guid.NewGuid().ToString(),
                Topic = "Test"
            };

            var service = new TranscriptService();
            await service.CreateAsync(transcript);
        }
    }
}
