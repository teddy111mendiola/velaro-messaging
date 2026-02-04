using System.Collections.Generic;

namespace Velaro.Messaging.Data
{
    public class Role
    {
        public int Id { get; set; }
        public int SiteId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();
    }
    
    public class AdminRole : Role
    {
        public new string Name { get; } = "Administrator";
        public new string Description { get; } = "Manage the entire platform, including users, roles, permissions, and billing.";
        public new static List<string> Permissions { get; } = new (){"ToggleUserStatus"};
    }
    
    public class ManagerRole : Role
    {
        public new string Name { get; } = "Manager";
        public new string Description { get; } = "Supervise teams, assign tasks, and have restricted access to system settings.";
        public new static List<string> Permissions { get; } = new (){"ToggleUserStatus", "TestManagerPermission", "GenericPermission"};
    }
    
    public class AgentRole : Role
    {
        public new string Name { get; } = "Agent";
        public new string Description { get; } = "Interact primarily with customers and oversee their personal settings.";
        public new static List<string> Permissions { get; } = new (){"ToggleUserStatus", "TestAgentPermission", "GenericPermission"};
    }
    
    public class ViewerRole : Role
    {
        public new string Name { get; } = "Viewer";
        public new string Description { get; } = "Observe reports with read-only access, ideal for performance monitoring.";
        public new static List<string> Permissions { get; } = new (){"TestViewerPermission"};
    }
    
    public class BillingRole : Role
    {
        public new string Name { get; } = "Billing";
        public new string Description { get; } = "Manage the account subscriptions and billing information.";
        public new static List<string> Permissions { get; } = new (){"TestBillingPermission"};
    }
}