using Microsoft.AspNetCore.Mvc;

namespace Velaro.Messaging.Attributes;

internal class PermissionsAttribute : TypeFilterAttribute
{
    
    public PermissionsAttribute(string[] permissions) : base(typeof(PermissionFilter))
    {
        Arguments = new object[] { permissions };
    }
    
}