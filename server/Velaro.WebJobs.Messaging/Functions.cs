using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Azure.WebJobs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Data.Routing;
using Velaro.Messaging.Logic.Rules.TriggerRules;
using Velaro.Messaging.Services.Workflows;
using Velaro.Shared;
using Velaro.Shared.Models.Automation;
using Velaro.Shared.Services;

namespace Velaro.WebJobs.Messaging
{
    public class Functions(
        MessagingContext context,
        IHttpClientFactory httpClientFactory,
        TriggerRuleRunner triggerRuleRunner)
    {
        private static readonly ILoggingService Logger = new LoggingService<Functions>();

        [FunctionName("UnassignChats")]
        public async Task UnassignChats([TimerTrigger("*/5 * * * * *")] TimerInfo timerInfo, ILogger logger)
        {
            try
            {
                var url = AppSettings.MessagingApiUrl;
                url += "/WebJob/";

                var httpClient = httpClientFactory.CreateClient();
                var key = Encoding.ASCII.GetBytes(AppSettings.JwtSecret);
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", Convert.ToBase64String(key));

                var conversationsToUnassign =
                    await context.Conversations
                        .Include(convo => convo.Team)
                        .ThenInclude(x => x.RoutingConfig)
                        .Where(convo =>
                            convo.Team.RoutingConfig.UnassignAction == InactiveAgentActions.UnassignAgent)
                        .Where(convo => convo.Status == "Open").ToListAsync();
                var date = DateTime.Now;
                var warningConvos = new List<Conversation>();
                var unassignConvos = new List<Conversation>();

                if (conversationsToUnassign.Count > 0)
                {
                    foreach (var convo in conversationsToUnassign)
                    {
                        if (convo.UnassignWarningTimestamp != null)
                        {
                            if (date > convo.UnassignWarningTimestamp.Value.AddMinutes(convo.Team.RoutingConfig
                                    .UnassignTime))
                            {
                                unassignConvos.Add(convo);
                                continue;
                            }
                        }

                        if (convo.AssignedUserId != null)
                        {
                            var timestamp = convo.LastMessageTimestamp ?? convo.StartTimestamp;
                            if (date <= timestamp.AddMinutes(convo.Team.RoutingConfig
                                    .UnassignWarningTime) || convo.UnassignWarningTimestamp != null) continue;
                            warningConvos.Add(convo);
                            convo.UnassignWarningTimestamp = DateTimeOffset.Now;
                            await context.SaveChangesAsync();
                        }
                    }
                }


                if (warningConvos.Count > 0)
                {
                    foreach (var convo in warningConvos)
                    {
                        url += "UnassignAlert/" + convo.Id;
                        var request = new HttpRequestMessage(HttpMethod.Post, url);
                        var json = JsonConvert.SerializeObject(new
                        {
                            conversationBaseId = convo.Id
                        });
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var resp = await httpClient.PostAsync(url, content);
                        var respContent = await resp.Content.ReadAsStringAsync();
                    }
                }

                if (unassignConvos.Count > 0)
                {
                    foreach (var convo in unassignConvos)
                    {
                        url += "Unassign/" + convo.Id;
                        var request = new HttpRequestMessage(HttpMethod.Post, url);
                        var json = JsonConvert.SerializeObject(new
                        {
                            conversationBaseId = convo.Id
                        });
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var resp = await httpClient.PostAsync(url, content);
                        var respContent = await resp.Content.ReadAsStringAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                Console.WriteLine(ex);
            }
        }

        [FunctionName("AutoResolveChats")]
        public async Task AutoResolve([TimerTrigger("0 */1 * * * *")] TimerInfo timerInfo, ILogger logger)
        {
            try
            {
                var baseUrl = AppSettings.MessagingApiUrl + "/WebJob/ResolveConversation/";
                Console.WriteLine("url: " + baseUrl);

                var httpClient = httpClientFactory.CreateClient();
                var key = Encoding.ASCII.GetBytes(AppSettings.JwtSecret);
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", Convert.ToBase64String(key));


                var openConversations = await context.Conversations.Where(convo => convo.Status == "Open")
                    .ToListAsync();

                var date = DateTimeOffset.UtcNow;
                var convosToResolve = new HashSet<long>();

                if (openConversations.Count > 0)
                {
                    foreach (var convo in openConversations)
                    {
                        var result = await triggerRuleRunner.RunResolveChatRuleAsync(convo.SiteId, convo);
                        //todo - error handling
                        if (result != null)
                        {
                            var minutes = result.Minutes;
                            if (convo.LastMessageTimestamp == null)
                            {
                                if (date > convo.StartTimestamp.AddMinutes(Int32.Parse(minutes)))
                                    convosToResolve.Add(convo.Id);
                            }
                            else if (date > convo.LastMessageTimestamp.Value.AddMinutes(Int32.Parse(minutes)))
                            {
                                convosToResolve.Add(convo.Id);
                            }
                        }
                    }
                }

                var openConversationsAutoResolve = await context.Conversations
                    .Include(convo => convo.Team)
                    .Where(convo => convo.Team.RoutingConfig.AutoResolve == true)
                    .Where(convo => convo.Status == "Open").ToListAsync();

                convosToResolve.UnionWith(GetOpenConvosAutoResolve(openConversationsAutoResolve));

                if (convosToResolve.Count > 0)
                {
                    foreach (var convo in convosToResolve)
                    {
                        var url = baseUrl + convo;
                        var json = JsonConvert.SerializeObject(new
                        {
                            conversationBaseId = convo
                        });
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var resp = await httpClient.PostAsync(url, content);
                        var respContent = await resp.Content.ReadAsStringAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
        }

        [FunctionName("ReassignBotChats")]
        public async Task ReassignBotChats([TimerTrigger("*/5 * * * * *")] TimerInfo timerInfo, ILogger logger)
        {
            try
            {
                var url = AppSettings.MessagingApiUrl;
                url += "/WebJob/";

                var httpClient = httpClientFactory.CreateClient();
                var key = Encoding.ASCII.GetBytes(AppSettings.JwtSecret);
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", Convert.ToBase64String(key));

                var conversationsToReassign =
                    await context.Conversations
                        .Include(convo => convo.Team)
                        .ThenInclude(x => x.RoutingConfig)
                        .Where(convo => convo.ContactStatus == ContactStatus.Joined)
                        .Where(convo => convo.Team.RoutingConfig.BotAutoReassignment == true)
                        .Where(convo => convo.Status == "Open")
                        .Where(convo =>
                            (convo.AutomationJob != null &&
                             convo.AutomationJob.AutomationStatus == AutomationStatus.InProgress) ||
                            convo.WorkflowJobs.Any(x => x.Status != WorkflowStatus.Done))
                        .ToListAsync();

                var date = DateTime.Now;
                var reassignConvos = new List<Conversation>();

                if (conversationsToReassign.Count > 0)
                {
                    foreach (var convo in conversationsToReassign)
                    {
                        var timestamp = convo.LastMessageTimestamp ?? convo.StartTimestamp;
                        if (date > timestamp.AddMinutes(convo.Team.RoutingConfig.BotAutoReassignmentTime))
                        {
                            reassignConvos.Add(convo);
                        }
                    }
                }

                if (reassignConvos.Count > 0)
                {
                    foreach (var convo in reassignConvos)
                    {
                        url += "BotReassign/" + convo.Id;
                        var request = new HttpRequestMessage(HttpMethod.Post, url);
                        var json = JsonConvert.SerializeObject(new
                        {
                            conversationBaseId = convo.Id
                        });
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var resp = await httpClient.PostAsync(url, content);
                        var respContent = await resp.Content.ReadAsStringAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                Console.WriteLine(ex);
            }
        }

        private IEnumerable<long> GetOpenConvosAutoResolve(List<Conversation> openConversationsAutoResolve)
        {
            var convosToResolve = new List<long>();

            var date = DateTime.Now;

            if (openConversationsAutoResolve.Count == 0)
                return Enumerable.Empty<long>();

            foreach (var convo in openConversationsAutoResolve)
            {
                var timestamp = convo.LastMessageTimestamp ?? convo.StartTimestamp;
                if (date <= timestamp.AddMinutes(convo.Team.RoutingConfig.AutoResolveTime))
                    continue;

                convosToResolve.Add(convo.Id);
            }

            return convosToResolve;
        }

        
        [FunctionName("AutoRefreshTokenAccela")]
        public async Task AutoRefreshTokenAccela([TimerTrigger("0 */10 * * * *")] TimerInfo timerInfo, ILogger logger)
        {
            try
            {
                var url = AppSettings.MessagingApiUrl + "/WebJob/AutoRefreshTokenAccela";
                var httpClient = httpClientFactory.CreateClient();
                var key = Encoding.ASCII.GetBytes(AppSettings.JwtSecret);

                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", Convert.ToBase64String(key));

                var accelaConfigs = await context.AccelaCivicConfigs
                    .Where(x => x.RefreshToken != null)
                    .ToListAsync();

                foreach (var config in accelaConfigs)
                {
                    try
                    {
                        var json = JsonConvert.SerializeObject(new
                        {
                            configId = config.Id
                        });
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        var resp = await httpClient.PostAsync(url, content);
                        var respContent = await resp.Content.ReadAsStringAsync();
                    }
                    catch (Exception ex)
                    {
                        Logger.Exception(ex);
                        Console.WriteLine(ex);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Exception(ex);
                Console.WriteLine(ex);
            }
        }

    }
}