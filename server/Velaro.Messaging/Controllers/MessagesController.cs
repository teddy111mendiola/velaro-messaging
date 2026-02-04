using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Integrations.Common;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    public class MessagesController(
        IMessageSender messageSender,
        BlobStorageService blobStorageService,
        IVirusScanner virusScanner,
        IMessageScrubberService scrubberService,
        IGoogleTranslateService googleTranslateService)
        : ClientControllerBase
    {
        private readonly IMessageScrubberService _scrubberService = scrubberService;
        private readonly IGoogleTranslateService _googleTranslateService = googleTranslateService;

        [HttpPost("Messages")]
        public async Task<IActionResult> PostAsync()
        {
            SendMessageInput input;

            if (IsJsonRequest())
            {
                using var stream = new StreamReader(Request.Body);
                var json = await stream.ReadToEndAsync();
                input = JsonConvert.DeserializeObject<SendMessageInput>(json);
            }
            else
            {
                var json = Request.Form["payload"];
                input = JsonConvert.DeserializeObject<SendMessageInput>(json);

                const int maxMegaBytes = 10;
                const int maxBytes = maxMegaBytes * 1048576;

                if (Request.Form.Files.Any(x => x.Length > maxBytes))
                {
                    return BadRequest($"Files cannot be larger than {maxMegaBytes}MB");
                }

                foreach (var file in Request.Form.Files)
                {
                    await using var stream = new MemoryStream();
                    await file.CopyToAsync(stream);
                    stream.Position = 0;

                    var virusScanResult = await virusScanner.ScanAsync(stream);

                    Uri uri = null;
                    string blobName = null;

                    if (virusScanResult is AntiVirusResult.Clean or AntiVirusResult.Unknown)
                    {
                        blobName = $"{SiteId}/{input.ConversationBaseId}/{Guid.NewGuid():N}/{file.FileName}";
                        uri = await blobStorageService.UploadAttachmentAsync(blobName, stream);
                    }

                    input.Attachments.Add(new SendMessageInputAttachment
                    {
                        FileName = file.FileName,
                        ContentType = file.ContentType,
                        BlobName = blobName,
                        Type = MessageAttachmentTypes.MapFromContentType(file.ContentType),
                        Url = uri?.ToString(),
                        VirusScanResult = virusScanResult.ToString()
                    });
                }
            }

            input.SiteId = SiteId;
            input.UserId = UserId;

            var output = await messageSender.SendAsync(input);

            if (!output.Success)
            {
                return BadRequest(output.ErrorMessage);
            }

            // Return scrubbed text for UI display
            var scrubbedText = _scrubberService.ScrubMessage(input.Text);

            return Ok(new
            {
                conversationBaseId = input.ConversationBaseId,
                scrubbedText = scrubbedText,
                attachments = input.Attachments
            });
        }

        [HttpPost("Messages/DetectLanguage")]
        public async Task<IActionResult> DetectLanguageAsync([FromBody] DetectLanguageRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Text))
            {
                return BadRequest(new { error = "Text is required" });
            }

            try
            {
                var (language, confidence) = await _googleTranslateService.DetectLanguageWithConfidence(request.Text);

                return Ok(new
                {
                    language = language,
                    confidence = confidence
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = $"Failed to detect language: {ex.Message}" });
            }
        }

        private bool IsJsonRequest()
        {
            return Request.ContentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase);
        }
    }

    public class DetectLanguageRequest
    {
        public string Text { get; set; }
    }
}
