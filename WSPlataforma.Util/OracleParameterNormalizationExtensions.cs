using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Data;
using System.Data.Common;
using System.Globalization;

namespace WSPlataforma.Util
{
    public static class OracleParameterNormalizer
    {
        private static readonly string[] SupportedDateFormats = new[]
        {
            "dd/MM/yyyy",
            "d/M/yyyy",
            "dd-MM-yyyy",
            "d-M-yyyy",
            "dd.MM.yyyy",
            "d.M.yyyy",
            "yyyyMMdd",
            "yyyy-MM-dd",
            "yyyy/MM/dd",
            "MM/dd/yyyy",
            "M/d/yyyy",
            "dd/MM/yyyy HH:mm:ss",
            "d/M/yyyy H:mm:ss",
            "dd/MM/yyyy HH:mm",
            "d/M/yyyy H:mm",
            "dd/MM/yyyy hh:mm:ss tt",
            "d/M/yyyy h:mm:ss tt",
            "dd/MM/yyyy hh:mm tt",
            "d/M/yyyy h:mm tt",
            "MM/dd/yyyy HH:mm:ss",
            "M/d/yyyy h:mm:ss tt",
            "M/d/yyyy h:mm tt",
            "yyyy-MM-dd HH:mm:ss",
            "yyyy-MM-dd HH:mm",
            "yyyy-MM-ddTHH:mm:ss",
            "yyyy-MM-ddTHH:mm:ss.FFF",
            "yyyy-MM-ddTHH:mm:ss.fff",
            "yyyy-MM-ddTHH:mm:ssK",
            "yyyy-MM-ddTHH:mm:ss.fffK",
            "yyyy-MM-ddTHH:mm:ss.fffffffK"
        };

        private static readonly CultureInfo[] SupportedCultures = new[]
        {
            new CultureInfo("es-PE"),
            new CultureInfo("es-ES"),
            CultureInfo.InvariantCulture,
            new CultureInfo("en-US")
        };

        public static void Normalize(DbCommand command)
        {
            if (command == null)
            {
                return;
            }

            Normalize(command.Parameters);
        }

        public static void Normalize(DbParameterCollection parameters)
        {
            if (parameters == null)
            {
                return;
            }

            foreach (DbParameter parameter in parameters)
            {
                if (parameter is OracleParameter oracleParameter)
                {
                    Normalize(oracleParameter);
                }
            }
        }

        public static void Normalize(OracleParameter parameter)
        {
            if (parameter == null || !RequiresDateNormalization(parameter))
            {
                return;
            }

            parameter.Value = NormalizeDateValue(parameter.Value, parameter.ParameterName);
        }

        private static bool RequiresDateNormalization(OracleParameter parameter)
        {
            if (parameter.Direction == ParameterDirection.Output ||
                parameter.Direction == ParameterDirection.ReturnValue)
            {
                return false;
            }

            switch (parameter.OracleDbType)
            {
                case OracleDbType.Date:
                case OracleDbType.TimeStamp:
                case OracleDbType.TimeStampLTZ:
                case OracleDbType.TimeStampTZ:
                    return true;
                default:
                    return false;
            }
        }

        private static object NormalizeDateValue(object value, string parameterName)
        {
            if (value == null || value == DBNull.Value)
            {
                return DBNull.Value;
            }

            if (value is DateTime || value is byte[])
            {
                return value;
            }

            if (value is DateTimeOffset dateTimeOffset)
            {
                return dateTimeOffset.DateTime;
            }

            if (value is OracleDate oracleDate)
            {
                return oracleDate.IsNull ? (object)DBNull.Value : oracleDate.Value;
            }

            if (value is OracleString oracleString)
            {
                return NormalizeStringValue(
                    oracleString.IsNull ? null : oracleString.Value,
                    parameterName);
            }

            if (value is string stringValue)
            {
                return NormalizeStringValue(stringValue, parameterName);
            }

            return value;
        }

        private static object NormalizeStringValue(string rawValue, string parameterName)
        {
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return DBNull.Value;
            }

            string sanitizedValue = rawValue.Trim();

            foreach (CultureInfo culture in SupportedCultures)
            {
                if (DateTime.TryParseExact(
                    sanitizedValue,
                    SupportedDateFormats,
                    culture,
                    DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                    out DateTime parsedExact))
                {
                    return parsedExact;
                }
            }

            foreach (CultureInfo culture in SupportedCultures)
            {
                if (DateTime.TryParse(
                    sanitizedValue,
                    culture,
                    DateTimeStyles.AllowWhiteSpaces | DateTimeStyles.AssumeLocal,
                    out DateTime parsed))
                {
                    return parsed;
                }
            }

            throw new FormatException(
                $"El parámetro Oracle '{parameterName}' no pudo convertirse a fecha. Valor recibido: '{rawValue}'.");
        }
    }

    public static class OracleCommandNormalizationExtensions
    {
        public static DbDataReader ExecuteReaderSafe(this DbCommand command)
        {
            OracleParameterNormalizer.Normalize(command);
            return command.ExecuteReader();
        }

        public static DbDataReader ExecuteReaderSafe(
            this DbCommand command,
            CommandBehavior behavior)
        {
            OracleParameterNormalizer.Normalize(command);
            return command.ExecuteReader(behavior);
        }

        public static int ExecuteNonQuerySafe(this DbCommand command)
        {
            OracleParameterNormalizer.Normalize(command);
            return command.ExecuteNonQuery();
        }

        public static OracleDataReader ExecuteReaderSafe(this OracleCommand command)
        {
            OracleParameterNormalizer.Normalize(command);
            return command.ExecuteReader();
        }

        public static OracleDataReader ExecuteReaderSafe(
            this OracleCommand command,
            CommandBehavior behavior)
        {
            OracleParameterNormalizer.Normalize(command);
            return command.ExecuteReader(behavior);
        }

        public static int ExecuteNonQuerySafe(this OracleCommand command)
        {
            OracleParameterNormalizer.Normalize(command);
            return command.ExecuteNonQuery();
        }
    }
}
