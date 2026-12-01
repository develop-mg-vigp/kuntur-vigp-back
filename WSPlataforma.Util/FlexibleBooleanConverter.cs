using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WSPlataforma.Util
{
    /// <summary>
    /// Boolean tolerante: acepta true/false, números (0 = false, distinto de 0 = true) y textos
    /// "true"/"false"/"1"/"0". null, "" o "null" se leen como false.
    /// </summary>
    /// <remarks>
    /// El legado (Newtonsoft) convertía números a bool. El front de VIGP envía p. ej. <c>flagSubirTrama: 0</c> en
    /// GenerateQuotation; sin este convertidor System.Text.Json lanzaba "Cannot get the value of a token type 'Number' as a boolean".
    /// </remarks>
    public class FlexibleBooleanConverter : JsonConverter<bool>
    {
        public override bool Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return BooleanReader.Read(ref reader) ?? false;
        }

        public override void Write(Utf8JsonWriter writer, bool value, JsonSerializerOptions options)
        {
            writer.WriteBooleanValue(value);
        }
    }

    /// <summary>Boolean? tolerante: null, "" o "null" se leen como null.</summary>
    public class FlexibleNullableBooleanConverter : JsonConverter<bool?>
    {
        public override bool? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return BooleanReader.Read(ref reader);
        }

        public override void Write(Utf8JsonWriter writer, bool? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                writer.WriteBooleanValue(value.Value);
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }

    internal static class BooleanReader
    {
        public static bool? Read(ref Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.True:
                    return true;

                case JsonTokenType.False:
                    return false;

                case JsonTokenType.Null:
                    return null;

                case JsonTokenType.Number:
                    return reader.GetDouble() != 0;

                case JsonTokenType.String:
                    string str = reader.GetString();
                    if (string.IsNullOrWhiteSpace(str) || str.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                    {
                        return null;
                    }

                    str = str.Trim();
                    if (bool.TryParse(str, out bool boolVal))
                    {
                        return boolVal;
                    }

                    if (double.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out double dblVal))
                    {
                        return dblVal != 0;
                    }

                    throw new JsonException($"No se puede convertir \"{str}\" a booleano.");

                default:
                    throw new JsonException($"No se puede convertir el token {reader.TokenType} a booleano.");
            }
        }
    }
}
