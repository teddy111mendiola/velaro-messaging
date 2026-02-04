using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Extensions;
using Newtonsoft.Json;
using Polly;
using System.Collections.Generic;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Services;
using Velaro.Messaging.Data.Context;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data.Conversations;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Velaro.Messaging.Controllers.Messenger;

namespace Velaro.Messaging.Controllers.PowerAutomate
{
    public class PowerAutomateController(IHttpClientFactory httpClientFactory, MessagingContext context) : MessengerControllerBase
    {

        [HttpPost("PowerAutomate/Webhook")]
        public async Task<IActionResult> PowerAutomateWebhook([FromBody] dynamic data)
        {
            try
            {
                string jobId = Convert.ToString(data.jobId);
                var conversation = await GetConversation(jobId);

                if (conversation == null)
                {
                    return BadRequest();
                }
                string url = GetPowerAutomateURL();

                if (data == null)
                    return BadRequest("Request body is missing or invalid.");

                string jsonContent = JsonConvert.SerializeObject(data);
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                var httpClient = httpClientFactory.CreateClient();

                var resp = await httpClient.PostAsync(url, httpContent);
                var respContent = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                {
                    return StatusCode((int)resp.StatusCode, new
                    {
                        error = "Power Automate call failed",
                        status = resp.StatusCode,
                        details = respContent
                    });
                }

                var objData = JsonConvert.DeserializeObject<Dictionary<string, object>>(Convert.ToString(respContent));
                foreach (var field in objData)
                {
                    if (field.Key.Equals("querystring", StringComparison.OrdinalIgnoreCase) ||
                        field.Key.Equals("jobId", StringComparison.OrdinalIgnoreCase))
                        continue;

                    var existingAttr = conversation.Attributes
                        .FirstOrDefault(attr => attr.Name.Equals(field.Key, StringComparison.OrdinalIgnoreCase));

                    if (existingAttr != null)
                    {
                        existingAttr.Value = field.Value?.ToString();
                    }
                    else
                    {
                        conversation.Attributes.Add(new ConversationAttribute
                        {
                            ConversationBaseId = conversation.Id,
                            Name = field.Key,
                            Value = field.Value?.ToString()
                        });
                    }
                }

                await context.SaveChangesAsync();


                return Ok(new { message = "Flow completed" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error calling Power Automate Flow: {ex.Message}");
            }
        }

        private async Task<Conversation> GetConversation(string jobid)
        {
            return await (from c in context.Conversations
                          join wj in context.WorkflowJobs on c.Id equals wj.ConversationBaseId
                          where wj.Id == jobid
                          select c)
               .Include(x => x.Contact)
               .Include(x => x.Team)
               .Include(x => x.Attributes)
               .FirstOrDefaultAsync();
        }

        private string GetPowerAutomateURL()
        {
            return "https://prod-155.westus.logic.azure.com:443/workflows/004b594aa97b49cf897539e52434732b/triggers/manual/paths/invoke?api-version=2016-06-01&sp=%2Ftriggers%2Fmanual%2Frun&sv=1.0&sig=TZ0FopEZJsrgnR_IcBm3H2UbRQr0epHr7HDuWb_7MXE";
          
        }
    }
}
