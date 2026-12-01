using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WSPlataforma.Util
{
    /// <summary>
    /// Int16 tolerante, con el mismo criterio que <see cref="StringToIntConverter"/>:
    /// null, "" o "null" se leen como 0 y "123" como 123.
    /// </summary>
    /// <remarks>
    /// El legado (Newtonsoft + Web API 2) aceptaba estos valores en propiedades Int16 de los BindingModel
    /// (p. ej. ProspectClientBM.P_NTYPE_CLIENT). Sin este convertidor, [ApiController] responde 400.
    /// </remarks>
    public class StringToShortConverter : JsonConverter<short>
    {
        public override short Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return ShortReader.Read(ref reader) ?? 0;
        }

        public override void Write(Utf8JsonWriter writer, short value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }

    /// <summary>Int16? tolerante: null, "" o "null" se leen como null.</summary>
    public class StringToNullableShortConverter : JsonConverter<short?>
    {
        public override short? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return ShortReader.Read(ref reader);
        }

        public override void Write(Utf8JsonWriter writer, short? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
            {
                writer.WriteNumberValue(value.Value);
            }
            else
            {
                writer.WriteNullValue();
            }
        }
    }

    internal static class ShortReader
    {
        public static short? Read(ref Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.Null:
                    return null;

                case JsonTokenType.Number:
                    if (reader.TryGetInt16(out short val)) return val;
                    return checked((short)Math.Round(reader.GetDouble()));

                case JsonTokenType.String:
                    string str = reader.GetString();
                    if (string.IsNullOrWhiteSpace(str) || str.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                    {
                        return null;
                    }

                    str = str.Trim();
                    if (short.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out short shortVal))
                    {
                        return shortVal;
                    }

                    // Fallback si envían "0.00" para un campo entero
                    if (double.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out double dblVal))
                    {
                        return checked((short)Math.Round(dblVal));
                    }

                    return null;

                default:
                    return null;
            }
        }
    }
}
