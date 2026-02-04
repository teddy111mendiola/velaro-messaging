using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Controllers.Messenger;
using Velaro.Messaging.Services;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class MessengerCobrowseController(
        ICobrowseService cobrowseService) : MessengerControllerBase
    {
        private readonly ILoggingService _logger = new LoggingService<MessengerCobrowseController>();

        [HttpPost("Accept")]
        public async Task<IActionResult> AcceptAsync([FromBody] CobrowseActionModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await cobrowseService.AcceptCobrowseRequestAsync(
                    SiteId, model.ConversationId);

                return Ok(new { });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Decline")]
        public async Task<IActionResult> DeclineAsync([FromBody] CobrowseActionModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await cobrowseService.DeclineCobrowseRequestAsync(
                    SiteId, model.ConversationId);

                return Ok(new { });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Stop")]
        public async Task<IActionResult> StopAsync([FromBody] CobrowseActionModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Visitor is stopping cobrowse - use 0 for userId since we don't have visitor user IDs
                await cobrowseService.StopCobrowseSessionAsync(
                    SiteId, model.ConversationId, 0);

                return Ok(new { });
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("Config/{sessionId}")]
        public async Task<IActionResult> GetConfigAsync(string sessionId)
        {
            try
            {
                var config = await cobrowseService.GetCobrowseConfigAsync(sessionId);
                return Ok(config);
            }
            catch (System.ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
    }

    public class CobrowseActionModel
    {
        [Required]
        public long ConversationId { get; set; }
    }
}