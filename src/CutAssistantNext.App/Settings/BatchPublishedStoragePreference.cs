using System.Text.Json;
using System.Text.Json.Serialization;

namespace CutAssistantNext.App.Settings;

[JsonConverter(typeof(BatchPublishedStoragePreferenceJsonConverter))]
internal enum BatchPublishedStoragePreference
{
    Ask,
    SaveLocally,
    EnqueueDirectly
}

// An invalid optional value must not discard the user's other Cutlist settings
// or accidentally authorize a direct enqueue. Persist stable names, not ordinals.
internal sealed class BatchPublishedStoragePreferenceJsonConverter : JsonConverter<BatchPublishedStoragePreference>
{
    public BatchPublishedStoragePreferenceJsonConverter() { }

    public override BatchPublishedStoragePreference Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String)
            return reader.GetString() switch
            {
                nameof(BatchPublishedStoragePreference.SaveLocally) => BatchPublishedStoragePreference.SaveLocally,
                nameof(BatchPublishedStoragePreference.EnqueueDirectly) => BatchPublishedStoragePreference.EnqueueDirectly,
                _ => BatchPublishedStoragePreference.Ask
            };

        if (reader.TokenType is JsonTokenType.StartObject or JsonTokenType.StartArray)
            reader.Skip();
        return BatchPublishedStoragePreference.Ask;
    }

    public override void Write(Utf8JsonWriter writer, BatchPublishedStoragePreference value, JsonSerializerOptions options) =>
        writer.WriteStringValue((Enum.IsDefined(value) ? value : BatchPublishedStoragePreference.Ask).ToString());
}
