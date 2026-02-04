using System.ComponentModel.DataAnnotations;

namespace Velaro.Messaging.Data.v10Config;

public class AspNetUser
{
    [Key]
    public string Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; }
}