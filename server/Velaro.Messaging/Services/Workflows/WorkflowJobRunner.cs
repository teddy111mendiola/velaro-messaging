using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Velaro.Messaging.Data;
using Velaro.Messaging.Data.Context;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Extensions;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Services.Mandrill;
using Velaro.Messaging.Utilities;
using Velaro.Messaging.Utilities.Models;
using Velaro.Shared.Models.Automation;
using Velaro.Shared.Services;

namespace Velaro.Messaging.Services.Workflows
{
    public class WorkflowJobRunner(
        ExpressionEvaluator expressionEvaluator,
        ICustomActionService customActionService,
        MessagingContext context,
        ITranscriptService transcriptService)
    {
        private Dictionary<int, WorkflowNode> _nodes;
        private WorkflowRunOutput _output;
        private WorkflowRunInput _input;
        private bool _returningToNode;
        private static readonly ILoggingService Logger = new LoggingService<WorkflowJobRunner>();

        public async Task<WorkflowRunOutput> RunAsync(WorkflowRunInput input)
        {
            _output = new WorkflowRunOutput();
            _input = input;
            Logger.Info("Run started for workflow job: " + input.WorkflowJob.Id,
                customData: new Dictionary<object, object>
                {
                    { "utterance", input.Utterance },
                });
            var job = input.WorkflowJob;
            _returningToNode = job.ReturningToNode;
            _nodes = JsonConvert.DeserializeObject<Dictionary<int, WorkflowNode>>(job.WorkflowNodesBlob);
            await ProcessNodeAsync(job.CurrentNodeId);
            if (string.IsNullOrEmpty(_output.Status))
            {
                throw new Exception("Workflow runner failed to finish running workflow.");
            }

            Logger.Info("Run finished for workflow job: " + input.WorkflowJob.Id,
                customData: new Dictionary<object, object>
                {
                    { "output", _output },
                });
            return _output;
        }

        private async Task ProcessNodeAsync(int? nodeId)
        {
            if (!nodeId.HasValue)
            {
                _output.Status = WorkflowStatus.Done;
                return;
            }

            var node = _nodes[nodeId.Value];
            if (node == null)
            {
                SetError("Can't find node to process");
                return;
            }

            await ProcessNodeAsync(node);
        }

        private async Task ProcessNodeAsync(WorkflowNode node)
        {
            _output.CurrentNodeId = node.Id;

            //if we obtained a status from a previous node, stop here
            if (!string.IsNullOrEmpty(_output.Status))
            {
                return;
            }

            Logger.Info($"Processing {node.ActionType} node ({node.Id}) for workflow job: " + _input.WorkflowJob.Id,
                customData: new Dictionary<object, object>
                {
                    { "node", node },
                });

            switch (node.Type)
            {
                case "trigger":
                    await ProcessNodeAsync(node.Child);
                    break;
                case "action":
                    await ProcessActionNodeAsync(node);
                    break;
                default:
                    throw new Exception(" Unknown node action type: " + node.ActionType);
            }
        }

        private async Task ProcessActionNodeAsync(WorkflowNode node)
        {
            switch (node.ActionType)
            {
                case "condition":
                    await ProcessConditionNodeAsync(node);
                    break;
                case "transferToAgents":
                    await ProcessTransferToAgentsNode(node);
                    break;
                case "sendMessage":
                    _output.BotMessages.Add(node.Text?.Trim() ?? string.Empty);
                    await ProcessNodeAsync(node.Child);
                    break;
                case "askQuestion":
                    if (_returningToNode)
                    {
                        await ReturnToQuestionNodeAsync(node);
                    }
                    else
                    {
                        ProcessQuestionNode(node);
                    }

                    break;
                case "setData":
                    await ProcessSetDataNode(node);
                    break;
                case "jumpTo":
                    await ProcessJumpToNodeAsync(node);
                    break;
                case "transferToAI":
                    _output.AIConfigId = node.AIConfigId;
                    await ProcessNodeAsync(node.Child);
                    break;
                case "timeDelay":
                    break;
                case "httpRequest":
                    if (_returningToNode)
                    {
                        _returningToNode = false;
                        await ProcessHttpRequestNodeAsync(node);
                    }
                    else
                    {
                        _output.ReturningToNode = true;
                        _output.Status = WorkflowStatus.WaitForUpdate;
                    }

                    break;
                case "closeConversation":
                    _output.CloseConversation = true;
                    _output.Status = WorkflowStatus.WaitForUpdate;
                    await ProcessNodeAsync(node.Child);
                    break;
                case "sendEmail":
                    await ProcessSendEmailNode(node);
                    break;
                default:
                    throw new Exception(" Unknown node action type: " + node.ActionType);
            }
        }

        private async Task ProcessTransferToAgentsNode(WorkflowNode node)
        {
            try
            {
                _output.AgentId = node.SpecificAgent ? node.AgentId : null;
                _output.TeamId = node.SpecificTeam ? node.TeamId : _input.WorkflowJob.ConversationBase.TeamId;
                _output.Status = WorkflowStatus.Done;
            }
            catch (Exception ex)
            {
                SetError("Failed to transfer to agents: " + ex.Message);
            }
        }

        private async Task ProcessSetDataNode(WorkflowNode node)
        {
            _output.DataToAdd = node.DataToSet.Select(x => new NewWorkflowProp
            {
                Name = x.Name,
                Value = x.Value,
                SaveAsWorkflowProp = node.SaveAsWorkflowProp,
                SaveAsContactProp = node.SaveAsContactProp,
                SaveAsConversationProp = node.SaveAsConversationProp,
            }).ToList();
            _output.Status = WorkflowStatus.WaitForUpdate;
            await ProcessNodeAsync(node.Child);
        }

        private async Task ProcessJumpToNodeAsync(WorkflowNode jumpToNode)
        {
            var location = jumpToNode.JumpToNodeId;
            if (location.HasValue)
            {
                //reset state since we're jumping 
                _returningToNode = false;
                await ProcessNodeAsync(location.Value);
            }
            else
            {
                SetError("stuck at jumpTo node without value");
            }
        }

        private void ProcessQuestionNode(WorkflowNode questionNode)
        {
            //stop at this node
            _output.BotMessages.Add(questionNode.Question?.Trim() ?? string.Empty);
            _output.Status = WorkflowStatus.WaitForUser;
            _output.ReturningToNode = true;

            if (questionNode.QuestionType == "multipleChoice")
            {
                _output.QuickReplies = questionNode.Options.Select(x => x.Label).ToList();
            }
            else
            {
                _output.RequestedData = new DataField
                {
                    Type = questionNode.QuestionType,
                    Name = questionNode.PropName
                };
            }
        }

        private async Task ReturnToQuestionNodeAsync(WorkflowNode questionNode)
        {
            //clear the flag now that we have returned
            _returningToNode = false;
            var blockPersonalEmails = context.SiteSettings.Where(x => x.SiteId == _input.WorkflowJob.SiteId)
                .Select(x => x.BlockPersonalEmails).FirstOrDefault();

            // For multiple choice, we only check if input matches an option (not character limits or format validation)
            var isMultipleChoice = questionNode.QuestionType == "multipleChoice";
            var invalidMultipleChoiceInput = isMultipleChoice &&
                                             questionNode.Options.All(x => !MatchesOptionLabel(x.Label, _input.Utterance));

            // For non-multiple-choice types, validate format (email, phone, number) and character limits
            var validInput = !isMultipleChoice && InputValidator.IsValid(questionNode.QuestionType, _input.Utterance, true,
                questionNode.CharacterLimit, blockPersonalEmails);

            // For multiple choice: only check if option matches
            // For other types: check if input is valid format
            var isInvalid = isMultipleChoice ? invalidMultipleChoiceInput : !validInput;

            if (isInvalid)
            {
                if (questionNode.InvalidReplyAction == "failBranch")
                {
                    await ProcessNodeAsync(questionNode.InvalidChild);
                }
                else
                {
                    HandleInvalidQuestionResponse(questionNode);
                }

                return;
            }

            if ((questionNode.SaveAsContactProp || questionNode.SaveAsConversationProp ||
                 questionNode.SaveAsWorkflowProp) && !string.IsNullOrEmpty(_input.Utterance))
            {
                _output.DataToAdd.Add(new NewWorkflowProp
                {
                    Name = questionNode.PropName,
                    Value = _input.Utterance,
                    SaveAsContactProp = questionNode.SaveAsContactProp,
                    SaveAsConversationProp = questionNode.SaveAsConversationProp,
                    SaveAsWorkflowProp = questionNode.SaveAsWorkflowProp
                });
                _output.Status = WorkflowStatus.WaitForUpdate;
            }

            if (questionNode.QuestionType == "multipleChoice")
            {
                var matchingOption = questionNode.Options.First(x => MatchesOptionLabel(x.Label, _input.Utterance));
                await ProcessNodeAsync(matchingOption.ChildNodeId);
            }
            else
            {
                await ProcessNodeAsync(questionNode.Child);
            }
        }

        /// <summary>
        /// Matches user input against an option label, supporting the format "[number] - [label]".
        /// This enables dual-input methods in IVR:
        /// - User can say/press the number (e.g., "1")
        /// - User can say the label text (e.g., "Support")
        /// - User can say the full label (e.g., "1 - Support")
        ///
        /// Handles sanitized input where special characters like dashes may have been removed.
        /// </summary>
        private static bool MatchesOptionLabel(string optionLabel, string userInput)
        {
            if (string.IsNullOrWhiteSpace(optionLabel) || string.IsNullOrWhiteSpace(userInput))
                return false;

            var trimmedLabel = optionLabel.Trim();
            var trimmedInput = userInput.Trim();

            // Exact match (case-insensitive)
            if (string.Equals(trimmedLabel, trimmedInput, StringComparison.OrdinalIgnoreCase))
            {
                Logger.Info($"MatchesOptionLabel: Exact match '{trimmedInput}' == '{trimmedLabel}'");
                return true;
            }

            // Check for "[number] - [label]" format with dash+space (e.g., "1 - Support")
            var dashIndex = trimmedLabel.IndexOf(" - ", StringComparison.Ordinal);

            if (dashIndex > 0)
            {
                var number = trimmedLabel[..dashIndex].Trim();
                var labelText = trimmedLabel[(dashIndex + 3)..].Trim();

                // Match if input equals the number (e.g., "1")
                if (string.Equals(number, trimmedInput, StringComparison.OrdinalIgnoreCase))
                {
                    Logger.Info($"MatchesOptionLabel: Matched number '{trimmedInput}' in option '{trimmedLabel}'");
                    return true;
                }

                // Match if input equals the label text (e.g., "Support")
                if (string.Equals(labelText, trimmedInput, StringComparison.OrdinalIgnoreCase))
                {
                    Logger.Info($"MatchesOptionLabel: Matched label '{trimmedInput}' in option '{trimmedLabel}'");
                    return true;
                }
            }

            // Also check for formats where dash might be without spaces (e.g., "1-Support")
            // or where sanitization removed special chars resulting in "1 Support"
            // Try to match pattern: [digits/number] [space/dash] [text]
            var tokens = trimmedLabel.Split(new[] { ' ', '-' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length >= 2)
            {
                var firstToken = tokens[0].Trim();
                var remainingText = string.Join(" ", tokens.Skip(1)).Trim();

                // Check if first token looks like a number/digit (to differentiate from plain text options)
                bool firstTokenIsNumber = int.TryParse(firstToken, out _) ||
                                         (firstToken.Length <= 2 && char.IsDigit(firstToken[0]));

                if (firstTokenIsNumber)
                {
                    // Match if input equals the number
                    if (string.Equals(firstToken, trimmedInput, StringComparison.OrdinalIgnoreCase))
                    {
                        Logger.Info($"MatchesOptionLabel: Matched number '{trimmedInput}' (parsed from '{trimmedLabel}')");
                        return true;
                    }

                    // Match if input equals the text part
                    if (string.Equals(remainingText, trimmedInput, StringComparison.OrdinalIgnoreCase))
                    {
                        Logger.Info($"MatchesOptionLabel: Matched text '{trimmedInput}' (parsed from '{trimmedLabel}')");
                        return true;
                    }
                }
            }

            return false;
        }

        private void HandleInvalidQuestionResponse(WorkflowNode questionNode)
        {
            // Log what was invalid to help with debugging
            if (questionNode.QuestionType == "multipleChoice")
            {
                var validOptions = string.Join(", ", questionNode.Options.Select(o => $"'{o.Label}'"));
                Logger.Warn($"Invalid multiple choice response: userInput='{_input.Utterance}', validOptions=[{validOptions}]");
            }
            else
            {
                Logger.Warn($"Invalid response for questionType='{questionNode.QuestionType}': userInput='{_input.Utterance}'");
            }

            _output.BotMessages.Add("I'm sorry that is not a valid response. Please try again.");
            _output.BotMessages.Add(questionNode.Question?.Trim() ?? string.Empty);
            _output.Status = WorkflowStatus.WaitForUser;
            _output.ReturningToNode = true;
        }

        private async Task ProcessConditionNodeAsync(WorkflowNode conditionNode)
        {
            var options = conditionNode.ConditionOptions;
            if (options == null || options.Length == 0)
            {
                SetError("Condition node has no options");
                return;
            }

            try
            {
                var validCondition = await options.ToList()
                    .FirstOrDefaultAsync(async x =>
                        (await expressionEvaluator.EvaluateAsync(x.Expression, _input.WorkflowJob,
                            _input.HttpRequestData)).Passed);

                if (validCondition != null)
                {
                    await ProcessNodeAsync(validCondition.ChildNodeId);
                }
                else
                {
                    await ProcessNodeAsync(conditionNode.FallbackChildId);
                }
            }
            catch (Exception ex)
            {
                SetError("Failed to evaluate condition: " + ex.Message);
            }
        }

        private async Task ProcessHttpRequestNodeAsync(WorkflowNode node)
        {
            try
            {
                var evalModel = _input.WorkflowJob.ConvertForEval();
                var body = "{ }";
                if (node.Body != null)
                {
                    body = MacroReplacer.ReplaceMacros(node.Body, s => evalModel.GetDataValue(s),
                        MacroReplacer.WrapperType.AngleBrackets);
                }

                var json = JsonConvert.DeserializeObject<dynamic>(body);
                json.jobId = _input.WorkflowJob.Id;
                var payload = JsonConvert.SerializeObject(json);

                var customActionInput = new CustomActionInput
                {
                    Url = node.Url,
                    Method = node.HttpMethod,
                    Headers = node.Headers,
                    Data = payload
                };
                var task = customActionService.ExecuteAsync(customActionInput);
                if (node.WaitForResponse)
                {
                    var output = await task;
                    var dataString = await output.Result.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(dataString))
                    {
                        try
                        {
                            var response = JsonConvert.DeserializeObject<CustomActionWorkflowResponse>(dataString);
                            _output.DataToAdd.AddRange(response.Data);
                            _output.Status = WorkflowStatus.WaitForUpdate;
                        }
                        catch (Exception ex)
                        {
                            _output.BotMessages.Add(
                                "I'm sorry. I had trouble performing the operation I was meant to.");
                        }
                    }
                }
                else
                {
                    BackgroundJob.Enqueue(() => WaitForHttpRequestAsync(task));
                }

                await ProcessNodeAsync(node.Child);
            }
            catch (Exception ex)
            {
                var allMessages = GetAllExceptionMessages(ex);
                SetError("Failed to send custom http request " + allMessages);
            }
        }

        private async Task ProcessSendEmailNode(WorkflowNode node)
        {
            if (string.IsNullOrEmpty(node.EmailTo))
            {
                SetError("No email to defined when attempting to send an email");
                await ProcessNodeAsync(node.Child);
                return;
            }

            if (node.SendTranscript)
            {
                await EmailTranscript(node);
            }
            else
            {
                await SendEmail(node);
            }

            await ProcessNodeAsync(node.Child);
        }

        private async Task EmailTranscript(WorkflowNode node)
        {
            var conversation = await context.Conversations
                .FirstOrDefaultAsync(c => c.Id == _input.WorkflowJob.ConversationBaseId && c.SiteId == _input.WorkflowJob.SiteId);

            if (conversation == null)
            {
                SetError("No conversation found when attempting to send an email");
                await ProcessNodeAsync(node.Child);
                return;
            }

            var timezone = await context.SiteSettings
                .Where(x => x.SiteId == _input.WorkflowJob.SiteId)
                .Select(x => x.Timezone)
                .FirstOrDefaultAsync();

            var messages = await context.Messages
                .Where(m => m.SiteId == _input.WorkflowJob.SiteId && m.ConversationBaseId == _input.WorkflowJob.ConversationBaseId)
                .Include(m => m.Contact)
                .Include(m => m.User)
                .OrderBy(m => m.Timestamp)
                .ToListAsync();

            var emailMessages = messages.Select(m => new EmailTranscriptMessage
            {
                Author = m.Type switch
                {
                    "contact" => m.Contact?.DisplayName ?? "Unknown Contact",
                    "user" => m.User?.DisplayName ?? "Unknown User",
                    "system" => "System",
                    "bot" => "Bot",
                    _ => "Unknown"
                },
                Timestamp = m.Timestamp,
                Text = m.Text
            }).ToList();

            // Create the single email transcript model
            var emailTranscriptModel = new EmailTranscriptModel
            {
                Conversation = conversation,
                Messages = emailMessages
            };

            // Send transcript for the single conversation
            await transcriptService.EmailTranscriptAsync(new List<EmailTranscriptModel> { emailTranscriptModel }, timezone, node.EmailTo);
        }
        private async Task SendEmail(WorkflowNode node)
        {
            if (string.IsNullOrEmpty(node.EmailSubject))
            {
                SetError("No subject defined when attempting to send an email");
                await ProcessNodeAsync(node.Child);
                return;
            }
            if (string.IsNullOrEmpty(node.EmailTo))
            {
                SetError("No body defined when attempting to send an email");
                await ProcessNodeAsync(node.Child);
                return;
            }
            var emailBuilder = EmailBuilder.Create()
                .WithRecipient(node.EmailTo)
                .WithSubject(node.EmailSubject)
                .WithFromEmail("noreply@velaro.com")
                .WithFromName("Velaro Chat")
                .WithHtml(node.EmailBody);

            await emailBuilder.SendMessageAsync();
        }

        [Queue("messaging")]
        public async Task WaitForHttpRequestAsync(Task task)
        {
            await task;
        }

        private void SetError(string error)
        {
            _output.Status = WorkflowStatus.Error;
            _output.Error = error;
        }

        private static string GetAllExceptionMessages(Exception ex)
        {
            if (ex == null) return string.Empty;

            var messages = new List<string>();
            var currentException = ex;

            while (currentException != null)
            {
                messages.Add(currentException.Message);
                currentException = currentException.InnerException;
            }

            return string.Join(" --> ", messages);
        }
    }


    public class WorkflowRunInput(WorkflowJob workflowJob)
    {
        public WorkflowJob WorkflowJob { get; init; } = workflowJob;
        public string Utterance { get; init; }
        public HttpRequestData HttpRequestData { get; init; }
    }

    public class WorkflowRunOutput
    {
        public string Status { get; set; }
        public string Error { get; set; }
        public int CurrentNodeId { get; set; } //the node we should process next

        //We may have a node that we stop in the middle of because user input is needed. this flag tells us if we're returning to that node
        public bool ReturningToNode { get; set; }
        public List<string> BotMessages { get; set; } = new();
        public List<string> QuickReplies { get; set; } = new();
        public DataField RequestedData { get; set; } //data to request from the user
        public List<NewWorkflowProp> DataToAdd { get; set; } = new(); //collected data to persist 
        public bool CloseConversation { get; set; }
        public int? AIConfigId { get; set; } //ai config to transfer to

        public int? TeamId { get; set; } //team to transfer to

        public int? AgentId { get; set; } //agent to transfer to
    }

    public class WorkflowPropValue
    {
        public string Name { get; set; }
        public string Value { get; set; }
    }

    public class NewWorkflowProp : WorkflowPropValue
    {
        public bool SaveAsContactProp { get; set; }
        public bool SaveAsConversationProp { get; set; }
        public bool SaveAsWorkflowProp { get; set; }
    }

    public static class WorkflowStatus
    {
        public static readonly string Error = "error";
        public static readonly string Done = "done";
        public static readonly string WaitForUser = "user_wait"; //waiting for user input

        public static readonly string
            WaitForUpdate = "update_wait"; //waiting for the conversation and workflow to be updated before continuing

        public static readonly string WaitForTime = "timed_wait";
    }

    public class CustomActionWorkflowResponse
    {
        public List<NewWorkflowProp> Data { get; set; } = new();
    }
}