namespace Velaro.Messaging.Integrations.Netsuite
{
    public class NetsuiteTokenRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Otp { get; set; }
        public NetsuiteRoleResponse RoleInformation { get; set; }
    }
}