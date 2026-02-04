using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.ViewModels.Invitations;

namespace Velaro.Messaging.JsonConverters;

public class InvitationViewModelConverter : JsonConverter<InvitationViewModel>
{
    public override InvitationViewModel ReadJson(JsonReader reader, Type objectType, InvitationViewModel existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        // Load the JSON into a JObject for inspection
        var jsonObject = JObject.Load(reader);
        var type = jsonObject["type"]?.ToString().ToLowerInvariant();

        InvitationViewModel viewModel = type switch
        {
            "bubble" => new BubbleInvitationViewModel(),
            _ => throw new JsonSerializationException($"Unsupported invitation type: {type}")
        };

        // Populate the object with the JSON data
        serializer.Populate(jsonObject.CreateReader(), viewModel);
        return viewModel;
    }

    public override void WriteJson(JsonWriter writer, InvitationViewModel value, JsonSerializer serializer)
    {
        // Serialize the object as JSON
        var jsonObject = JObject.FromObject(value);
        jsonObject.WriteTo(writer);
    }
}