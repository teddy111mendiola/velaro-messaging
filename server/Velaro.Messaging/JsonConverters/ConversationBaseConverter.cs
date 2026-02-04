using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Velaro.Messaging.Data.Conversations;

namespace Velaro.Messaging.JsonConverters;

public class ConversationBaseConverter : JsonConverter<ConversationBase>
{
    public override ConversationBase ReadJson(JsonReader reader, Type objectType, ConversationBase existingValue, bool hasExistingValue, JsonSerializer serializer)
    {
        // Load the JSON into a JObject for inspection
        var jsonObject = JObject.Load(reader);
        var type = jsonObject["type"]?.ToString().ToLowerInvariant();

        ConversationBase viewModel = type switch
        {
            "conversation" => new Conversation(),
            "call" => new Call(),
            _ => throw new JsonSerializationException($"Unsupported conversation base type: {type}")
        };

        // Populate the object with the JSON data
        serializer.Populate(jsonObject.CreateReader(), viewModel);
        return viewModel;
    }

    public override void WriteJson(JsonWriter writer, ConversationBase value, JsonSerializer serializer)
    {
        // Serialize the object as JSON
        JObject jsonObject = JObject.FromObject(value);
        jsonObject.WriteTo(writer);
    }
}