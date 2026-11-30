using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Util
{
    public class ConnectionBase
    {
        private static string strConexionOracle;
        private static string strConexionOracleVTime;
        private static string strConexionOracleVTimeQA;
        private static string strConexionOracleOnlineDB;
        private static string strConexionOracleINMOB;
        private static string strConexionOracleINMOB_OI;
        private static string strConexionOracleRENTAS;

        public enum enuTypeDataBase
        {
            Oracle,
            OracleVTime,
            OracleVTimeQA,
            OracleOnlineDB,
            OracleINMOBILIARIA,
            OracleINMOBILIARIA_OI,
            OracleRENTAS
        }

        public enum enuTypeExecute
        {
            ExecuteNonQuery,
            ExecuteReader
        }

        public static DbParameterCollection ParamsCollectionResult;

        public ConnectionBase()
        {
            // Inicializa las cadenas de conexión solo si aún no han sido cargadas
            strConexionOracle ??= AppConfigHelper.GetConnectionString("cnxStringOracle");
            strConexionOracleVTime ??= AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");
            strConexionOracleVTimeQA ??= AppConfigHelper.GetConnectionString("cnxStringOracleQA");
            strConexionOracleOnlineDB ??= AppConfigHelper.GetConnectionString("cnxStringOracleOnlineDB");
            strConexionOracleRENTAS ??= AppConfigHelper.GetConnectionString("cnxStringOracleRENTAS");
            strConexionOracleINMOB ??= AppConfigHelper.GetConnectionString("cnxStringOracleINMOB");
            strConexionOracleINMOB_OI ??= AppConfigHelper.GetConnectionString("cnxStringOracleINMOB_OI");
        }

        /// <summary>
        /// Retorna siempre una nueva instancia de conexión desde el pool de Oracle.
        /// Previene errores de concurrencia (ORA-50001) entre hilos HTTP y Background Workers.
        /// </summary>
        protected DbConnection ConnectionGet(enuTypeDataBase typeDataBase = enuTypeDataBase.Oracle)
        {
            return typeDataBase switch
            {
                enuTypeDataBase.Oracle => new OracleConnection(strConexionOracle),
                enuTypeDataBase.OracleVTime => new OracleConnection(strConexionOracleVTime),
                enuTypeDataBase.OracleVTimeQA => new OracleConnection(strConexionOracleVTimeQA),
                enuTypeDataBase.OracleOnlineDB => new OracleConnection(strConexionOracleOnlineDB),
                enuTypeDataBase.OracleINMOBILIARIA => new OracleConnection(strConexionOracleINMOB),
                enuTypeDataBase.OracleINMOBILIARIA_OI => new OracleConnection(strConexionOracleINMOB_OI),
                enuTypeDataBase.OracleRENTAS => new OracleConnection(strConexionOracleRENTAS),
                _ => throw new ArgumentException($"Tipo de base de datos no soportado: {typeDataBase}")
            };
        }

        protected DbDataReader ExecuteByStoredProcedure(string nameStore,
                IEnumerable<DbParameter> parameters = null,
                enuTypeDataBase typeDataBase = enuTypeDataBase.Oracle,
                enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                CloseConnection(DataConnection);
                DataConnection.Open();

                if (((cmdCommand.Parameters.Contains("C_TABLE") || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ParamsCollectionResult = cmdCommand.Parameters;
                    CloseConnection(DataConnection);
                    cmdCommand.Dispose();
                    myReader = null;
                }
            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedure", ex.ToString(), "3");
                throw;
            }

            return myReader;
        }

        private void CloseConnection(DbConnection dataConnection)
        {
            if (dataConnection != null)
            {
                if (dataConnection.State == ConnectionState.Open)
                {
                    dataConnection.Close();
                    //dataConnection.Dispose();
                }
            }
        }

        protected DbDataReader ExecuteByStoredProcedureInmo(string nameStore,
               IEnumerable<DbParameter> parameters = null,
               enuTypeDataBase typeDataBase = enuTypeDataBase.OracleINMOBILIARIA,
               enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                CloseConnection(DataConnection);
                DataConnection.Open();

                if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                        cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                    || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ParamsCollectionResult = cmdCommand.Parameters;
                    CloseConnection(DataConnection);
                    cmdCommand.Dispose();
                    myReader = null;
                }

            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedureVT", ex.ToString(), "3");
                throw;
            }

            return myReader;
        }

        protected DbDataReader ExecuteByStoredProcedureInmo_OI(string nameStore,
                IEnumerable<DbParameter> parameters = null,
                enuTypeDataBase typeDataBase = enuTypeDataBase.OracleINMOBILIARIA_OI,
                enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                CloseConnection(DataConnection);
                DataConnection.Open();

                if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                        cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                    || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ParamsCollectionResult = cmdCommand.Parameters;
                    CloseConnection(DataConnection);
                    cmdCommand.Dispose();
                    myReader = null;
                }

            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedureVT", ex.ToString(), "3");
                throw;
            }

            return myReader;
        }

        protected DbDataReader ExecuteByStoredProcedureVT(string nameStore,
        IEnumerable<DbParameter> parameters = null,
        enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTime,
        enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);

            if (DataConnection == null)
            {
                throw new InvalidOperationException($"No se pudo obtener la conexión para {typeDataBase}.");
            }

            try
            {
                if (DataConnection.State != ConnectionState.Open)
                {
                    DataConnection.Open();
                }

                DbCommand cmdCommand = DataConnection.CreateCommand();
                cmdCommand.CommandText = nameStore;
                cmdCommand.CommandType = CommandType.StoredProcedure;

                if (cmdCommand is Oracle.ManagedDataAccess.Client.OracleCommand oraCmd)
                {
                    oraCmd.BindByName = true;
                }

                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        if (parameter != null)
                        {
                            parameter.Value ??= DBNull.Value;
                            cmdCommand.Parameters.Add(parameter);
                        }
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                        cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                    || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ConvertOracleClobsToString(cmdCommand);
                    ParamsCollectionResult = cmdCommand.Parameters;

                    CloseConnection(DataConnection);
                    cmdCommand.Dispose();
                    myReader = null;
                }

                return myReader;
            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedureVT", ex.ToString(), "3");
                throw;
            }
        }

        protected DbDataReader ExecuteByStoredProcedureVTQA(string nameStore,
        IEnumerable<DbParameter> parameters = null,
        enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTimeQA,
        enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                CloseConnection(DataConnection);
                DataConnection.Open();

                if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                        cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                    || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ConvertOracleClobsToString(cmdCommand);
                    ParamsCollectionResult = cmdCommand.Parameters;
                    CloseConnection(DataConnection);
                    cmdCommand.Dispose();
                    myReader = null;
                }

            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedureVT", ex.ToString(), "3");
                throw;
            }
            finally
            {
                //CloseConnection(DataConnection);
            }

            return myReader;
        }

        protected DbDataReader ExecuteByStoredProcedureOnlineDB(string nameStore,
                IEnumerable<DbParameter> parameters = null,
                enuTypeDataBase typeDataBase = enuTypeDataBase.OracleOnlineDB,
                enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                CloseConnection(DataConnection);
                DataConnection.Open();

                if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                        cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                    || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ParamsCollectionResult = cmdCommand.Parameters;
                    CloseConnection(DataConnection);
                    cmdCommand.Dispose();
                    myReader = null;
                }

            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedureOnlineDB", ex.ToString(), "3");
                throw;
            }

            return myReader;
        }

        protected DbDataReader ExecuteByStoredProcedureRentas(string nameStore,
                IEnumerable<DbParameter> parameters = null,
                enuTypeDataBase typeDataBase = enuTypeDataBase.OracleRENTAS,
                enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                CloseConnection(DataConnection);
                DataConnection.Open();

                if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                        cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                    || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ParamsCollectionResult = cmdCommand.Parameters;
                    CloseConnection(DataConnection);
                    cmdCommand.Dispose();
                    myReader = null;
                }

            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedureRentas", ex.ToString(), "3");


                throw;
            }

            return myReader;
        }

        protected DbDataReader ExecuteByStoredProcedureVTD(string nameStore,
                IEnumerable<DbParameter> parameters = null,
                enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTime,
                enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                foreach (DbParameter parameter in parameters)
                {
                    cmdCommand.Parameters.Add(parameter);
                }
            }

            OracleParameterNormalizer.Normalize(cmdCommand);

            CloseConnection(DataConnection);
            DataConnection.Open();

            if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                    cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
            {
                myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
            }
            else
            {
                cmdCommand.ExecuteNonQuery();
                ParamsCollectionResult = cmdCommand.Parameters;
                CloseConnection(DataConnection);
                cmdCommand.Dispose();
                myReader = null;
            }

            return myReader;
        }

        protected DbDataReader ExecuteByStoredProcedureVT(string nameStore, string[] nameCursor,
                IEnumerable<DbParameter> parameters = null,
                enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTime,
                enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                CloseConnection(DataConnection);
                DataConnection.Open();

                for (int i = 0; i < nameCursor.Length; i++)
                {
                    if (((cmdCommand.Parameters.Contains(nameCursor[i]) || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                    {
                        myReader = cmdCommand.ExecuteReader(CommandBehavior.Default);
                    }
                    else
                    {
                        cmdCommand.ExecuteNonQuery();
                        ParamsCollectionResult = cmdCommand.Parameters;
                        CloseConnection(DataConnection);
                        cmdCommand.Dispose();
                        myReader = null;
                    }
                }
            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedureVT", ex.ToString(), "3");
                throw;
            }

            return myReader;
        }

        protected DbDataReader ExecuteByStoredProcedureVT(string nameStore, string nameCursor,
                IEnumerable<DbParameter> parameters = null,
                enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTime,
                enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                CloseConnection(DataConnection);
                DataConnection.Open();

                if (((cmdCommand.Parameters.Contains(nameCursor) || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);

                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ParamsCollectionResult = cmdCommand.Parameters;
                    CloseConnection(DataConnection);
                    cmdCommand.Dispose();
                    myReader = null;
                }

            }
            catch (Exception ex)
            {
                CloseConnection(DataConnection);
                LogControl.save("ExecuteByStoredProcedureVT", ex.ToString(), "3");
                throw;
            }

            return myReader;
        }

        protected SalidaTramaBaseVM SaveUsingOracleBulkCopy(string destTableName, DataTable dt)
        {
            var response = new SalidaTramaBaseVM();
            string connectionString = AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var connection = new Oracle.ManagedDataAccess.Client.OracleConnection(connectionString))
                {
                    try
                    {
                        CloseConnection(connection);
                        connection.Open();

                        using (var bulkCopy = new Oracle.ManagedDataAccess.Client.OracleBulkCopy(connection, Oracle.ManagedDataAccess.Client.OracleBulkCopyOptions.UseInternalTransaction))
                        {
                            bulkCopy.DestinationTableName = destTableName;
                            bulkCopy.BulkCopyTimeout = 600;
                            bulkCopy.WriteToServer(dt);
                        }

                        response.P_COD_ERR = "0";
                        response.P_MESSAGE = "Se hizo la inserci�n correctamente";
                    }
                    catch (Exception ex)
                    {
                        response.P_COD_ERR = "1";
                        response.P_MESSAGE = ex.Message + " " + destTableName;
                        LogControl.save("SaveUsingOracleBulkCopy", ex.ToString(), "3");
                    }
                    finally
                    {
                        CloseConnection(connection);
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

        //Adicionamos validacion de trama para vg - Angelica
        /*protected SalidaTramaBaseVM SaveUsingOracleBulkLoadSurcharges(string destTableName, DataTable dt)
        {
            var response = new SalidaTramaBaseVM();
            string connectionString = AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var connection = new Oracle.ManagedDataAccess.Client.OracleConnection(connectionString))
                {
                    try
                    {
                        CloseConnection(connection);
                        connection.Open();

                        using (var bulkCopy = new Oracle.ManagedDataAccess.Client.OracleBulkCopy(connection, Oracle.ManagedDataAccess.Client.OracleBulkCopyOptions.UseInternalTransaction))
                        {
                            bulkCopy.DestinationTableName = destTableName;
                            bulkCopy.BulkCopyTimeout = 600;
                            bulkCopy.WriteToServer(dt);
                        }

                        CloseConnection(connection);

                        response.P_COD_ERR = "0";
                        response.P_MESSAGE = "Se hizo la inserci�n correctamente";
                    }
                    catch (Exception ex)
                    {
                        response.P_COD_ERR = "1";
                        response.P_MESSAGE = ex.Message + " " + destTableName;
                        CloseConnection(connection);
                        LogControl.save("SaveUsingOracleBulkLoadSurcharges", ex.ToString(), "3");
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("SaveUsingOracleBulkLoadSurcharges", ex.ToString(), "3");
                throw ex;
            }

            return response;
        }*/
        //Adicionamos validacion de trama para vg - Angelica

        /*protected void SaveUsingOracleBulkCopyTrx(string destTableName, DataTable dt)
        {
            string connectionString = AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var connection = new Oracle.ManagedDataAccess.Client.OracleConnection(connectionString))
                {
                    using (OracleTransaction tx = connection.BeginTransaction())
                    {
                        CloseConnection(connection);
                        connection.Open();
                        using (var bulkCopy = new Oracle.ManagedDataAccess.Client.OracleBulkCopy(connection, Oracle.ManagedDataAccess.Client.OracleBulkCopyOptions.UseInternalTransaction))
                        {
                            bulkCopy.DestinationTableName = destTableName;
                            bulkCopy.BulkCopyTimeout = 600;
                            bulkCopy.WriteToServer(dt);
                        }

                        tx.Commit();
                        CloseConnection(connection);
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("SaveUsingOracleBulkCopyTrx", ex.ToString(), "3");
                throw ex;
            }
        }*/

        protected DbDataReader ExecuteByStoredProcedureVT_TRX(string nameStore,
               IEnumerable<DbParameter> parameters = null,
               DbConnection connection = null, DbTransaction trx = null,
               enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTime,
               enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbCommand cmdCommand = connection.CreateCommand();
            cmdCommand.Transaction = trx;
            cmdCommand.Connection = connection;

            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {
                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                        cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                    || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader();
                }
                else
                {
                    cmdCommand.ExecuteNonQuery();
                    ParamsCollectionResult = cmdCommand.Parameters;
                    myReader = null;
                }
            }
            catch (Exception ex)
            {
                CloseConnection(connection);
                if (trx != null) trx.Dispose();
                LogControl.save("ExecuteByStoredProcedureVT_TRX", ex.ToString(), "3");
                throw;
            }

            return myReader;
        }

        /// <summary>
        /// RQ2017-014001 EFITEC-VSR
        /// </summary>
        /// <param name="cmdCommand"></param>
        /// <returns></returns>
        private bool IsOracleReader(DbCommand cmdCommand)
        {
            bool isOracleReader = false;
            foreach (DbParameter item in cmdCommand.Parameters)
            {
                if (item is OracleParameter)
                {
                    if ((item as OracleParameter).OracleDbType == OracleDbType.RefCursor)
                    {
                        isOracleReader = true;
                        break;
                    }
                }
            }
            return isOracleReader;
        }

        protected DbDataReader ExecuteByStoredProcedureVTCursores(string nameStore, string[] nameCursor,
        IEnumerable<DbParameter> parameters = null,
        enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTime,
        enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbDataReader myReader = null;
            DbConnection DataConnection = ConnectionGet(typeDataBase);
            DbCommand cmdCommand = DataConnection.CreateCommand();
            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            try
            {

                if (parameters != null)
                {
                    foreach (DbParameter parameter in parameters)
                    {
                        cmdCommand.Parameters.Add(parameter);
                    }
                }

                OracleParameterNormalizer.Normalize(cmdCommand);

                if (DataConnection.State == ConnectionState.Open)
                    DataConnection.Close();

                DataConnection.Open();

                myReader = cmdCommand.ExecuteReader(CommandBehavior.Default);
            }
            catch (Exception)
            {
                if (DataConnection != null)
                    DataConnection.Close();
                throw;
            }

            return myReader;
        }

        protected SalidaTramaBaseVM SaveUsingOracleBulkCopyInmo(string destTableName, DataTable dt)
        {
            var response = new SalidaTramaBaseVM();
            string connectionString = AppConfigHelper.GetConnectionString("cnxStringOracleINMOB");

            try
            {
                using (var connection = new Oracle.ManagedDataAccess.Client.OracleConnection(connectionString))
                {
                    try
                    {
                        CloseConnection(connection);
                        connection.Open();

                        using (var bulkCopy = new Oracle.ManagedDataAccess.Client.OracleBulkCopy(connection, Oracle.ManagedDataAccess.Client.OracleBulkCopyOptions.UseInternalTransaction))
                        {
                            bulkCopy.DestinationTableName = destTableName;
                            bulkCopy.BulkCopyTimeout = 600;
                            bulkCopy.WriteToServer(dt);
                        }

                        CloseConnection(connection);

                        response.P_COD_ERR = "0";
                        response.P_MESSAGE = "Se hizo la inserci�n correctamente";
                    }
                    catch (Exception ex)
                    {
                        response.P_COD_ERR = "1";
                        response.P_MESSAGE = ex.Message + " " + destTableName;
                        CloseConnection(connection);
                        LogControl.save("SaveUsingOracleBulkCopy", ex.ToString(), "3");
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

        private void ConvertOracleClobsToString(DbCommand cmdCommand)
        {
            try
            {
                if (cmdCommand is OracleCommand oracleCmd)
                {
                    foreach (OracleParameter param in oracleCmd.Parameters)
                    {
                        if (param.OracleDbType == OracleDbType.Clob &&
                            (param.Direction == ParameterDirection.Output || param.Direction == ParameterDirection.InputOutput))
                        {
                            if (param.Value is OracleClob clob && !clob.IsNull)
                            {
                                param.Value = clob.Value;
                            }
                            else
                            {
                                param.Value = string.Empty;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("ConvertOracleClobsToString", ex.ToString(), "3");
            }
        }
    }
}


