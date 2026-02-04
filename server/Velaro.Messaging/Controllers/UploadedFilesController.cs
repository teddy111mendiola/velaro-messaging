using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class UploadedFilesController(IFileStorageService fileStorageService, IVirusScanner virusScanner)
        : ClientControllerBase
    {
        [HttpGet("List/{type}")]
        public async Task<IActionResult> GetListAsync(string type)
        {
            var files = await fileStorageService.GetAsync(SiteId, type);
            return Ok(files);
        }
        
        [HttpPost]
        public async Task<IActionResult> PostAsync()
        {
            var type = Request.Form.First(x => x.Key == "type").Value;
            int maxMegaBytes = (type == "AI") ? 25 : 20;
            int maxBytes = maxMegaBytes * 1048576;
            if (Request.Form.Files.Any(x => x.Length > maxBytes))
            {
                return BadRequest($"Files cannot be larger than {maxMegaBytes}MB");
            }
            
            var results = new List<UploadedFile>();
            foreach (var file in Request.Form.Files)
            {
                await using var stream = new MemoryStream();
                await file.CopyToAsync(stream);
                stream.Position = 0;

                var virusScanResult = await virusScanner.ScanAsync(stream);

                if (virusScanResult is AntiVirusResult.Clean or AntiVirusResult.Unknown)
                {
                    results.Add(await fileStorageService.UploadAsync(SiteId, file.FileName, stream, type));
                }
            }

            return Ok(results);
        }

        [HttpDelete]
        public async Task<IActionResult> PostAsync(DeleteUploadedFileForm form)
        {
            await fileStorageService.DeleteAsync(SiteId, form.Id);
            return Ok(true);
        }
    }

    public class UploadedFileForm
    {
        public string Name { get; set; }
        public List<IFormFile> Files { get; set; }
        public string Type { get; set; }
    }

    public class DeleteUploadedFileForm
    {
        public long Id { get; set; }
    }
}