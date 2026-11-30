using System;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WSPlataforma.Util
{
    /// <summary>
    /// Paridad total con Newtonsoft.Json:
    /// Si recibe 0 (número) o "0" (texto), asigna el valor numérico (char)0 ('\0').
    /// Si recibe 1 (número) o "1" (texto), asigna el valor numérico (char)1.
    /// Si recibe texto como "S" o "N", respeta el carácter alfanumérico.
    /// </summary>
    public class CharJsonConverter : JsonConverter<char>
    {
        public override char Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.TokenType switch
            {
                // Número directo en JSON: 0 -> (char)0, 1 -> (char)1
                JsonTokenType.Number => reader.TryGetInt64(out long val) ? (char)val : '\0',

                // String en JSON: si es "0" o "1" lo convierte a numérico; si es "S" mantiene 'S'
                JsonTokenType.String => ReadString(reader.GetString()),

                JsonTokenType.True => (char)1,
                JsonTokenType.False => (char)0,
                JsonTokenType.Null => '\0',
                _ => throw new JsonException($"No se puede convertir el token {reader.TokenType} a System.Char.")
            };
        }

        private static char ReadString(string str)
        {
            if (string.IsNullOrWhiteSpace(str)) return '\0';

            // Si mandaron "0", "1", "2" como string, lo castea al valor numérico (char)0, (char)1
            if (long.TryParse(str, out long num))
            {
                return (char)num;
            }

            // Si mandaron letras como "S", "N", "A", respeta el carácter
            return str[0];
        }

        public override void Write(Utf8JsonWriter writer, char value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value.ToString());
        }
    }

    public class NullableCharJsonConverter : JsonConverter<char?>
    {
        public override char? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.Null) return null;

            if (reader.TokenType == JsonTokenType.Number)
            {
                return reader.TryGetInt64(out long val) ? (char)val : (char)0;
            }

            if (reader.TokenType == JsonTokenType.String)
            {
                string str = reader.GetString();
                if (string.IsNullOrWhiteSpace(str)) return null;

                if (long.TryParse(str, out long num))
                {
                    return (char)num;
                }

                return str[0];
            }

            if (reader.TokenType == JsonTokenType.True) return (char)1;
            if (reader.TokenType == JsonTokenType.False) return (char)0;

            throw new JsonException($"No se puede convertir el token {reader.TokenType} a System.Nullable<System.Char>.");
        }

        public override void Write(Utf8JsonWriter writer, char? value, JsonSerializerOptions options)
        {
            if (value.HasValue) writer.WriteStringValue(value.Value.ToString());
            else writer.WriteNullValue();
        }
    }
}
