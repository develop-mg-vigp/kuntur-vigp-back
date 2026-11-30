using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WSPlataforma.Entities.Converters
{
    public class FlexibleDoubleConverter : JsonConverter<double>
    {
        public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            // 1. Si en el JSON viene como un número directo (ej: 123.45)
            if (reader.TokenType == JsonTokenType.Number)
            {
                return reader.GetDouble();
            }

            // 2. Si viene como un string (ej: "123.45" o "")
            if (reader.TokenType == JsonTokenType.String)
            {
                string text = reader.GetString();

                if (string.IsNullOrWhiteSpace(text))
                {
                    return 0; // O la lógica predeterminada requerida si envían ""
                }

                if (double.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                {
                    return result;
                }
            }

            return 0;
        }

        public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(value);
        }
    }

    public class FlexibleNullableDoubleConverter : JsonConverter<double?>
    {
        public override double? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return null;
            if (reader.TokenType == JsonTokenType.Number) return reader.GetDouble();

            if (reader.TokenType == JsonTokenType.String)
            {
                string text = reader.GetString();
                if (string.IsNullOrWhiteSpace(text) || text.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                    return null;

                if (double.TryParse(text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out double result))
                    return result;
            }

            return null;
        }

        public override void Write(Utf8JsonWriter writer, double? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteNumberValue(value.Value);
            else writer.WriteNullValue();
        }
    }

    public class FlexibleDecimalConverter : JsonConverter<decimal>
    {
        public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return 0m;

            if (reader.TokenType == JsonTokenType.Number) return reader.GetDecimal();

            if (reader.TokenType == JsonTokenType.String)
            {
                string str = reader.GetString();
                if (string.IsNullOrWhiteSpace(str) || str.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                    return 0m;

                if (decimal.TryParse(str.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
                    return val;
            }

            return 0m;
        }

        public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options) =>
            writer.WriteNumberValue(value);
    }

    public class FlexibleNullableDecimalConverter : JsonConverter<decimal?>
    {
        public override decimal? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return null;

            if (reader.TokenType == JsonTokenType.Number) return reader.GetDecimal();

            if (reader.TokenType == JsonTokenType.String)
            {
                string str = reader.GetString();
                if (string.IsNullOrWhiteSpace(str) || str.Trim().Equals("null", StringComparison.OrdinalIgnoreCase))
                    return null;

                if (decimal.TryParse(str.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
                    return val;
            }

            return null;
        }

        public override void Write(Utf8JsonWriter writer, decimal? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteNumberValue(value.Value);
            else writer.WriteNullValue();
        }
    }
}