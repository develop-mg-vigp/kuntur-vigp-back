using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WSPlataforma.Util
{
    /// <summary>
    /// Conversor para propiedades long / Int64 (no nulables). 
    /// Convierte strings vacíos "" a 0 y parsea números en formato texto.
    /// </summary>
    public class StringToLongConverter : JsonConverter<long>
    {
        public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return 0L;
            if (reader.TokenType == JsonTokenType.Number) return reader.GetInt64();

            if (reader.TokenType == JsonTokenType.String)
            {
                string str = reader.GetString();
                if (string.IsNullOrWhiteSpace(str) || str.Trim().Equals("null", StringComparison.OrdinalIgnoreCase)) return 0L;
                if (long.TryParse(str.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out long val)) return val;
            }

            return 0L;
        }

        public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options) =>
            writer.WriteNumberValue(value);
    }

    public class StringToNullableLongConverter : JsonConverter<long?>
    {
        public override long? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return null;
            if (reader.TokenType == JsonTokenType.Number) return reader.GetInt64();

            if (reader.TokenType == JsonTokenType.String)
            {
                string str = reader.GetString();
                if (string.IsNullOrWhiteSpace(str) || str.Trim().Equals("null", StringComparison.OrdinalIgnoreCase)) return null;
                if (long.TryParse(str.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out long val)) return val;
            }

            return null;
        }

        public override void Write(Utf8JsonWriter writer, long? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteNumberValue(value.Value);
            else writer.WriteNullValue();
        }
    }
}