using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.Services.Calls;

public class CallViewModel(Call call)
{
    public long Id { get; set; } = call.Id;
    public string CallState { get; set; } = call.CallState;
    public string ContactName { get; set; } = call.Contact.DisplayName;
    public string ContactPhone { get; set; } = call.Contact.Phone;
    public string ContactPicture { get; set; } = call.Contact.Picture;
}