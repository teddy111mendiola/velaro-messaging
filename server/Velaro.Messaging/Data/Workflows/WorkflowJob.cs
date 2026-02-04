using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Newtonsoft.Json;
using Velaro.Messaging.Data.Conversations;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Utilities;
using Velaro.Shared.Models.Automation;

namespace Velaro.Messaging.Data.Workflows
{
    public class WorkflowJob : IConvertForEval
    {
        [Key] public string Id { get; set; } = Guid.NewGuid().ToString();

        public int SiteId { get; set; }
        public DateTime StartDate { get; set; } = DateTime.UtcNow;
        public int? BotId { get; set; }
        public string WorkflowName { get; set; }
        public string WorkflowNodesBlob { get; set; }
        public long? ConversationBaseId { get; set; }
        public int CurrentNodeId { get; set; } = 1;
        public bool ReturningToNode { get; set; }
        public string Status { get; set; } = "created";
        public string Error { get; set; }
        public string DataBlob { get; set; }
        public bool AIEnhanced { get; set; }
        public bool Running { get; set; } //is this job currently processing

        private WorkflowJobData _data;

        [NotMapped]
        public WorkflowJobData Data
        {
            get =>
                _data ??= !string.IsNullOrEmpty(DataBlob)
                    ? Newtonsoft.Json.JsonConvert.DeserializeObject<WorkflowJobData>(DataBlob)
                    : new WorkflowJobData();
            set
            {
                DataBlob = Newtonsoft.Json.JsonConvert.SerializeObject(value);
                _data = value;
            }
        }

        [JsonIgnore] public virtual BotProfile Bot { get; set; }
        [JsonIgnore] public virtual ConversationBase ConversationBase { get; set; }

        public EvaluatorModel ConvertForEval()
        {
            return new EvaluatorModel
            {
                Conversation = ConversationBase,
                Contact = ConversationBase?.Contact,
                WorkflowJob = this
            };
        }
    }

    public class WorkflowJobData
    {
        public List<string> QuickReplies { get; set; } = new();
        public DataField RequestedData { get; set; }
        public Dictionary<string, string> WorkflowAttributes { get; set; } = new();
    }
}