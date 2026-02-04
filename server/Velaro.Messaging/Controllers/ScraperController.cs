using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.Controllers
{
    [Route("api/scraper")]
    public class ScraperController : ClientControllerBase
    {
        private readonly MessagingContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _scraperApiUrl;
        private readonly string _scraperApiKey;

        public ScraperController(
            MessagingContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _scraperApiUrl = configuration["Scraper:ApiUrl"] ?? "http://localhost:8000";
            _scraperApiKey = configuration["Scraper:ApiKey"] ?? "";
        }       

        [HttpGet("jobs")]
        public async Task<IActionResult> GetAllJobs()
        {
            // Proxy to Python scraper which uses Azure Blob Storage
            return await ProxyToPythonAsync(HttpMethod.Get, "/api/v1/jobs", null);
        }

        [HttpGet("jobs/{jobId}")]
        public async Task<IActionResult> GetJobStatus(string jobId)
        {
            // Proxy to Python scraper which uses Azure Blob Storage
            return await ProxyToPythonAsync(HttpMethod.Get, $"/api/v1/jobs/{jobId}", null);
        }

        [HttpGet("jobs/{jobId}/errors")]
        public async Task<IActionResult> GetJobErrors(string jobId)
        {
            // Proxy to Python scraper which uses Azure Blob Storage
            return await ProxyToPythonAsync(HttpMethod.Get, $"/api/v1/jobs/{jobId}/errors", null);
        }

        [HttpPost("jobs")]
        public async Task<IActionResult> CreateJob([FromBody] CreateJobRequest request)
        {
            return await ProxyToPythonAsync(HttpMethod.Post, "/api/v1/scrape", request);
        }
        
        [HttpPost("jobs/{jobId}/resume")]
        public async Task<IActionResult> ResumeJob(string jobId)
        {
            return await ProxyToPythonAsync(HttpMethod.Post, $"/api/v1/jobs/{jobId}/resume", null);
        }

        [HttpPost("jobs/{jobId}/restart")]
        public async Task<IActionResult> RestartJob(string jobId)
        {
            return await ProxyToPythonAsync(HttpMethod.Post, $"/api/v1/jobs/{jobId}/restart", null);
        }

        [HttpDelete("jobs/{jobId}")]
        public async Task<IActionResult> DeleteJob(string jobId)
        {
            return await ProxyToPythonAsync(HttpMethod.Delete, $"/api/v1/jobs/{jobId}", null);
        }

        [HttpGet("jobs/{jobId}/results")]
        public async Task<IActionResult> GetJobResults(string jobId)
        {
            return await ProxyToPythonAsync(HttpMethod.Get, $"/api/v1/jobs/{jobId}/results", null);
        }

        [HttpGet("jobs/{jobId}/download")]
        public async Task<IActionResult> DownloadJobResults(string jobId)
        {
            var response = await SendToPythonAsync(HttpMethod.Get, $"/api/v1/jobs/{jobId}/download", null);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, errorContent);
            }

            var content = await response.Content.ReadAsByteArrayAsync();
            var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/json";
            return File(content, contentType, $"scrape-results-{jobId}.json");
        }

        [HttpGet("jobs/{jobId}/structured")]
        public async Task<IActionResult> GetStructuredResults(string jobId)
        {
            return await ProxyToPythonAsync(HttpMethod.Get, $"/api/v1/jobs/{jobId}/structured", null);
        }

        [HttpGet("jobs/{jobId}/training-data")]
        public async Task<IActionResult> GetTrainingData(string jobId, [FromQuery] string format = "classification")
        {
            return await ProxyToPythonAsync(HttpMethod.Get, $"/api/v1/jobs/{jobId}/training-data?format={format}", null);
        }

        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file, [FromForm] string name)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { error = "No file provided" });
            }

            // Validate file size (25MB max)
            const long maxFileSize = 25 * 1024 * 1024;
            if (file.Length > maxFileSize)
            {
                return BadRequest(new { error = "File size exceeds 25MB limit" });
            }

            try
            {
                var client = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Post, $"{_scraperApiUrl}/api/v1/upload");

                // Add service-to-service auth headers
                request.Headers.Add("X-Service-Key", _scraperApiKey);
                request.Headers.Add("X-Site-Id", SiteId.ToString());
                request.Headers.Add("X-User-Id", UserId.ToString());
                request.Headers.Add("X-User-Email", User.Identity?.Name ?? "");

                // Create multipart form data
                var formContent = new MultipartFormDataContent();

                var fileStream = file.OpenReadStream();
                var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(file.ContentType);
                formContent.Add(fileContent, "file", file.FileName);
                formContent.Add(new StringContent(name), "name");

                request.Content = formContent;

                var response = await client.SendAsync(request);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode,
                        TryParseJson(content) ?? new { error = content });
                }

                return Content(content, "application/json");
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, new
                {
                    error = "Scraper service unavailable",
                    details = ex.Message
                });
            }
        }

        private async Task<IActionResult> ProxyToPythonAsync(HttpMethod method, string path, object body)
        {
            try
            {
                var response = await SendToPythonAsync(method, path, body);
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode((int)response.StatusCode,
                        TryParseJson(content) ?? new { error = content });
                }

                return Content(content, "application/json");
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(503, new
                {
                    error = "Scraper service unavailable",
                    details = ex.Message
                });
            }
        }

        private async Task<HttpResponseMessage> SendToPythonAsync(HttpMethod method, string path, object body)
        {
            var client = _httpClientFactory.CreateClient();
            var request = new HttpRequestMessage(method, $"{_scraperApiUrl}{path}");

            // Add service-to-service auth headers
            request.Headers.Add("X-Service-Key", _scraperApiKey);
            request.Headers.Add("X-Site-Id", SiteId.ToString());
            request.Headers.Add("X-User-Id", UserId.ToString());
            request.Headers.Add("X-User-Email", User.Identity?.Name ?? "");

            if (body != null)
            {
                var json = JsonConvert.SerializeObject(body, new JsonSerializerSettings
                {
                    ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver()
                });
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }

            return await client.SendAsync(request);
        }

        private static object TryParseJson(string content)
        {
            try
            {
                return JsonConvert.DeserializeObject(content);
            }
            catch
            {
                return null;
            }
        }
    }

}
