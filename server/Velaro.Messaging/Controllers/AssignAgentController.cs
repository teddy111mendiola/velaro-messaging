using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Services;

namespace Velaro.Messaging.Controllers
{
    [Route("[controller]")]
    public class AssignAgentController(TransferService transferService) : ClientControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync(AssignAgentModel model)
        {
            var request = new TransferRequest
            {
                SiteId = SiteId,
                ConversationBaseId = model.ConversationBaseId,
                UserId = model.UserId,
                InitiatingUserId = UserId
            };
            await transferService.TransferConversationAsync(request);
            return Ok();
        }
    }

    public class AssignAgentModel
    {
        public long ConversationBaseId { get; set; }
        public int? UserId { get; set; }
    }
}