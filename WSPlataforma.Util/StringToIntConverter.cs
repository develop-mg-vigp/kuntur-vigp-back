using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WSPlataforma.Util
{
    /// <summary>
    /// Conversor para propiedades int (no nulables). 
    /// Convierte strings vacíos "" a 0 y parsea números en formato texto.
    /// </summary>
    public class StringToIntConverter : JsonConverter<int>
    {
        public override int Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return 0;
            }

            if (reader.TokenType == JsonTokenType.Number)
            {
                if (reader.TryGetInt32(out int val)) return val;
                return (int)Math.Round(reader.GetDouble());
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                string str = reader.GetString();
                if (string.IsNullOrWhiteSpace(str) || str.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                {
                    return 0;
                }

                str = str.Trim();
                if (int.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out int intVal))
                {
                    return intVal;
                }

                // Fallback si envían "0.00" para un campo entero
                if (double.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out double dblVal))
                {
                    return (int)Math.Round(dblVal);
                }
            }

            return 0;
        }

        public override void Write(Utf8JsonWriter writer, int value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }

    public class StringToNullableIntConverter : JsonConverter<int?>
    {
        public override int? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null)
            {
                return null;
            }

            if (reader.TokenType == JsonTokenType.Number)
            {
                if (reader.TryGetInt32(out int val)) return val;
                return (int)Math.Round(reader.GetDouble());
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                string str = reader.GetString();
                if (string.IsNullOrWhiteSpace(str) || str.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                {
                    return null;
                }

                str = str.Trim();
                if (int.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out int intVal))
                {
                    return intVal;
                }

                if (double.TryParse(str, NumberStyles.Any, CultureInfo.InvariantCulture, out double dblVal))
                {
                    return (int)Math.Round(dblVal);
                }
            }

            return null;
        }

        public override void Write(Utf8JsonWriter writer, int? value, JsonSerializerOptions options)
        {
            if (value.HasValue)
                writer.WriteNumberValue(value.Value);
            else
                writer.WriteNullValue();
        }
    }
}