using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WSPlataforma.Util
{
    public class DynamicObjectConverter : JsonConverter<object>
    {
        public override object Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Number:
                    // Si es un número entero, lo devuelve como long
                    if (reader.TryGetInt64(out long longValue))
                        return longValue;
                    // Si tiene decimales, lo devuelve como double
                    return reader.GetDouble();

                case JsonTokenType.String:
                    return reader.GetString();

                case JsonTokenType.True:
                    return true;

                case JsonTokenType.False:
                    return false;

                case JsonTokenType.Null:
                    return null;

                default:
                    // Si mandan un objeto complejo {} o arreglo [], fallback al comportamiento nativo
                    using (var document = JsonDocument.ParseValue(ref reader))
                    {
                        return document.RootElement.Clone();
                    }
            }
        }

        public override void Write(Utf8JsonWriter writer, object value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, value.GetType(), options);
        }
    }
}