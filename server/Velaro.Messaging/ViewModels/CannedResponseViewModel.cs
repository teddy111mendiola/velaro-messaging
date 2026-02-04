using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.ViewModels
{
    public class CannedResponseViewModel
    {
        public CannedResponseViewModel()
        {
        }

        public CannedResponseViewModel(CannedResponse response)
        {
            Id = response.Id;
            IsGlobal = response.IsGlobal;
            UserId = response.UserId;
            TeamIds = response.Teams.Any() ? response.Teams.Select(t => t.Id) : null;
            Message = response.Message;
            Shortcut = response.Shortcut;
        }

        public int Id { get; set; }
        public bool IsGlobal { get; set; }
        public int? UserId { get; set; }
        public IEnumerable<int> TeamIds { get; set; }
        public string Message { get; set; }
        public string Shortcut { get; set; }

        public static IEnumerable<CannedResponseViewModel> FromEntities(List<CannedResponse> entities) =>
            entities.Select(x => new CannedResponseViewModel(x));
    }
}