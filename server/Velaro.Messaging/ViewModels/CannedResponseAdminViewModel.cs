using System.Collections.Generic;

namespace Velaro.Messaging.ViewModels
{
    public class CannedResponseAdminViewModel
    {
        public bool IsGlobal { get; set; }
        public int? UserId { get; set; }
        public List<int> TeamIds { get; set; }
        public string Shortcut { get; set; }
    }

    public class NewCannedResponseAdminViewModel : CannedResponseAdminViewModel
    {
        public List<string> Messages { get; set; }
    }
    
    public class ExistingCannedResponseAdminViewModel : CannedResponseAdminViewModel
    {
        public int Id { get; set; }
        public string Message { get; set; }
    }
    
    public class PostCannedResponseForm
    {
        public List<NewCannedResponseAdminViewModel> Responses { get; set; }
    }
    
    public class PutCannedResponseForm
    {
        public ExistingCannedResponseAdminViewModel Response { get; set; }
    }
    
    public class DeleteCannedResponseForm
    {
        public List<int> ResponseIds { get; set; }
    }
}