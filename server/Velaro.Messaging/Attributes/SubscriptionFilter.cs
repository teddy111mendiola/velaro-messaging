using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Velaro.Messaging.Cache;
using Velaro.Messaging.Data;

namespace Velaro.Messaging.Attributes;

public class SubscriptionFilter(string feature, SubscriptionCache subscriptionCache) : IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var siteIdHeader = context.HttpContext.Request.Headers["SiteId"];
        if(string.IsNullOrEmpty(siteIdHeader))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var siteId = int.Parse(siteIdHeader);
        
        var subscription = subscriptionCache.Get(siteId);

        switch (feature)
        {
            case Feature.Web:
                if (!subscription.EnableWeb)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.Sms:
                if (!subscription.EnableSms)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.Email:
                if (!subscription.EnableEmail)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.Whatsapp:
                if (!subscription.EnableWhatsapp)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.Ivr:
                if (!subscription.EnableIvr)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.Facebook:
                if (!subscription.EnableFacebook)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.Netsuite:
                if (!subscription.EnableNetsuite)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.Automation:
                if (!subscription.EnableAutomation)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.AI:
                if (!subscription.EnableAI)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.WorkflowRules:
                if (!subscription.EnableWorkflowRules)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.Formstack:
                if (!subscription.EnableFormstack)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.ContactManager:
                if (!subscription.EnableContactManager)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            
            case Feature.KnowledgeBase:
                if (!subscription.EnableKnowledgeBase)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            case Feature.Invitations:
                if (!subscription.EnableInvitations)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            case Feature.Ticketing:
                if (!subscription.EnableTicketing)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            case Feature.ClickToCall:
                if (!subscription.EnableClickToCall)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            case Feature.EnableSemanticSearch:
                if (!subscription.EnableSemanticSearch)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            case Feature.EnableAdvancedAIFeatures:
                if (!subscription.EnableAdvancedAIFeatures)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
            case Feature.EnableCoBrowse:
                if (!subscription.EnableCoBrowse)
                {
                    context.Result = new UnauthorizedResult();
                }
                break;
        }
        
    }
}