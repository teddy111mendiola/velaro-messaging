using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Velaro.Messaging.Logic.Rules;
using Velaro.Messaging.Services.Workflows;
using Velaro.Messaging.Utilities.Models;

namespace Velaro.Messaging.Data.Workflows
{
    public class Workflow
    {
        public int Id { get; set; }
        public int SiteId { get; set; }

        public string Name { get; set; }
        public int CreatedById { get; set; }

        public DateTimeOffset DateCreated { get; set; }
        public DateTimeOffset LastModified { get; set; }
        public string TriggerType { get; set; }

        public bool Enabled { get; set; }
        public string NodesBlob { get; set; }
        public bool AIEnhanced { get; set; }

        private Dictionary<int, WorkflowNode> _nodes;

        public Dictionary<int, WorkflowNode> Nodes =>
            _nodes ??= JsonConvert.DeserializeObject<Dictionary<int, WorkflowNode>>(NodesBlob);
    }

    public class WorkflowNode
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public string ActionType { get; set; }
        public int? Child { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        #region TriggerNode

        public string Trigger { get; set; }
        public bool OverrideRouting { get; set; }
        public Expression TriggerExpression { get; set; } = new();
        public string[] Channels { get; set; } = Array.Empty<string>();

        #endregion

        #region SendMessageNode

        public string Text { get; set; }

        #endregion

        #region QuestionNode

        public NodeOption[] Options { get; set; }
        public string QuestionType { get; set; }
        public string Question { get; set; }
        public bool SaveAsContactProp { get; set; }
        public bool SaveAsConversationProp { get; set; }
        public bool SaveAsWorkflowProp { get; set; }
        public string PropName { get; set; }
        public string InvalidReplyAction { get; set; } //"repeat" | "failBranch"
        public int? InvalidChild { get; set; }
        public int? CharacterLimit { get; set; }

        #endregion

        #region ConditionNode

        public int? JumpToNodeId { get; set; }

        #endregion

        #region ConditionNode

        public ConditionNodeOption[] ConditionOptions { get; set; }
        public int? FallbackChildId { get; set; }

        #endregion

        #region HttpNode

        public string HttpMethod { get; set; }
        public string Url { get; set; }
        public List<HttpHeader> Headers { get; set; }
        public string Body { get; set; }
        public bool WaitForResponse { get; set; }

        #endregion

        #region TransferToAINode

        public int AIConfigId { get; set; }

        #endregion

        #region TransferToAgentsNode

        public bool SpecificTeam { get; set; }
        public int? TeamId { get; set; }
        public bool SpecificAgent { get; set; }
        public int? AgentId { get; set; }

        #endregion

        #region SetDataNode

        public List<WorkflowPropValue> DataToSet { get; set; }
        //also reuses SaveAsContactProp, SaveAsConversationProp, and SaveAsWorkflowProp from QuestionNode

        #endregion
        
        #region SendEmailNode

        public string EmailTo { get; set; }
        public string EmailSubject { get; set; }
        public string EmailBody { get; set; }
        public bool SendTranscript { get; set; }

        #endregion
    }

    public class NodeOption
    {
        public string Label { get; set; }
        public int? ChildNodeId { get; set; }
    }

    public class ConditionNodeOption : NodeOption
    {
        public Expression Expression { get; set; } = new();
    }
}