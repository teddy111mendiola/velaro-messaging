using Microsoft.AspNetCore.Mvc;

namespace Velaro.Messaging.Attributes;

public class SubscriptionAttribute : TypeFilterAttribute
{
    public SubscriptionAttribute(string feature) : base(typeof(SubscriptionFilter))
    {
        Arguments = new object[] { feature };
    }
}