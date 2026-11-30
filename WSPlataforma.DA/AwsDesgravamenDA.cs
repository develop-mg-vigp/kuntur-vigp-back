using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WSPlataforma.Util;
using WSPlataforma.Entities.AwsDesgravamenModel.ViewModel;
using WSPlataforma.Entities.PreliminaryModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.DA
{
    public class AwsDesgravamenDA : ConnectionBase
    {
        public List<HorariosVM> getHorasList()
        {
            var parameters = new List<OracleParameter>();
            var suggests = new List<HorariosVM>();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "LIST_HORAS");

            DateTime fechaInicio;
            DateTime fechaFin;

            try
            {
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        var suggest = new HorariosVM();
                        suggest.NBRANCH = reader["NBRANCH"] == DBNull.Value ? 0 : Int32.Parse(reader["NBRANCH"].ToString());
                        suggest.SBRANCH = reader["SBRANCH"] == DBNull.Value ? "" : reader["SBRANCH"].ToString();
                        suggest.NPRODUCT = reader["NPRODUCT"] == DBNull.Value ? 0 : Int32.Parse(reader["NPRODUCT"].ToString());
                        suggest.SPRODUCT = reader["SPRODUCT"] == DBNull.Value ? "" : reader["SPRODUCT"].ToString();
                        suggest.NDIA = reader["NDIA"] == DBNull.Value ? 0 : Int32.Parse(reader["NDIA"].ToString());
                        suggest.SDIA = reader["SDIA"] == DBNull.Value ? "" : reader["SDIA"].ToString();
                        suggest.DHORA_INICIO = reader["DHORA_INICIO"] == DBNull.Value ? Convert.ToDateTime("") : Convert.ToDateTime(reader["DHORA_INICIO"]);
                        suggest.DHORA_FIN = reader["DHORA_FIN"] == DBNull.Value ? Convert.ToDateTime("") : Convert.ToDateTime(reader["DHORA_FIN"]);
                        suggest.HoraSiguienteDia = reader["NFLAG_DIA_SIG"] == DBNull.Value ? 0 : Int32.Parse(reader["NFLAG_DIA_SIG"].ToString());

                        suggest.horaIniList = suggest.DHORA_INICIO.ToString("HH:mm:ss").Substring(0,2);
                        suggest.minutoIniList = suggest.DHORA_INICIO.ToString("HH:mm:ss").Substring(3, 2);

                        suggest.horaFinList = suggest.DHORA_FIN.ToString("HH:mm:ss").Substring(0, 2);
                        suggest.minutoFinList = suggest.DHORA_FIN.ToString("HH:mm:ss").Substring(3, 2);
                        suggests.Add(suggest);
                    }
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetBranch", ex.ToString(), "3");
                throw;
            }

            return suggests;
        }
        public List<SimpleModelVM> GetBranch()
        {
            var parameters = new List<OracleParameter>();
            var suggests = new List<SimpleModelVM>();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "LIST_BRANCH");

            try
            {
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {//NBRANCH, SDESCRIPT
                        var suggest = new SimpleModelVM();
                        suggest.Id = reader["NBRANCH"] == DBNull.Value ? 0 : int.Parse(reader["NBRANCH"].ToString());
                        suggest.Description = reader["SDESCRIPT"] == DBNull.Value ? string.Empty : reader["SDESCRIPT"].ToString();

                        suggests.Add(suggest);
                    }
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetBranch", ex.ToString(), "3");
                throw;
            }

            return suggests;
        }

        public List<SimpleModelVM> GetDiaList()
        {
            var parameters = new List<OracleParameter>();
            var suggests = new List<SimpleModelVM>();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "LIST_DIA");

            try
            {
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {//NBRANCH, SDESCRIPT
                        var suggest = new SimpleModelVM();
                        suggest.Id = reader["NDIA"] == DBNull.Value ? 0 : int.Parse(reader["NDIA"].ToString());
                        suggest.Description = reader["SDESCRIPT"] == DBNull.Value ? string.Empty : reader["SDESCRIPT"].ToString();

                        suggests.Add(suggest);
                    }
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetBranch", ex.ToString(), "3");
                throw;
            }

            return suggests;
        }

        public List<SimpleModelVM> GetHoraList()
        {
            var parameters = new List<OracleParameter>();
            var suggests = new List<SimpleModelVM>();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "LIST_HORA");

            try
            {
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {//NBRANCH, SDESCRIPT
                        var suggest = new SimpleModelVM();
                        suggest.Id = reader["NHORA"] == DBNull.Value ? 0 : int.Parse(reader["NHORA"].ToString());
                        suggest.Description = reader["SDESCRIPT"] == DBNull.Value ? string.Empty : reader["SDESCRIPT"].ToString();

                        suggests.Add(suggest);
                    }
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetBranch", ex.ToString(), "3");
                throw;
            }

            return suggests;
        }

        public List<SimpleModelVM> getMinutoList()
        {
            var parameters = new List<OracleParameter>();
            var suggests = new List<SimpleModelVM>();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "LIST_MINUTOS");

            try
            {
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {//NBRANCH, SDESCRIPT
                        var suggest = new SimpleModelVM();
                        suggest.Id = reader["NMINUTO"] == DBNull.Value ? 0 : int.Parse(reader["NMINUTO"].ToString());
                        suggest.Description = reader["SDESCRIPT"] == DBNull.Value ? string.Empty : reader["SDESCRIPT"].ToString();

                        suggests.Add(suggest);
                    }
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetBranch", ex.ToString(), "3");
                throw;
            }

            return suggests;
        }

        public List<SimpleModelVM> GetProductsById(int nBranch)
        {
            var parameters = new List<OracleParameter>();
            var suggests = new List<SimpleModelVM>();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "LIST_PRODUCT");

            try
            {
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int64, nBranch, ParameterDirection.Input));
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {//NBRANCH, SDESCRIPT
                        var suggest = new SimpleModelVM();
                        suggest.Id = reader["NPRODUCT"] == DBNull.Value ? 0 : int.Parse(reader["NPRODUCT"].ToString());
                        suggest.Description = reader["SDESCRIPT"] == DBNull.Value ? string.Empty : reader["SDESCRIPT"].ToString();

                        suggests.Add(suggest);
                    }
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetProductsById", ex.ToString(), "3");
                throw;
            }

            return suggests;
        }

        public SimpleModelVM nuevoHorario(HorariosVM data)
        {
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "SP_INSERT_HORARIO");
            var rtrn = new SimpleModelVM();

            DateTime fechaBase = new DateTime(1, 1, 1);
            DateTime fechaHoraInicio = fechaBase.Add(TimeSpan.Parse(string.Concat(data.horaIniList, ":", data.minutoIniList)));
            DateTime fechaHoraFin = fechaBase.Add(TimeSpan.Parse(string.Concat(data.horaFinList, ":", data.minutoFinList)));

            try
            {

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.NBRANCH, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.NPRODUCT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NDIA", OracleDbType.Int64, data.NDIA, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DHORA_INICIO", OracleDbType.Date, fechaHoraInicio, ParameterDirection.Input));

                parameters.Add(new OracleParameter("P_DHORA_FIN", OracleDbType.Date, fechaHoraFin, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NFLAG_DIA_SIG", OracleDbType.Int32, data.HoraSiguienteDia, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int64, data.NUSERCODE, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NCOMMIT", OracleDbType.Int32, 1, ParameterDirection.Input));


                var SMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                var NCode = new OracleParameter("P_NCODIGO", OracleDbType.Int32, ParameterDirection.Output);

                parameters.Add(SMessage);
                parameters.Add(NCode);
                SMessage.Size = 4000;
                NCode.Size = 400;


                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                rtrn.Id = int.Parse(NCode.Value.ToString());
                rtrn.Description = SMessage.Value.ToString();
                return rtrn;


            }
            catch (Exception ex)
            {
                LogControl.save("SetListaPlanes", ex.ToString(), "3");
                //throw;
                rtrn.Id = 1;
                rtrn.Description = "error: "+ex;
                return rtrn;
            }
           
        }

        public SimpleModelVM actualizarHorario(HorariosVM data)
        {
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "SP_UPDATE_HORARIO");
            var rtrn = new SimpleModelVM();

            DateTime fechaBase = new DateTime(1, 1, 1);
            DateTime fechaHoraInicio = fechaBase.Add(TimeSpan.Parse(string.Concat(data.horaIniList, ":", data.minutoIniList)));
            DateTime fechaHoraFin = fechaBase.Add(TimeSpan.Parse(string.Concat(data.horaFinList, ":", data.minutoFinList)));

            try
            {

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.NBRANCH, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.NPRODUCT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NDIA", OracleDbType.Int64, data.NDIA, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DHORA_INICIO", OracleDbType.Date, fechaHoraInicio, ParameterDirection.Input));

                parameters.Add(new OracleParameter("P_DHORA_FIN", OracleDbType.Date, fechaHoraFin, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NFLAG_DIA_SIG", OracleDbType.Int32, data.HoraSiguienteDia, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int64, data.NUSERCODE, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NCOMMIT", OracleDbType.Int32, 1, ParameterDirection.Input));


                var SMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                var NCode = new OracleParameter("P_NCODIGO", OracleDbType.Int32, ParameterDirection.Output);

                parameters.Add(SMessage);
                parameters.Add(NCode);
                SMessage.Size = 4000;
                NCode.Size = 400;


                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                rtrn.Id = int.Parse(NCode.Value.ToString());
                rtrn.Description = SMessage.Value.ToString();
                return rtrn;


            }
            catch (Exception ex)
            {
                LogControl.save("SetListaPlanes", ex.ToString(), "3");
                //throw;
                rtrn.Id = 1;
                rtrn.Description = "error: " + ex;
                return rtrn;
            }

        }
        public SimpleModelVM getFacSuspendida(double NPOLICY)//INI <RQ2024-57 - 03/04/2024>
        {
            var suggests = new SimpleModelVM();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "SP_FAC_SUSPENDIDA");

            try
            {

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, NPOLICY, ParameterDirection.Input));

                var SMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                var NCode = new OracleParameter("P_NCODIGO", OracleDbType.Int32, ParameterDirection.Output);

                parameters.Add(SMessage);
                parameters.Add(NCode);
                SMessage.Size = 4000;
                NCode.Size = 400;


                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                suggests.Id = int.Parse(NCode.Value.ToString());
                suggests.Description = SMessage.Value.ToString();
                return suggests;


            }
            catch (Exception ex)
            {
                LogControl.save("SetListaPlanes", ex.ToString(), "3");
                //throw;
                suggests.Id = 1;
                suggests.Description = "error: " + ex;
                return suggests;
            }

        }

        public SimpleModelVM validarHorarioMigra(horaMigraVM data)
        {
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "SP_VALIDAR_HORA_MIGRA");
            var rtrn = new SimpleModelVM();

            try
            {

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, int.Parse(data.NPRODUCT), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, int.Parse(data.NPOLICY), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NRUC", OracleDbType.Varchar2, data.NRUC, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NBILL", OracleDbType.Int32, data.NBILL, ParameterDirection.Input));


                var SMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                var NCode = new OracleParameter("P_NCODIGO", OracleDbType.Int32, ParameterDirection.Output);

                parameters.Add(SMessage);
                parameters.Add(NCode);
                SMessage.Size = 4000;
                NCode.Size = 400;


                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                rtrn.Id = int.Parse(NCode.Value.ToString());
                rtrn.Description = SMessage.Value.ToString();
                return rtrn;


            }
            catch (Exception ex)
            {
                LogControl.save("SetListaPlanes", ex.ToString(), "3");
                //throw;
                rtrn.Id = 1;
                rtrn.Description = "error: " + ex;
                return rtrn;
            }

        }

        public SimpleModelVM BorrarHorario(int NBRANCH, int NPRODUCT, int NDIA)
        {
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "SP_DELETE_HORARIO");
            var rtrn = new SimpleModelVM();

            try
            {

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, NBRANCH, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, NPRODUCT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NDIA", OracleDbType.Int32, NDIA, ParameterDirection.Input));

                var SMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                var NCode = new OracleParameter("P_NCODIGO", OracleDbType.Int32, ParameterDirection.Output);

                parameters.Add(SMessage);
                parameters.Add(NCode);
                SMessage.Size = 4000;
                NCode.Size = 400;


                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                rtrn.Id = int.Parse(NCode.Value.ToString());
                rtrn.Description = SMessage.Value.ToString();
                return rtrn;

            }
            catch (Exception ex)
            {
                LogControl.save("SetListaPlanes", ex.ToString(), "3");
                //throw;
                rtrn.Id = 1;
                rtrn.Description = "error: " + ex;
                return rtrn;
            }

        }

        public SimpleModelVM newHorPol(newHoraPolVM data)
        {
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "SP_INSERT_HORARIO_NEW_POLIZA");
            var rtrn = new SimpleModelVM();

            var cont = 0;
            var ntime = 0;

            try
            {
                while (cont < 5)
                {
                    switch (cont)
                    {
                        case 0:
                            ntime = data.NLEER;
                            break;
                        case 1:
                            ntime = data.NVALIDAR;
                            break;
                        case 2:
                            ntime = data.NEMITIR;
                            break;
                        case 3:
                            ntime = data.NFACTURAR;
                            break;
                        default:
                            ntime = data.NTOTAL;
                            break;
                    }

                    var parameters = new List<OracleParameter>();
                    parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.NPRODUCT, ParameterDirection.Input));
                    parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, data.NPOLICY, ParameterDirection.Input));
                    parameters.Add(new OracleParameter("P_NPROCESS", OracleDbType.Int32, (cont+1), ParameterDirection.Input));
                    parameters.Add(new OracleParameter("P_NTIME", OracleDbType.Int32, ntime, ParameterDirection.Input));


                    var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                    
                  
                    cont++;
                }
                rtrn.Id = 0;
                rtrn.Description = "Nueva hora registrada";
                return rtrn;
            }
            catch (Exception ex)
            {
                LogControl.save("SetListaPlanes", ex.ToString(), "3");
                //throw;
                rtrn.Id = 1;
                rtrn.Description = "error: " + ex;
                return rtrn;
            }

        }

        public SimpModelVM verHorPol(newHoraPolVM data)
        {
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_HORARIO_MIGRACION_NUBE, "SP_LIST_HORA_POL");
            //List<SimpModelVM> rtrn = new List<SimpModelVM>();
            SimpModelVM suggests = new SimpModelVM();
            suggests.detHora = new List<SimpModelVM.detHoraPolVM>();
            try
            {

                var parameters = new List<OracleParameter>();
                parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.NPRODUCT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, data.NPOLICY, ParameterDirection.Input));

                var SMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                var NCode = new OracleParameter("P_NCODIGO", OracleDbType.Int32, ParameterDirection.Output);
                
                parameters.Add(SMessage);
                parameters.Add(NCode);
                SMessage.Size = 4000;
                NCode.Size = 400;
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                var reader = (OracleDataReader)this.ExecuteByStoredProcedureVT(procedure, parameters);

                while (reader.Read())
                {
                    var suggest = new SimpModelVM.detHoraPolVM();
                    suggest.NPROCESS = reader["NPROCESS"] == DBNull.Value ? 0 : int.Parse(reader["NPROCESS"].ToString());
                    suggest.NTIME = reader["NTIME"] == DBNull.Value ? 0 : int.Parse(reader["NTIME"].ToString());

                    suggests.detHora.Add(suggest);
                }

                reader.Close();

                suggests.Id = int.Parse(NCode.Value.ToString());
                suggests.Description = SMessage.Value.ToString();
                //rtrn.Add(suggests);
                return suggests;
            }
            catch (Exception ex)
            {
                LogControl.save("SetListaPlanes", ex.ToString(), "3");
                //throw;
                suggests.Id = 1;
                suggests.Description = "error: " + ex;
                return suggests;
            }

        }




        public SimpModelVM SaveUsingOracleBulkCopy(DataTable dt)
        {

            SimpModelVM Respuesta = new SimpModelVM();

            var resultPackage = new SalidaTramaBaseVM() { P_COD_ERR = "0" };
            var tblNameList = new string[] { "TBL_AWS_CARGA_TRAMA" };

            try
            {
                foreach (var tblName in tblNameList)
                {
                    if (resultPackage.P_COD_ERR == "0")
                    {
                        resultPackage = this.SaveUsingOracleBulkCopy(tblName, dt);
                    }
                }
            }
            catch (Exception ex)
            {
                resultPackage.P_COD_ERR = "1";
                resultPackage.P_MESSAGE = ex.ToString();
                LogControl.save("SaveUsingOracleBulkCopy", ex.ToString(), "3");
            }

            //OBTIENE LA GRILLA PARA LLENAOD DE DATOS DESPUES DEL VOLCADO
            if (resultPackage.P_COD_ERR == "0")
            {
                Respuesta.Description = "Volcado correcto";
                Respuesta.Id = 0;
            }
            else
            {
                Respuesta.Description = "PROBLEMAS EN EL VOLCADO DEL ARCHIVO EXCEL, POR FAVOR COMUNICARSE CON SD";
                Respuesta.Id = 1;
            }

            return Respuesta;
        }
    }
}

