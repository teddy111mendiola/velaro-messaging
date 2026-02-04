using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Context;
using Microsoft.EntityFrameworkCore;
using Velaro.Messaging.Data;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Services;
using Microsoft.VisualBasic;
using Velaro.Messaging.Constants;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Velaro.Messaging.Controllers.Messenger;

namespace Velaro.Messaging.Controllers.Zapier
{
    public class ZapierController(IHttpClientFactory httpClientFactory, MessagingContext context) : MessengerControllerBase
    {

        [HttpPost("Zapier/Webhook/CatchHook")]
        public async Task<IActionResult> ZapierCatchHook([FromBody] dynamic data)
        {
            //change zapier URL base on the customers Webhook URL
            //string url = Convert.ToString(data.url);
            string zapierWebhookUrl = GetZapierWebhookURL();


            try
            {
                if (data == null)
                    return BadRequest("Request body is missing or invalid.");

                string jsonContent = JsonConvert.SerializeObject(data);
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");


                var httpClient = httpClientFactory.CreateClient();

                var resp = await httpClient.PostAsync(zapierWebhookUrl, httpContent);
                var respContent = await resp.Content.ReadAsStringAsync();

                if (!resp.IsSuccessStatusCode)
                {
                    return StatusCode((int)resp.StatusCode, respContent);
                }

                return Ok(respContent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error calling Zapier Flow: {ex.Message}");
            }
        }

        [HttpPost("Zapier/ResponseHook")]
        public async Task<IActionResult> ZapierResponseHookAsync([FromBody] dynamic data)
        {
            try
            {
                string jobId = Convert.ToString(data.jobId);
                var conversation = await GetConversation(jobId);

                if (conversation == null)
                {
                    return BadRequest();
                }

                var objData = JsonConvert.DeserializeObject<Dictionary<string, object>>(Convert.ToString(data));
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

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error processing Zapier response: {ex.Message}");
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

        private string GetZapierWebhookURL()
        {
            return "https://hooks.zapier.com/hooks/catch/23184846/2vrexik/";
        }
    }
}
