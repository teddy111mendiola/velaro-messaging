using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using Velaro.Messaging.Data.Context;
using System.Linq;

namespace Velaro.Messaging.Extensions
{
    public class CheckUserDisabledAttribute : IActionFilter
    {
        private readonly MessagingContext  _dbContext;
        public CheckUserDisabledAttribute(MessagingContext  dbContext)
        {
            _dbContext = dbContext;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var userEmail = context.HttpContext.User?.Identity.Name;
  

            if (string.IsNullOrEmpty(userEmail))
            {
                context.Result = new UnauthorizedResult();
                return;
            }

            var user = _dbContext.WorkspaceUsers.FirstOrDefault(u => u.Email == userEmail);

            if (user == null)
            {
                context.Result = new UnauthorizedResult();
            }
            else if (user.IsDeleted)
            {
                context.Result = new UnauthorizedResult();
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
