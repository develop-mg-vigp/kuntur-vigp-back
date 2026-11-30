using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.PrintPolicyPDF
{
    public class PrintPolicyDA : ConnectionBase
    {
        public List<PrintPathsVM> GetPathsPrint(dynamic NCOD_CONDICIONADO, int nidheaderproc = 0)
        {
            var sPackageJobs = ProcedureName.pkg_CargaMasivaPD + ".REA_PATHS";

            List<OracleParameter> parameter = new List<OracleParameter>();
            List<PrintPathsVM> response = new List<PrintPathsVM>();

            try
            {
                parameter.Add(new OracleParameter("P_NCOD_CONDICIONADO", OracleDbType.Double, NCOD_CONDICIONADO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("C_CURSOR", OracleDbType.RefCursor, ParameterDirection.Output));
                parameter.Add(new OracleParameter("P_NIDHEADERPROC", OracleDbType.Double, nidheaderproc, ParameterDirection.Input));
                using (OracleDataReader dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageJobs, "C_CURSOR", parameter))
                {
                    response = dr.ReadRowsList<PrintPathsVM>();
                    ELog.CloseConnection(dr);
                }
            }
            catch (Exception)
            {
                throw;
            }

            return response;
        }
    }
}
