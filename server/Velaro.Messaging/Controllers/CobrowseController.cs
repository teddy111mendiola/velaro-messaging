using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class CobrowseController(
        ICobrowseService cobrowseService) : ClientControllerBase
    {
        private readonly ILoggingService _logger = new LoggingService<CobrowseController>();

        [HttpPost("Start")]
        public async Task<IActionResult> StartAsync([FromBody] StartCobrowseModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var sessionId = await cobrowseService.StartCobrowseSessionAsync(
                    SiteId, model.ConversationId, UserId);

                return Ok(new { sessionId });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Stop")]
        public async Task<IActionResult> StopAsync([FromBody] StopCobrowseModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await cobrowseService.StopCobrowseSessionAsync(
                    SiteId, model.ConversationId, UserId);

                return Ok(new { });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }

    public class StartCobrowseModel
    {
        [Required]
        public long ConversationId { get; set; }
    }

    public class StopCobrowseModel
    {
        [Required]
        public long ConversationId { get; set; }
    }

}