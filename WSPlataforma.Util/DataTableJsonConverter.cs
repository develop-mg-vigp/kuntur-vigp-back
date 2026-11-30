using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WSPlataforma.Util
{
    /// <summary>
    /// Convertidor nativo de System.Text.Json para serializar DataTables 
    /// como arreglos de objetos JSON [{ "col": val }], replicando Newtonsoft.Json.
    /// </summary>
    public class DataTableJsonConverter : JsonConverter<DataTable>
    {
        public override DataTable Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            using var doc = JsonDocument.ParseValue(ref reader);
            if (doc.RootElement.ValueKind != JsonValueKind.Array) return null;

            var table = new DataTable();
            bool columnsCreated = false;

            foreach (var rowElement in doc.RootElement.EnumerateArray())
            {
                if (!columnsCreated)
                {
                    foreach (var prop in rowElement.EnumerateObject())
                    {
                        table.Columns.Add(prop.Name, typeof(object));
                    }
                    columnsCreated = true;
                }

                var row = table.NewRow();
                foreach (var prop in rowElement.EnumerateObject())
                {
                    if (table.Columns.Contains(prop.Name))
                    {
                        row[prop.Name] = prop.Value.ValueKind switch
                        {
                            JsonValueKind.Null => DBNull.Value,
                            JsonValueKind.String => prop.Value.GetString(),
                            JsonValueKind.Number => prop.Value.TryGetInt64(out var l) ? l : prop.Value.GetDouble(),
                            JsonValueKind.True => true,
                            JsonValueKind.False => false,
                            _ => prop.Value.GetRawText()
                        };
                    }
                }
                table.Rows.Add(row);
            }

            return table;
        }

        public override void Write(Utf8JsonWriter writer, DataTable value, JsonSerializerOptions options)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }

            writer.WriteStartArray();

            foreach (DataRow row in value.Rows)
            {
                writer.WriteStartObject();

                foreach (DataColumn col in value.Columns)
                {
                    object cellValue = row[col];

                    if (cellValue is null || cellValue == DBNull.Value)
                    {
                        if (options.DefaultIgnoreCondition != JsonIgnoreCondition.WhenWritingNull)
                        {
                            writer.WritePropertyName(col.ColumnName);
                            writer.WriteNullValue();
                        }
                    }
                    else
                    {
                        writer.WritePropertyName(col.ColumnName);
                        // Serializa tipos nativos (DateTime, double, int, string) sin intermediarios
                        JsonSerializer.Serialize(writer, cellValue, cellValue.GetType(), options);
                    }
                }

                writer.WriteEndObject();
            }

            writer.WriteEndArray();
        }
    }
}
