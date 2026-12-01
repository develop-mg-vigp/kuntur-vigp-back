using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Base de todos los DA del módulo Vida Inversión (VIGP).
    /// Centraliza la conexión que usa el módulo y la lectura segura de columnas.
    /// </summary>
    /// <remarks>
    /// En shared-kuntur-backend los DA de VIGP usan <c>ExecuteByStoredProcedureVT</c> (cnxStringOracleTIMEP = INSUDB@VISUALTIME7).
    /// En este repo cnxStringOracleTIMEP apunta a INSUDB_VL@DBNCVL; el equivalente a INSUDB@VISUALTIME7 es cnxStringOracleQA.
    /// Si VIGP pasa a tener su propia base, solo se cambia <see cref="ExecuteVigp"/>.
    /// </remarks>
    public abstract class VidaInversionDABase : ConnectionBase
    {
        /// <summary>Ejecuta un SP del esquema de VIGP (INSUDB@VISUALTIME7).</summary>
        protected DbDataReader ExecuteVigp(string storedProcedureName, IEnumerable<DbParameter> parameters,
            enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            return ExecuteByStoredProcedureVTQA(storedProcedureName, parameters, enuTypeDataBase.OracleVTimeQA, typeExecute);
        }

        // ---------------------------------------------------------------- Transacciones y carga masiva

        /// <summary>
        /// Conexión nueva (sin abrir) al esquema de VIGP, para los flujos que el legado ejecutaba en transacción
        /// (ConnectionGet(enuTypeDataBase.OracleVTime) en el legado = INSUDB@VISUALTIME7).
        /// </summary>
        protected DbConnection CreateVigpConnection() => ConnectionGet(enuTypeDataBase.OracleVTimeQA);

        /// <summary>
        /// Ejecuta un SP del esquema de VIGP dentro de una transacción abierta sobre <see cref="CreateVigpConnection"/>.
        /// Equivale a ExecuteByStoredProcedureVT_TRX del legado: si el SP falla, cierra la conexión, libera la
        /// transacción y relanza (mismo comportamiento que el legado; el que llama decide qué responder).
        /// </summary>
        protected DbDataReader ExecuteVigpTrx(string storedProcedureName, IEnumerable<DbParameter> parameters,
            DbConnection connection, DbTransaction trx)
        {
            return ExecuteByStoredProcedureVT_TRX(storedProcedureName, parameters, connection, trx, enuTypeDataBase.OracleVTimeQA);
        }

        /// <summary>
        /// Inserta un DataTable con OracleBulkCopy en el esquema de VIGP (columnas por posición, como el legado).
        /// Copia de ConnectionBase.SaveUsingOracleBulkCopy, que aquí usa cnxStringOracleTIMEP (= DBNCVL).
        /// </summary>
        /// <returns>P_COD_ERR "0" si se insertó; "1" con el mensaje si falló la carga.</returns>
        protected SalidaTramaBaseVM SaveVigpBulkCopy(string destTableName, DataTable dt)
        {
            var response = new SalidaTramaBaseVM();

            try
            {
                using (var connection = (OracleConnection)CreateVigpConnection())
                {
                    try
                    {
                        connection.Open();

                        using (var bulkCopy = new OracleBulkCopy(connection, OracleBulkCopyOptions.UseInternalTransaction))
                        {
                            bulkCopy.DestinationTableName = destTableName;
                            bulkCopy.BulkCopyTimeout = 600;
                            bulkCopy.WriteToServer(dt);
                        }

                        response.P_COD_ERR = "0";
                        response.P_MESSAGE = "Se hizo la inserción correctamente";
                    }
                    catch (Exception ex)
                    {
                        response.P_COD_ERR = "1";
                        response.P_MESSAGE = ex.Message + " " + destTableName;
                        LogControl.save("SaveUsingOracleBulkCopy", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (connection.State == ConnectionState.Open) connection.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("SaveUsingOracleBulkCopy", ex.ToString(), "3");
                throw;
            }

            return response;
        }

        /// <summary>
        /// Lee un parámetro de configuración (SP_REA_PARAM_CONFIG) del esquema de VIGP.
        /// Origen: QuotationDA.GetParamConfig del legado, que usa cnxStringOracleTIMEP (= INSUDB@VISUALTIME7).
        /// No se reutiliza QuotationDA.GetParamConfig de este repo porque allí cnxStringOracleTIMEP apunta a DBNCVL.
        /// </summary>
        /// <returns>El valor, o cadena vacía si no existe o hay error (igual que el legado).</returns>
        protected string GetParamConfig(string param)
        {
            var pData = new OracleParameter("P_SDATA", OracleDbType.Varchar2, 100, null, ParameterDirection.Output);
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_STYPE", OracleDbType.Varchar2, param, ParameterDirection.Input),
                pData
            };

            try
            {
                ExecuteVigp("SP_REA_PARAM_CONFIG", parameters, enuTypeExecute.ExecuteNonQuery);
                return pData.Value == null || pData.Value == DBNull.Value ? string.Empty : pData.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("GetParamConfig", ex.Message, "3");
                return string.Empty;
            }
        }

        // ---------------------------------------------------------------- Fechas

        /// <summary>
        /// Cultura con la que corría el legado (Web.config: globalization culture="es-MX", fechas dd/MM/yyyy).
        /// Este repo no fija cultura y el equipo puede estar en en-US: los textos de fecha que manda el front
        /// ("25/11/2026") se leen con esta cultura para no invertir día y mes ni fallar.
        /// </summary>
        protected static readonly CultureInfo LegacyCulture = CultureInfo.GetCultureInfo("es-MX");

        /// <summary>Equivalente a Convert.ToDateTime(texto) del legado. Lanza FormatException igual que el legado.</summary>
        protected static DateTime ParseLegacyDate(string value) => Convert.ToDateTime(value, LegacyCulture);

        /// <summary>
        /// Fecha de un parámetro OUT (OracleDate) con formato, sin pasar por texto (OracleDate.ToString depende de la sesión).
        /// Devuelve null si viene nula; el que llama decide qué hacer (en el legado, Convert.ToDateTime("null") lanza).
        /// </summary>
        protected static string FormatOutDate(object value, string format)
        {
            switch (value)
            {
                case OracleDate od when !od.IsNull:
                    return od.Value.ToString(format, CultureInfo.InvariantCulture);
                case DateTime dt:
                    return dt.ToString(format, CultureInfo.InvariantCulture);
                case OracleString os when !os.IsNull:
                    return ParseLegacyDate(os.Value).ToString(format, CultureInfo.InvariantCulture);
                default:
                    return null;
            }
        }

        // ---------------------------------------------------------------- Lectura de columnas

        protected static string GetString(DbDataReader reader, string column)
        {
            var value = reader[column];
            return value == DBNull.Value ? "" : value.ToString();
        }

        protected static int GetInt(DbDataReader reader, string column)
        {
            var value = reader[column];
            return value == DBNull.Value ? 0 : Convert.ToInt32(value);
        }

        protected static string GetDate(DbDataReader reader, string column, string format)
        {
            var value = reader[column];
            return value == DBNull.Value ? "" : Convert.ToDateTime(value).ToString(format);
        }
    }
}
