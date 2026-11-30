using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using WSPlataforma.SendNotifactionDevMente.Helper;

namespace WSPlataforma.SendNotifactionDevMente.Repository
{
    public class ConnectionBase
    {
        private static string strConexionOracle = null;
        private static string strConexionOracleVTime = null;

        private OracleConnection DataConnectionOracle = new OracleConnection(strConexionOracle);
        private OracleConnection DataConnectionOracleTIME = new OracleConnection(strConexionOracleVTime);

        public enum enuTypeDataBase
        {
            Oracle,
            OracleVTime
        }

        public enum enuTypeExecute
        {
            ExecuteNonQuery,
            ExecuteReader
        }

        public static DbParameterCollection ParamsCollectionResult;
        public ConnectionBase()
        {

            ConnectionBase.strConexionOracle = AppConfigServiceHelper.GetConnectionString("cnxStringOracle");
            DataConnectionOracle.ConnectionString = ConnectionBase.strConexionOracle;

            ConnectionBase.strConexionOracleVTime = AppConfigServiceHelper.GetConnectionString("cnxStringOracleTIMEP");
            DataConnectionOracleTIME.ConnectionString = ConnectionBase.strConexionOracleVTime;
        }

        protected DbConnection ConnectionGet(enuTypeDataBase typeDataBase = enuTypeDataBase.Oracle)
        {
            DbConnection DataConnection = null;
            switch (typeDataBase)
            {
                case enuTypeDataBase.Oracle:
                    DataConnection = DataConnectionOracle;
                    break;
                case enuTypeDataBase.OracleVTime:
                    DataConnection = DataConnectionOracleTIME;
                    break;
                default:
                    break;
            }
            return DataConnection;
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
            catch (Exception)
            {
                CloseConnection(DataConnection);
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

        protected DbDataReader ExecuteByStoredProcedureVT(string nameStore,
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

                CloseConnection(DataConnection);
                DataConnection.Open();

                if ((((cmdCommand.Parameters.Contains("C_TABLE") || cmdCommand.Parameters.Contains("C_TABLE_1") ||
                        cmdCommand.Parameters.Contains("C_TABLE_2") || cmdCommand.Parameters.Contains("C_TABLE_3"))
                    || IsOracleReader(cmdCommand))) && typeExecute == enuTypeExecute.ExecuteReader)
                {
                    myReader = cmdCommand.ExecuteReader(CommandBehavior.CloseConnection);
                    CloseConnection(DataConnection);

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
            catch (Exception)
            {
                CloseConnection(DataConnection);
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

                if (DataConnection.State == ConnectionState.Open)
                    DataConnection.Close();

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
                        cmdCommand.Connection.Close();
                        myReader = null;
                    }
                }
            }
            catch (Exception)
            {
                CloseConnection(DataConnection);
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
            catch (Exception)
            {
                CloseConnection(DataConnection);
            }

            return myReader;
        }

        /*protected void SaveUsingOracleBulkCopy(string destTableName, DataTable dt)
        {
            string connectionString = AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP");

            try
            {
                using (var connection = new Oracle.ManagedDataAccess.Client.OracleConnection(connectionString))
                {
                    //using (OracleTransaction tx = connection.BeginTransaction())
                    //{
                    //    tx.Commit();
                    //}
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
                    }
                    catch (Exception ex)
                    {
                        CloseConnection(connection);
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }*/

        protected void SaveUsingOracleBulkCopyTrx(string destTableName, DataTable dt)
        {
            string connectionString = AppConfigServiceHelper.GetConnectionString("cnxStringOracleTIMEP");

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
            catch (Exception)
            {
                throw;
            }
        }

        protected DbDataReader ExecuteByStoredProcedureVT_TRX(string nameStore,
               IEnumerable<DbParameter> parameters = null,
               DbConnection connection = null, DbTransaction trx = null,
               enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTime,
               enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            DbCommand cmdCommand = connection.CreateCommand();
            cmdCommand.Transaction = trx;
            cmdCommand.Connection = connection;

            cmdCommand.CommandText = nameStore;
            cmdCommand.CommandType = CommandType.StoredProcedure;

            if (parameters != null)
            {
                foreach (DbParameter parameter in parameters)
                {
                    cmdCommand.Parameters.Add(parameter);
                }
            }

            DbDataReader myReader;

            cmdCommand.ExecuteNonQuery();
            ParamsCollectionResult = cmdCommand.Parameters;
            myReader = null;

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
    }
}
