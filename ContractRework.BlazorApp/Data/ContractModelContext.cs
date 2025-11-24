using System.ComponentModel;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ContractRework.Models;

[JsonSerializable(typeof(ContractModel), GenerationMode = JsonSourceGenerationMode.Metadata, TypeInfoPropertyName = "Model")]
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, PropertyNameCaseInsensitive = true, WriteIndented = true, Converters = [typeof(ContractTermTypeConverter)])]
public partial class ContractModelContext : JsonSerializerContext;

public class ContractTermTypeConverter : JsonConverter<ContractTermType>
{
  public override ContractTermType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
  {
    if (reader.GetString() is { } value && Enum.TryParse<ContractTermType>(value, out var result))
    {
      return result;
    }

    throw new JsonException();
  }

  public override void Write(Utf8JsonWriter writer, ContractTermType value, JsonSerializerOptions options)
  {
  }
}