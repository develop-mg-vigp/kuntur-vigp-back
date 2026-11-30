using System;

namespace WSPlataforma.Util
{
    public static class OracleHelper
    {
        public static int ToInt32(object oracleValue)
        {
            if (oracleValue == null || oracleValue == DBNull.Value)
                return 0;

            // Manejar específicamente OracleDecimal de Oracle.ManagedDataAccess
            if (oracleValue is Oracle.ManagedDataAccess.Types.OracleDecimal oracleDecimal)
            {
                return oracleDecimal.ToInt32();
            }

            // Fallback para otros tipos
            return Convert.ToInt32(oracleValue);
        }

        public static string ToString(object oracleValue)
        {
            if (oracleValue == null || oracleValue == DBNull.Value)
                return string.Empty;

            return oracleValue.ToString();
        }
    }
}
