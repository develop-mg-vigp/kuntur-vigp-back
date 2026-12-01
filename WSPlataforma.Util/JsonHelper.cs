namespace WSPlataforma.Util;

using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using WSPlataforma.Entities.Converters;

public static class JsonHelper
{
    public static JsonSerializerOptions DefaultOptions { get; } = new()
    {
        PropertyNamingPolicy = null,                                 // Respeta PascalCase original
        PropertyNameCaseInsensitive = true,                          // Tolera minúsculas/mayúsculas
        NumberHandling = JsonNumberHandling.AllowReadingFromString,  // Tolera "123" como número
        AllowTrailingCommas = true,                                  // Tolera comas sobrantes
        ReadCommentHandling = JsonCommentHandling.Skip,              // Tolera comentarios
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,// Ignora nulos al serializar
        ReferenceHandler = ReferenceHandler.IgnoreCycles,            // Previene ciclos circulares
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,       // Respeta <, >, &, + en HTML y URLs
        Converters =
        {
            new JsonStringEnumConverter(),
            new DataTableJsonConverter(),

            // 1. Manejo de Caracteres
            new CharJsonConverter(),
            new NullableCharJsonConverter(),

            // 2. Manejo de Enteros y Conversión a String
            new StringToIntConverter(),
            new StringToNullableIntConverter(),
            new NumberToStringConverter(),

            // 3. Manejo de Enteros Largos
            new StringToLongConverter(),
            new StringToNullableLongConverter(),

            // 3.1 Manejo de Enteros Cortos (Int16)
            new StringToShortConverter(),
            new StringToNullableShortConverter(),

            // 3.2 Booleanos que llegan como número o texto (0/1, "true"), como los aceptaba Newtonsoft
            new FlexibleBooleanConverter(),
            new FlexibleNullableBooleanConverter(),

            // 4. Manejo de Decimales y Doubles
            new FlexibleDecimalConverter(),
            new FlexibleNullableDecimalConverter(),
            new FlexibleDoubleConverter(),
            new FlexibleNullableDoubleConverter(),

            // 5. Manejo de Fechas
            new FlexibleDateTimeConverter(),
            new FlexibleNullableDateTimeConverter(),
            new EmptyStringToNullDateConverter()
        }
    };

    /// <summary>
    /// Resuelve las opciones de serialización garantizando que todos los convertidores
    /// esenciales permanezcan activos, incluso si el consumidor pasa opciones vacías o parciales.
    /// </summary>
    private static JsonSerializerOptions ResolveOptions(JsonSerializerOptions options)
    {
        // Si no se pasaron opciones o si enviaron una instancia sin convertidores
        // (por ejemplo: new JsonSerializerOptions { PropertyNameCaseInsensitive = true }),
        // se reutiliza directamente DefaultOptions. Esto evita perder convertidores y optimiza la caché de tipos.
        if (options == null || options.Converters.Count == 0)
        {
            return DefaultOptions;
        }

        // Si se enviaron convertidores específicos, se clona DefaultOptions como base
        var merged = new JsonSerializerOptions(DefaultOptions)
        {
            PropertyNameCaseInsensitive = options.PropertyNameCaseInsensitive,
            Encoder = options.Encoder ?? DefaultOptions.Encoder,
            NumberHandling = options.NumberHandling != JsonNumberHandling.Strict
                ? options.NumberHandling
                : DefaultOptions.NumberHandling
        };

        if (options.PropertyNamingPolicy != null)
        {
            merged.PropertyNamingPolicy = options.PropertyNamingPolicy;
        }

        if (options.DefaultIgnoreCondition != JsonIgnoreCondition.Never)
        {
            merged.DefaultIgnoreCondition = options.DefaultIgnoreCondition;
        }

        // Se insertan los convertidores del consumidor al inicio para otorgarles precedencia
        for (int i = options.Converters.Count - 1; i >= 0; i--)
        {
            merged.Converters.Insert(0, options.Converters[i]);
        }

        return merged;
    }

    // 1. Serialización genérica
    public static string Serialize<T>(T obj, JsonSerializerOptions options = null) =>
        JsonSerializer.Serialize(obj, ResolveOptions(options));

    // 2. Serialización por Tipo explícito
    public static string Serialize(object obj, Type inputType, JsonSerializerOptions options = null) =>
        JsonSerializer.Serialize(obj, inputType, ResolveOptions(options));

    // 3. Serialización directa hacia Utf8JsonWriter
    public static void Serialize(Utf8JsonWriter writer, object value, Type inputType, JsonSerializerOptions options = null) =>
        JsonSerializer.Serialize(writer, value, inputType, ResolveOptions(options));

    // 4. Deserialización genérica
    public static T Deserialize<T>(string json, JsonSerializerOptions options = null) =>
        string.IsNullOrWhiteSpace(json) ? default : JsonSerializer.Deserialize<T>(json, ResolveOptions(options));

    // 5. Deserialización por Tipo dinámico en tiempo de ejecución
    public static object Deserialize(string json, Type returnType, JsonSerializerOptions options = null) =>
        string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize(json, returnType, ResolveOptions(options));
}