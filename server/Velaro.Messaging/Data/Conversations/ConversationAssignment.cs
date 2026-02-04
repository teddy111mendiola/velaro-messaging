using System;
using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Velaro.Messaging.Constants;
using Velaro.Messaging.Data.Workflows;
using Velaro.Messaging.Utilities;

namespace Velaro.Messaging.Data.Conversations;

public abstract class ConversationAssignment
{
    public int Order { get; set; }
    public long ConversationBaseId { get; set; }
    public int SiteId { get; set; }

    [MaxLength(StringMaxLengthConstants.Names)]
    public abstract string Type { get; set; }

    public DateTimeOffset StartDate { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? EndDate { get; set; }

    [MaxLength(StringMaxLengthConstants.Names)]
    public string DisplayName { get; set; }

    [MaxLength(StringMaxLengthConstants.Urls)]
    public string Picture { get; set; }

    public bool IsActive => EndDate == null;

    [JsonIgnore] public virtual ConversationBase ConversationBase { get; set; }
}

public class AgentAssignment : ConversationAssignment
{
    public override string Type { get; set; } = AssignmentType.Agent;
    public int WorkspaceUserId { get; set; }
    [JsonIgnore] public virtual WorkspaceUser WorkspaceUser { get; set; }
}

public abstract class BotAssignment : ConversationAssignment
{
    public int BotProfileId { get; set; }
    [JsonIgnore] public virtual BotProfile BotProfile { get; set; }
}

public class AutomationAssignment : BotAssignment
{
    public override string Type { get; set; } = AssignmentType.Automation;
    public string AutomationName { get; set; }
    public int AutomationId { get; set; }

    public string AutomationJobId { get; set; }

    [JsonIgnore] public virtual AutomationJob AutomationJob { get; set; }
}

public class WorkflowAssignment : BotAssignment
{
    public override string Type { get; set; } = AssignmentType.Workflow;
    public string WorkflowName { get; set; }
    public int WorkflowId { get; set; }
    public string WorkflowJobId { get; set; }

    [JsonIgnore] public virtual Workflow Workflow { get; set; }
    [JsonIgnore] public virtual WorkflowJob WorkflowJob { get; set; }
}

public class AiAssignment : BotAssignment
{
    public override string Type { get; set; } = AssignmentType.AI;
    public string AiName { get; set; }
    public int AIConfigurationId { get; set; }

    [JsonIgnore] public virtual AIConfiguration AIConfiguration { get; set; }
}