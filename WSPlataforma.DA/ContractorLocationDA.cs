using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.BindingModel;
using WSPlataforma.Entities.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class ContractorLocationDA : ConnectionBase
    {
        public ResponseVM GetContractorLocationList(string contractorId, Int32 limitPerPage, Int32 pageNumber)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            ResponseVM resultPackage = new ResponseVM();
            List<ContractorLocationForTableVM> lista = new List<ContractorLocationForTableVM>();
            string storedProcedureName = ProcedureName.pkg_SedesCliente + ".SEL_CLIENTLOCATIONLIST";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Char, contractorId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NLIMITPERPAGE", OracleDbType.Int32, limitPerPage, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAGENUM", OracleDbType.Varchar2, pageNumber, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, resultPackage.GENERICLIST, ParameterDirection.Output);
                OracleParameter NTOTALROWS = new OracleParameter("NTOTALROWS", OracleDbType.Int32, resultPackage.P_SMESSAGE, ParameterDirection.Output);

                NTOTALROWS.Size = 4000;

                parameter.Add(C_TABLE);
                parameter.Add(NTOTALROWS);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    ContractorLocationForTableVM item = new ContractorLocationForTableVM();
                    item.Id = Convert.ToInt32(odr["NIDCLIENTLOCATION"]);
                    item.Type = odr["CLIENTLOCATIONTTYPE"].ToString();
                    item.Description = odr["SDESCRIPTION"].ToString();
                    item.IdActivity = odr["NCOD_CIUU"].ToString();
                    item.IdTechnical = odr["NTECHNICALACTIVITY"].ToString();
                    item.Activity = odr["SDESC_ACTIVIDAD"].ToString();
                    item.EconomicActivity = odr["SDESC_CIUU"].ToString();
                    item.Delimiter = odr["SDELIMITER"].ToString();
                    item.Departament = odr["NPROVINCE"].ToString();
                    item.Province = odr["NLOCAL"].ToString();
                    item.Municipality = odr["NMUNICIPALITY"].ToString();

                    item.DistrictName = odr["NOMBRE_DISTRITO"].ToString();
                    item.ProvinceName = odr["NOMBRE_PROVINCIA"].ToString();
                    item.DepartmentName = odr["NOMBRE_DEPARTAMENTO"].ToString();
                    item.Address = odr["DIRECCION"].ToString();

                    if (odr["SSTATE"].ToString().Trim() == "1") item.State = "Activo";
                    else if (odr["SSTATE"].ToString().Trim() == "2") item.State = "Inactivo";

                    lista.Add(item);
                }

                //ELog.CloseConnection(odr);

                resultPackage.GENERICLIST = lista;
                resultPackage.P_NTOTALROWS = Convert.ToInt32(NTOTALROWS.Value.ToString());
            }
            catch (Exception ex)
            {
                LogControl.save("GetContractorLocationList", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }

        public ResponseVM UpdateContractorLocation(ContractorLocationBM contractorLocation)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            ResponseVM response = new ResponseVM();
            string storedProcedureName = ProcedureName.pkg_SedesCliente + ".INS_CLIENTLOCATION";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_ACTION", OracleDbType.Char, contractorLocation.Action, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Int32, contractorLocation.Id, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SIDCLIENTLOCATIONTYPE", OracleDbType.Char, contractorLocation.TypeId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SDESCRIPTION", OracleDbType.Char, contractorLocation.Description, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_CIUU", OracleDbType.Char, contractorLocation.EconomicActivityId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSTATREGT", OracleDbType.Char, contractorLocation.StateId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Char, contractorLocation.ContractorId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDEPARTMENT", OracleDbType.Int32, contractorLocation.DepartmentId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPROVINCE", OracleDbType.Int32, contractorLocation.ProvinceId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDISTRICT", OracleDbType.Int32, contractorLocation.DistrictId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SSTREET", OracleDbType.Char, contractorLocation.Address, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, contractorLocation.UserCode, ParameterDirection.Input));
                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, response.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, response.P_SMESSAGE, ParameterDirection.Output);
                OracleParameter P_SIDCLGENERATED = new OracleParameter("P_SIDCLGENERATED", OracleDbType.Char, response.P_RESULT, ParameterDirection.Output);
                P_SIDCLGENERATED.Size = 25;
                P_NCODE.Size = 4000;
                P_SMESSAGE.Size = 4000;
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);
                parameter.Add(P_SIDCLGENERATED);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                response.P_RESULT = P_SIDCLGENERATED.Value.ToString().Trim();
            }
            catch (Exception ex)
            {
                LogControl.save("UpdateContractorLocation", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public ResponseVM DeleteContact(Int32 contactId, Int32 userCode)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            ResponseVM response = new ResponseVM();
            string storedProcedureName = ProcedureName.pkg_SedesCliente + ".ELIM_CLIENTLOCATIONCONTACT";
            OracleDataReader odr = null;
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NIDCLIENTLOCATIONCONTACT", OracleDbType.Int32, contactId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, userCode, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, response.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, response.P_SMESSAGE, ParameterDirection.Output);
                P_NCODE.Size = 4000;
                P_SMESSAGE.Size = 4000;
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_SMESSAGE.Value.ToString().Trim();

            }
            catch (Exception ex)
            {
                LogControl.save("DeleteContact", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public ResponseVM GetSuggestedLocationType(string contractorId, Int32 userCode) // 1:error , 2: crear sucursal, 3: crear principal
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            ResponseVM resultPackage = new ResponseVM();
            string storedProcedureName = ProcedureName.pkg_SedesCliente + ".SEL_SUGGESTEDLOCATIONTYPE";
            OracleDataReader odr = null;
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Char, contractorId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, userCode, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, resultPackage.GENERICLIST, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Char, resultPackage.P_SMESSAGE, ParameterDirection.Output);

                P_SMESSAGE.Size = 4000;
                P_NCODE.Size = 4000;
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                resultPackage.P_SMESSAGE = P_SMESSAGE.Value.ToString().Trim();
            }
            catch (Exception ex)
            {
                LogControl.save("GetSuggestedLocationType", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }
    }
}
