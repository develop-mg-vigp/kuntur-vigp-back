using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using WSPlataforma.Entities.IntermediaryModel.ViewModel;
using WSPlataforma.Entities.ProspectModel.BindingModel;
using WSPlataforma.Entities.ProspectModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Acceso a datos de prospectos VIGP (paquete PKG_PD_PROSPECTS y, para dirección, PKG_BDU_CLIENTE).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/ProspectDA.cs
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros, tipos y manejo de errores (incluidos los casos
    /// en que el legado se traga la excepción y devuelve el objeto vacío). Solo cambia el ejecutor:
    /// ExecuteByStoredProcedureVT → <see cref="VidaInversionDABase.ExecuteVigp"/>.
    /// </remarks>
    public class ProspectDA : VidaInversionDABase
    {
        private readonly VigpEmailService _emailService;

        public ProspectDA(VigpEmailService emailService)
        {
            _emailService = emailService;
        }

        // =====================================================================
        // Bandeja
        // =====================================================================

        /// <summary>
        /// Lista los prospectos según filtros y perfil del usuario.
        /// Origen: ProspectDA.GetProspects (SP PKG_PD_PROSPECTS.REA_PROSPECTS).
        /// </summary>
        public List<ListProspectVM> GetProspects(ProspectClientBM data)
        {
            var list = new List<ListProspectVM>();
            string storedProcedureName = ProcedureName.pkg_Prospect + ".REA_PROSPECTS";
            OracleDataReader odr = null;

            var parameter = new List<OracleParameter>
            {
                //INPUT
                new OracleParameter("P_NCHANNEL", OracleDbType.Int64, data.P_NCHANNEL, ParameterDirection.Input),
                new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.P_NPRODUCT, ParameterDirection.Input),
                new OracleParameter("P_NTYPE_CLIENT", OracleDbType.Int32, data.P_NTYPE_CLIENT, ParameterDirection.Input),
                new OracleParameter("P_NTYPE_DOCUMENT", OracleDbType.Int32, data.P_NTYPE_DOCUMENT, ParameterDirection.Input),
                new OracleParameter("P_SNUMBER_DOCUMENT", OracleDbType.Varchar2, data.P_SNUMBER_DOCUMENT, ParameterDirection.Input),
                new OracleParameter("P_SNAMES", OracleDbType.Varchar2, data.P_SNAMES, ParameterDirection.Input),
                new OracleParameter("P_SLASTNAME", OracleDbType.Varchar2, data.P_SLASTNAME, ParameterDirection.Input),
                new OracleParameter("P_SLASTNAME2", OracleDbType.Varchar2, data.P_SLASTNAME2, ParameterDirection.Input),
                new OracleParameter("P_SUSERNAME", OracleDbType.Varchar2, data.P_SUSERNAME, ParameterDirection.Input),
                new OracleParameter("P_NPROFILE", OracleDbType.Varchar2, data.P_NPROFILE, ParameterDirection.Input),
                new OracleParameter("P_NIDUSER", OracleDbType.Varchar2, data.P_NIDUSER, ParameterDirection.Input),
                new OracleParameter("P_NADVISER", OracleDbType.Int64, data.P_NADVISER, ParameterDirection.Input),
                new OracleParameter("P_NSUPERVISOR", OracleDbType.Int64, data.P_NSUPERVISOR, ParameterDirection.Input),
                new OracleParameter("P_NBOSS", OracleDbType.Int64, data.P_NBOSS, ParameterDirection.Input),
                //OUTPUT
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameter);

                while (odr.Read())
                {
                    list.Add(new ListProspectVM
                    {
                        ID_PROSPECT = GetInt(odr, "NID_PROSPECT"),
                        DOC_CONTRACTOR = GetString(odr, "DOC_IDENTIDAD_CONTRATANTE"),
                        NAME_CONTRACTOR = GetString(odr, "NOMBRE_DEL_CONTRATANTE"),
                        DOC_INSURED = GetString(odr, "DOC_IDENTIDAD_ASEGURADO"),
                        NAME_INSURED = GetString(odr, "NOMBRE_ASEGURADO"),
                        UPDATE_DATE = GetDate(odr, "FECHA_ACTUALIZACION", "dd/MM/yyyy HH:mm"),
                        ASESOR_COMERCIAL = GetString(odr, "ASESOR_COMERCIAL"),
                        NINTERMED = GetString(odr, "NINTERMED"),
                        /* INI VIGP 17112025*/
                        NRIESGON = GetInt(odr, "NRIESGON"),
                        NESTADO_RIESGON = GetInt(odr, "NESTADO_RIESGON"),
                        NRIESGON_INSU = GetInt(odr, "NRIESGON_INSU"),
                        NESTADO_RIESGON_INSU = GetInt(odr, "NESTADO_RIESGON_INSU"),
                        NIDECON_CONT = GetInt(odr, "NIDECON_CONT"),
                        NIDECON_INSU = GetInt(odr, "NIDECON_INSU"),
                        NWC_CONT = GetInt(odr, "NWC_CONT"),
                        NWC_INSU = GetInt(odr, "NWC_INSU"),
                        /* FIN VIGP 17112025 */
                    });
                }
            }
            catch (Exception ex)
            {
                // Paridad con el legado: se registra el error y se devuelve la lista vacía.
                LogControl.save("GetProspects", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return list;
        }

        /// <summary>Prospecto por id. Origen: ProspectDA.GetProspectById (SP PKG_PD_PROSPECTS.SEARCH_PROSPECT).</summary>
        public ListProspectVM GetProspectById(ProspectClientBM data)
        {
            var response = new ListProspectVM();
            string storedProcedureName = ProcedureName.pkg_Prospect + ".SEARCH_PROSPECT";
            OracleDataReader odr = null;

            var parameter = new List<OracleParameter>
            {
                new OracleParameter("P_NID_PROSPECT", OracleDbType.Int32, data.P_NID_PROSPECT, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameter);

                while (odr.Read())
                {
                    response.ID_PROSPECT = GetInt(odr, "NID_PROSPECT");
                    response.NID_ASCON = GetString(odr, "NID_ASCON");

                    response.DOC_CONTRACTOR = GetString(odr, "DOC_IDENTIDAD_CONTRATANTE");
                    response.NAME_CONTRACTOR = GetString(odr, "NOMBRE_DEL_CONTRATANTE");
                    response.TYPE_DOC_CONTRACTOR = GetString(odr, "TYPE_DOC_CONTRATANTE");

                    response.DOC_INSURED = GetString(odr, "DOC_IDENTIDAD_ASEGURADO").TrimEnd();
                    response.NAME_INSURED = GetString(odr, "NOMBRE_ASEGURADO");
                    response.TYPE_DOC_INSURED = GetString(odr, "TYPE_DOC_ASEGURADO");

                    response.NRIESGON = GetInt(odr, "NRIESGON");
                    response.NESTADO_RIESGON = GetInt(odr, "NESTADO_RIESGON");
                    response.NRIESGON_INSU = GetInt(odr, "NRIESGON_INSU");
                    response.NESTADO_RIESGON_INSU = GetInt(odr, "NESTADO_RIESGON_INSU");

                    response.NIDECON_CONT = GetInt(odr, "NIDECON_CONT");
                    response.NIDECON_INSU = GetInt(odr, "NIDECON_INSU");
                    response.NWC_CONT = GetInt(odr, "NWC_CONT");
                    response.NWC_INSU = GetInt(odr, "NWC_INSU");
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetProspectById", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Prospecto asociado a una cotización.
        /// Origen: ProspectDA.SearchProspectQuotation (SP PKG_PD_PROSPECTS.SEARCH_PROSPECT_QUOTATION).
        /// </summary>
        public ListProspectVM SearchProspectQuotation(ProspectClientBM data)
        {
            var response = new ListProspectVM();
            string storedProcedureName = ProcedureName.pkg_Prospect + ".SEARCH_PROSPECT_QUOTATION";
            OracleDataReader odr = null;

            var parameter = new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameter);

                while (odr.Read())
                {
                    response.ID_PROSPECT = GetInt(odr, "NID_PROSPECT");
                    response.NID_ASCON = GetString(odr, "NID_ASCON");
                    response.TYPE_DOC_CONTRACTOR = GetString(odr, "TYPE_DOC_CONTRATANTE");
                    response.DOC_CONTRACTOR = GetString(odr, "DOC_IDENTIDAD_CONTRATANTE");
                    response.DOCUMENTO_CONTRATANTE = GetString(odr, "DOCUMENTO_CONTRATANTE");
                    response.NAME_CONTRACTOR = GetString(odr, "NOMBRE_DEL_CONTRATANTE");
                    response.TYPE_DOC_INSURED = GetString(odr, "TYPE_DOC_ASEGURADO");
                    response.DOC_INSURED = GetString(odr, "DOC_IDENTIDAD_ASEGURADO").TrimEnd();
                    response.NAME_INSURED = GetString(odr, "NOMBRE_ASEGURADO");
                    response.SRELATION = GetString(odr, "SRELATION"); // VIGP - KAFG 13 / 03 / 2025
                }
            }
            catch (Exception ex)
            {
                LogControl.save("SearchProspectQuotation", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Jerarquía comercial (combos asesor / supervisor / jefe)
        // =====================================================================

        /// <summary>Origen: ProspectDA.GetAsesorVIGP (SP PKG_PD_PROSPECTS.SP_OBTENER_DATOS_ASESOR_COMERCIAL).</summary>
        public List<IntermediaryVM> GetAsesorVIGP(ProspectClientBM data)
        {
            return GetHierarchy("GetAsesorVIGP", "SP_OBTENER_DATOS_ASESOR_COMERCIAL", "ASESOR", data);
        }

        /// <summary>Origen: ProspectDA.GetSupervisorVIGP (SP PKG_PD_PROSPECTS.SP_OBTENER_DATOS_SUPERVISOR).</summary>
        public List<IntermediaryVM> GetSupervisorVIGP(ProspectClientBM data)
        {
            return GetHierarchy("GetSupervisorVIGP", "SP_OBTENER_DATOS_SUPERVISOR", "SUPERVISOR", data);
        }

        /// <summary>Origen: ProspectDA.GetJefeVIGP (SP PKG_PD_PROSPECTS.SP_OBTENER_DATOS_JEFE_VENTAS).</summary>
        public List<IntermediaryVM> GetJefeVIGP(ProspectClientBM data)
        {
            return GetHierarchy("GetJefeVIGP", "SP_OBTENER_DATOS_JEFE_VENTAS", "JEFE", data);
        }

        /// <summary>
        /// Los tres SPs de jerarquía tienen la misma firma (P_NFILTER, P_NIDUSERA, C_TABLE) y devuelven
        /// NIDUSER + una columna con el nombre. En el legado eran tres métodos idénticos salvo por esos nombres.
        /// </summary>
        private List<IntermediaryVM> GetHierarchy(string logName, string spName, string nameColumn, ProspectClientBM data)
        {
            var response = new List<IntermediaryVM>();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_Prospect, spName);
            OracleDataReader odr = null;

            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NFILTER", OracleDbType.Int64, data.P_NFILTER, ParameterDirection.Input),
                new OracleParameter("P_NIDUSERA", OracleDbType.Int64, data.P_NIDUSERA, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);
                while (odr.Read())
                {
                    response.Add(new IntermediaryVM
                    {
                        Id = odr["NIDUSER"] == DBNull.Value ? 0 : Convert.ToInt64(odr["NIDUSER"]),
                        Name = GetString(odr, nameColumn).Trim()
                    });
                }
            }
            catch (Exception ex)
            {
                LogControl.save(logName, ex.ToString(), "3");
                response = new List<IntermediaryVM>();
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Alta y consulta de prospecto
        // =====================================================================

        /// <summary>
        /// Registra el prospecto: 1 fila = solo contratante; 2 filas = contratante + asegurado.
        /// Si se graba bien, envía el correo de registro negativo cuando corresponde.
        /// Origen: ProspectDA.InsertProspect (SP PKG_PD_PROSPECTS.SP_INSERT_PROSPECT_VIGP).
        /// </summary>
        public async Task<ResponseVM> InsertProspect(List<ProspectClientBM> data)
        {
            var entities = new ResponseVM();
            var nidProspect = 0;
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_Prospect, "SP_INSERT_PROSPECT_VIGP");
            OracleDataReader odr = null;

            try
            {
                if (data == null || (data.Count != 1 && data.Count != 2))
                {
                    entities.P_NCODE = 1;
                    entities.P_SMESSAGE = "Númer incorrecto de filas";
                    return entities;
                }

                var contractor = data[0];
                var insured = data.Count == 2 ? data[1] : null;
                var parameters = new List<OracleParameter>();

                // Contratante
                // Paridad: el legado usa Int16 en estos 3 parámetros cuando solo viene el contratante, e Int32 cuando vienen ambos.
                var smallIntType = insured == null ? OracleDbType.Int16 : OracleDbType.Int32;
                parameters.Add(new OracleParameter("P_NCHANNEL_CONTRACTOR", OracleDbType.Int32, contractor.P_NCHANNEL, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NBRANCH_CONTRACTOR", OracleDbType.Int32, contractor.P_NBRANCH, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT_CONTRACTOR", OracleDbType.Int32, contractor.P_NPRODUCT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SCLIENT_CONTRACTOR", OracleDbType.NVarchar2, contractor.P_SCLIENT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NTYPE_CLIENT_CONTRACTOR", OracleDbType.Int32, contractor.P_NTYPE_CLIENT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NTYPE_DOCUMENT_CONTRACTOR", OracleDbType.Int32, contractor.P_NTYPE_DOCUMENT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SNUMBER_DOCUMENT_CONTRACTOR", OracleDbType.NVarchar2, contractor.P_SNUMBER_DOCUMENT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SNAMES_CONTRACTOR", OracleDbType.NVarchar2, contractor.P_SNAMES, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME_CONTRACTOR", OracleDbType.NVarchar2, contractor.P_SLASTNAME, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME2_CONTRACTOR", OracleDbType.NVarchar2, contractor.P_SLASTNAME2, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DDATEBIRTHDAY_CONTRACTOR", OracleDbType.Date, contractor.P_DDATEBIRTHDAY.ToString("dd/MM/yyyy"), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_SEX_CONTRACTOR", smallIntType, contractor.P_NID_SEX, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_EXECUTIVE_C_CONTRACTOR", smallIntType, contractor.P_NID_EXECUTIVE_C, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_STATE_D_CONTRACTOR", OracleDbType.Int32, contractor.P_NID_STATE_D, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_NATION_CONTRACTOR", OracleDbType.Int32, contractor.P_NID_NATION, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SCELLPHONE_CONTRACTOR", OracleDbType.NVarchar2, contractor.P_SCELLPHONE, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SEMAIL_CONTRACTOR", OracleDbType.NVarchar2, contractor.P_SEMAIL, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SADDRESS_CONTRACTOR", OracleDbType.NVarchar2, contractor.P_SADDRESS, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_DPTO_CONTRACTOR", OracleDbType.Int32, contractor.P_NID_DPTO, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_PROV_CONTRACTOR", smallIntType, contractor.P_NID_PROV, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_DIST_CONTRACTOR", OracleDbType.Int32, contractor.P_NID_DIST, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NREG_NEGATIVE_CONTRACTOR", OracleDbType.Int32, contractor.P_NREG_NEGATIVE, ParameterDirection.Input)); /*VIGP 17112025*/
                parameters.Add(new OracleParameter("P_NIDECON_CONTRACTOR", OracleDbType.Int32, contractor.P_NIDECON, ParameterDirection.Input)); /*VIGP 17112025*/
                parameters.Add(new OracleParameter("P_WC_CONTRACTOR", OracleDbType.Int32, contractor.P_WC, ParameterDirection.Input)); /*VIGP 17112025*/
                parameters.Add(new OracleParameter("P_OBSERVED_CONTRACTOR", OracleDbType.Int32, contractor.P_OBSERVED, ParameterDirection.Input)); /*VIGP 17112025*/
                parameters.Add(new OracleParameter("P_NID_ASCON_CONTRACTOR", OracleDbType.Int32, contractor.P_NID_ASCON, ParameterDirection.Input)); // ASEGURADO ES LA MISMA PERSONA QUE CONTRATA EL SEGURO
                parameters.Add(new OracleParameter("P_SUSERNAME", OracleDbType.NVarchar2, contractor.P_SUSERNAME, ParameterDirection.Input));

                // Asegurado (null si solo viene el contratante)
                parameters.Add(new OracleParameter("P_NCHANNEL_INSURED", OracleDbType.Int32, insured?.P_NCHANNEL, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NBRANCH_INSURED", OracleDbType.Int32, insured?.P_NBRANCH, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NPRODUCT_INSURED", insured == null ? OracleDbType.Int32 : OracleDbType.Int16, insured?.P_NPRODUCT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SCLIENT_INSURED", OracleDbType.NVarchar2, insured?.P_SCLIENT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NTYPE_CLIENT_INSURED", OracleDbType.Int32, insured?.P_NTYPE_CLIENT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NTYPE_DOCUMENT_INSURED", OracleDbType.Int32, insured?.P_NTYPE_DOCUMENT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SNUMBER_DOCUMENT_INSURED", OracleDbType.NVarchar2, insured?.P_SNUMBER_DOCUMENT, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SNAMES_INSURED", OracleDbType.NVarchar2, insured?.P_SNAMES, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME_INSURED", OracleDbType.NVarchar2, insured?.P_SLASTNAME, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLASTNAME2_INSURED", OracleDbType.NVarchar2, insured?.P_SLASTNAME2, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_DDATEBIRTHDAY_INSURED", OracleDbType.Date, insured?.P_DDATEBIRTHDAY.ToString("dd/MM/yyyy"), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_SEX_INSURED", OracleDbType.Int32, insured?.P_NID_SEX, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_EXECUTIVE_C_INSURED", OracleDbType.Int32, insured?.P_NID_EXECUTIVE_C, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_STATE_D_INSURED", OracleDbType.Int32, insured?.P_NID_STATE_D, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_NATION_INSURED", OracleDbType.Int32, insured?.P_NID_NATION, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SCELLPHONE_INSURED", OracleDbType.NVarchar2, insured?.P_SCELLPHONE, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SEMAIL_INSURED", OracleDbType.NVarchar2, insured?.P_SEMAIL, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SADDRESS_INSURED", OracleDbType.NVarchar2, insured?.P_SADDRESS, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_DPTO_INSURED", OracleDbType.Int32, insured?.P_NID_DPTO, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_PROV_INSURED", OracleDbType.Int32, insured?.P_NID_PROV, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_DIST_INSURED", OracleDbType.Int32, insured?.P_NID_DIST, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NREG_NEGATIVE_INSURED", OracleDbType.Int32, insured?.P_NREG_NEGATIVE, ParameterDirection.Input)); /*VIGP 17112025*/
                parameters.Add(new OracleParameter("P_NIDECON_INSURED", OracleDbType.Int32, insured?.P_NIDECON, ParameterDirection.Input)); /*VIGP 17112025*/
                parameters.Add(new OracleParameter("P_WC_INSURED", OracleDbType.Int32, insured?.P_WC, ParameterDirection.Input)); /*VIGP 17112025*/
                parameters.Add(new OracleParameter("P_OBSERVED_INSURED", OracleDbType.Int32, insured?.P_OBSERVED, ParameterDirection.Input)); /*VIGP 17112025*/
                parameters.Add(new OracleParameter("P_NID_ASCON_INSURED", OracleDbType.Int32, insured?.P_NID_ASCON, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SRELATION", OracleDbType.NVarchar2, insured?.P_SRELATION, ParameterDirection.Input));

                parameters.Add(new OracleParameter("P_USER", OracleDbType.Int32, contractor.P_USER, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_REG_CONTRACTOR", OracleDbType.Int32, contractor.P_REG_CONTRACTOR, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_REG_INSURED", OracleDbType.Int32, contractor.P_REG_INSURED, ParameterDirection.Input));

                // PARA PROCESO DE ACTUALIZAR LA DATA DEL ASEGURADO EN LA COTIZACION
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, contractor.P_NID_COTIZACION, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_PROC", OracleDbType.NVarchar2, contractor.P_NID_PROC, ParameterDirection.Input));

                var P_NID_PROSPECT = new OracleParameter("P_NID_PROSPECT", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                parameters.Add(P_NID_PROSPECT);
                parameters.Add(P_NCODE);
                parameters.Add(P_SMESSAGE);

                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);

                nidProspect = Convert.ToInt32(P_NID_PROSPECT.Value.ToString());
                entities.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                entities.P_SMESSAGE = P_SMESSAGE.Value.ToString();

                /*INI VIGP 17112025*/
                if (entities.P_NCODE == 0)
                {
                    LogControl.save("NotificacionRegistroNegativo", "Preparando envio email - Prospecto ID: " + nidProspect, "2");
                    await SendNotificacionRN(nidProspect, contractor.P_SUSERNAME);
                }
                /*FIN VIGP 17112025*/
            }
            catch (Exception ex)
            {
                // El legado registra con este nombre (copiado de otro método); se mantiene para no romper búsquedas en los logs.
                LogControl.save("GetPolicyTransactionAllList", ex.ToString(), "3");
                entities.P_NCODE = 1;
                entities.P_SMESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return entities;
        }

        /// <summary>
        /// Lee los datos del prospecto recién creado y, si hay alertas (IDECON, World Check o registro negativo),
        /// envía el correo a los destinatarios configurados.
        /// Origen: ProspectDA.sendNotificacionRN (SP PKG_PV_SEND_MAIL.GET_DATA_NOTIFICACION_RN).
        /// </summary>
        public async Task<bool> SendNotificacionRN(int nidProspect, string userName)
        {
            string procedure = string.Format("{0}.{1}", ProcedureName.pkg_SendEmail, "GET_DATA_NOTIFICACION_RN");
            OracleDataReader odr = null;
            var dataNotificacion = new NotificacionRN();

            OracleParameter Out(string name, OracleDbType type = OracleDbType.Varchar2) =>
                new OracleParameter(name, type, ParameterDirection.Output) { Size = 400 };

            var P_NAME_CONT = Out("P_NAME_CONT");
            var P_TYPEDOC_CONT = Out("P_TYPEDOC_CONT");
            var P_NUMDOC_CONT = Out("P_NUMDOC_CONT");
            var P_IDECON_CONT = Out("P_IDECON_CONT");
            var P_WC_CONT = Out("P_WC_CONT");
            var P_RN_CONT = Out("P_RN_CONT");
            var P_NID_ASCON = Out("P_NID_ASCON", OracleDbType.Int32);
            var P_NAME_INSU = Out("P_NAME_INSU");
            var P_TYPEDOC_INSU = Out("P_TYPEDOC_INSU");
            var P_NUMDOC_INSU = Out("P_NUMDOC_INSU");
            var P_IDECON_INSU = Out("P_IDECON_INSU");
            var P_WC_INSU = Out("P_WC_INSU");
            var P_RN_INSU = Out("P_RN_INSU");
            var P_NAME_ASESOR = Out("P_NAME_ASESOR");
            var P_CURRENT_DATE = Out("P_CURRENT_DATE");
            var P_EMAIL_FROM = Out("P_EMAIL_FROM");

            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_PROSPECT", OracleDbType.Int64, nidProspect, ParameterDirection.Input),
                new OracleParameter("P_USERNAME", OracleDbType.Varchar2, userName, ParameterDirection.Input),
                P_NAME_CONT, P_TYPEDOC_CONT, P_NUMDOC_CONT, P_IDECON_CONT, P_WC_CONT, P_RN_CONT, P_NID_ASCON,
                P_NAME_INSU, P_TYPEDOC_INSU, P_NUMDOC_INSU, P_IDECON_INSU, P_WC_INSU, P_RN_INSU,
                P_NAME_ASESOR, P_CURRENT_DATE, P_EMAIL_FROM,
                new OracleParameter("P_EMAILS", OracleDbType.RefCursor, 4000, null, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);

                dataNotificacion.NAME_CONT = P_NAME_CONT.Value?.ToString();
                dataNotificacion.TYPEDOC_CONT = P_TYPEDOC_CONT.Value?.ToString();
                dataNotificacion.NUMDOC_CONT = P_NUMDOC_CONT.Value?.ToString();
                dataNotificacion.IDECON_CONT = P_IDECON_CONT.Value?.ToString();
                dataNotificacion.WC_CONT = P_WC_CONT.Value?.ToString();
                dataNotificacion.RN_CONT = P_RN_CONT.Value?.ToString();
                dataNotificacion.NID_ASCON = P_NID_ASCON.Value != null ? Convert.ToInt32(P_NID_ASCON.Value.ToString()) : 0;
                dataNotificacion.NAME_INSU = P_NAME_INSU.Value?.ToString();
                dataNotificacion.TYPEDOC_INSU = P_TYPEDOC_INSU.Value?.ToString();
                dataNotificacion.NUMDOC_INSU = P_NUMDOC_INSU.Value?.ToString();
                dataNotificacion.IDECON_INSU = P_IDECON_INSU.Value?.ToString();
                dataNotificacion.WC_INSU = P_WC_INSU.Value?.ToString();
                dataNotificacion.RN_INSU = P_RN_INSU.Value?.ToString();
                dataNotificacion.NAME_ASESOR = P_NAME_ASESOR.Value?.ToString();
                dataNotificacion.CURRENT_DATE = P_CURRENT_DATE.Value?.ToString();
                dataNotificacion.EMAIL_FROM = P_EMAIL_FROM.Value?.ToString();

                var emailList = new List<string>();
                if (odr != null)
                {
                    while (odr.Read())
                    {
                        emailList.Add(odr["SEMAIL"].ToString());
                    }
                }

                LogControl.save("NotificacionRegistroNegativo", "DATA-JSON para envio de correo: " + JsonHelper.Serialize(dataNotificacion), "2");

                bool alertaContratante = dataNotificacion.IDECON_CONT == "SI" || dataNotificacion.RN_CONT == "SI" || dataNotificacion.WC_CONT == "SI";
                bool alertaAsegurado = dataNotificacion.NID_ASCON == 0
                    && (dataNotificacion.RN_INSU == "SI" || dataNotificacion.IDECON_INSU == "SI" || dataNotificacion.WC_INSU == "SI");

                if (alertaContratante || alertaAsegurado)
                {
                    return await _emailService.SendNotificationNegativeRecordEmail(dataNotificacion, emailList);
                }

                return false;
            }
            catch (Exception ex)
            {
                LogControl.save("NotificacionRegistroNegativo", $"Error general en SendNotificacionRN: {ex.Message}\nStack Trace: {ex.StackTrace}", "3");
                return false;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        /// <summary>
        /// Busca si el documento ya existe como prospecto y devuelve su estado de cumplimiento.
        /// Origen: ProspectDA.ConsultProspect (SP PKG_PD_PROSPECTS.SP_CONSULT_PROSPECT_VIGP).
        /// </summary>
        public ConsultProspectVM ConsultProspect(ConsultProspectBM data)
        {
            var entities = new ConsultProspectVM();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_Prospect, "SP_CONSULT_PROSPECT_VIGP");
            OracleDataReader odr = null;

            var P_NID_ASCON = new OracleParameter("P_NID_ASCON", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_NTYPE_DOCUMENT = new OracleParameter("P_NTYPE_DOCUMENT", OracleDbType.Int32, 10, null, ParameterDirection.Output);
            var P_SNUMBER_DOCUMENT_INSURED = new OracleParameter("P_SNUMBER_DOCUMENT_INSURED", OracleDbType.Varchar2, 40, null, ParameterDirection.Output);
            var P_SRELATION = new OracleParameter("P_SRELATION", OracleDbType.Varchar2, 3, null, ParameterDirection.Output);
            /*INI VIGP 17112025*/
            var P_NTYPE_DOCUMENT_CONT = new OracleParameter("P_NTYPE_DOCUMENT_CONT", OracleDbType.Int32, 10, null, ParameterDirection.Output);
            var P_SNUMBER_DOCUMENT_CONT = new OracleParameter("P_SNUMBER_DOCUMENT_CONT", OracleDbType.Varchar2, 40, null, ParameterDirection.Output);
            var P_NRIESGON_CONT = new OracleParameter("P_NRIESGON_CONT", OracleDbType.Int32, 3, null, ParameterDirection.Output);
            var P_NIDECON_CONT = new OracleParameter("P_NIDECON_CONT", OracleDbType.Int32, 3, null, ParameterDirection.Output);
            var P_WCHECK_CONT = new OracleParameter("P_WCHECK_CONT", OracleDbType.Int32, 3, null, ParameterDirection.Output);
            var P_NESTADO_RIESGON_CONT = new OracleParameter("P_NESTADO_RIESGON_CONT", OracleDbType.Int32, 3, null, ParameterDirection.Output);
            var P_NRIESGON_INSU = new OracleParameter("P_NRIESGON_INSU", OracleDbType.Int32, 3, null, ParameterDirection.Output);
            var P_NIDECON_INSU = new OracleParameter("P_NIDECON_INSU", OracleDbType.Int32, 3, null, ParameterDirection.Output);
            var P_WCHECK_INSU = new OracleParameter("P_WCHECK_INSU", OracleDbType.Int32, 3, null, ParameterDirection.Output);
            var P_NESTADO_RIESGON_INSU = new OracleParameter("P_NESTADO_RIESGON_INSU", OracleDbType.Int32, 3, null, ParameterDirection.Output);
            /*FIN VIGP 17112025*/
            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);

            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_SNUMBER_DOCUMENT", OracleDbType.NVarchar2, data.P_SNUMBER_DOCUMENT, ParameterDirection.Input),
                new OracleParameter("P_NTYPE_CLIENT", OracleDbType.Int16, data.P_NTYPE_CLIENT, ParameterDirection.Input),
                P_NID_ASCON, P_NTYPE_DOCUMENT, P_SNUMBER_DOCUMENT_INSURED, P_SRELATION,
                P_NTYPE_DOCUMENT_CONT, P_SNUMBER_DOCUMENT_CONT, P_NRIESGON_CONT, P_NIDECON_CONT, P_WCHECK_CONT, P_NESTADO_RIESGON_CONT,
                P_NRIESGON_INSU, P_NIDECON_INSU, P_WCHECK_INSU, P_NESTADO_RIESGON_INSU,
                P_NCODE, P_SMESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);

                // Paridad: el orden de asignación es el del legado; si un OUT llega nulo, Convert lanza y
                // el objeto se devuelve con lo asignado hasta ese punto.
                entities.P_NID_ASCON = Convert.ToInt32(P_NID_ASCON.Value.ToString());
                entities.P_NTYPE_DOCUMENT = Convert.ToInt32(P_NTYPE_DOCUMENT.Value.ToString());
                entities.P_SNUMBER_DOCUMENT_INSURED = P_SNUMBER_DOCUMENT_INSURED.Value.ToString().Trim();
                entities.P_SRELATION = P_SRELATION.Value.ToString();
                /*INI VIGP 17112025*/
                entities.P_NTYPE_DOCUMENT_CONT = Convert.ToInt32(P_NTYPE_DOCUMENT_CONT.Value.ToString());
                entities.P_SNUMBER_DOCUMENT_CONT = P_SNUMBER_DOCUMENT_CONT.Value.ToString().Trim();
                entities.P_NRIESGON_CONT = Convert.ToInt32(P_NRIESGON_CONT.Value.ToString());
                entities.P_NIDECON_CONT = Convert.ToInt32(P_NIDECON_CONT.Value.ToString());
                entities.P_WCHECK_CONT = Convert.ToInt32(P_WCHECK_CONT.Value.ToString());
                entities.P_NESTADO_RIESGON_CONT = Convert.ToInt32(P_NESTADO_RIESGON_CONT.Value.ToString());
                entities.P_NRIESGON_INSU = Convert.ToInt32(P_NRIESGON_INSU.Value.ToString());
                entities.P_NIDECON_INSU = Convert.ToInt32(P_NIDECON_INSU.Value.ToString());
                entities.P_WCHECK_INSU = Convert.ToInt32(P_WCHECK_INSU.Value.ToString());
                entities.P_NESTADO_RIESGON_INSU = Convert.ToInt32(P_NESTADO_RIESGON_INSU.Value.ToString());
                /*FIN VIGP 17112025*/
                entities.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                entities.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("ConsultProspect", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return entities;
        }

        /// <summary>
        /// Datos complementarios del cliente (ocupación, FATCA, sujeto obligado, socios).
        /// Origen: ProspectDA.ConsultDataComplementary (SP PKG_PD_PROSPECTS.SP_CONSULT_DATA_COMPLEMENTARY_VIGP).
        /// </summary>
        public ConsultDataComplementaryVM ConsultDataComplementary(ConsultDataComplementaryBM data)
        {
            var entities = new ConsultDataComplementaryVM();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_Prospect, "SP_CONSULT_DATA_COMPLEMENTARY_VIGP");
            OracleDataReader odr = null;

            var P_NOCCUPATION = new OracleParameter("P_NOCCUPATION", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_NNATUSA = new OracleParameter("P_NNATUSA", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_NCONPARGC = new OracleParameter("P_NCONPARGC", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_NOFISTRI = new OracleParameter("P_NOFISTRI", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_NOBLIGATED_SUBJECT = new OracleParameter("P_NOBLIGATED_SUBJECT", OracleDbType.Int32, 4000, null, ParameterDirection.Output);  // VIGP-KAFG 02/04/2025
            var P_NCALIDAD_SOCIO = new OracleParameter("P_NCALIDAD_SOCIO", OracleDbType.Int32, 4000, null, ParameterDirection.Output);  // VIGP-KAFG 02/04/2025
            var P_NTYPE_DOCUMENT = new OracleParameter("P_NTYPE_DOCUMENT", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SNUMBER_DOCUMENT_INSURED = new OracleParameter("P_SNUMBER_DOCUMENT_INSURED", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
            var P_SCENTRO_TRABAJO = new OracleParameter("P_SCENTRO_TRABAJO", OracleDbType.Varchar2, 250, null, ParameterDirection.Output); // VIGP-KAFG 08/07/2025
            var P_SCARGO = new OracleParameter("P_SCARGO", OracleDbType.Varchar2, 250, null, ParameterDirection.Output); // VIGP-KAFG 08/07/2025
            var C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output); // VIGP-KAFG 10/07/2025
            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);

            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_SNUMBER_DOCUMENT", OracleDbType.NVarchar2, data.P_SNUMBER_DOCUMENT, ParameterDirection.Input),
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION.HasValue ? (object)data.P_NID_COTIZACION.Value : DBNull.Value, ParameterDirection.Input),  // VIGP-KAFG 02/04/2025
                new OracleParameter("P_NID_PROSPECT", OracleDbType.Int32, data.P_NID_PROSPECT.HasValue ? (object)data.P_NID_PROSPECT.Value : DBNull.Value, ParameterDirection.Input),  // VIGP-KAFG 04/04/2025
                new OracleParameter("P_NTYPE_CLIENT", OracleDbType.Int32, data.P_NTYPE_CLIENT, ParameterDirection.Input),  // VIGP-KAFG 04/04/2025
                P_NOCCUPATION, P_NNATUSA, P_NCONPARGC, P_NOFISTRI, P_NOBLIGATED_SUBJECT, P_NCALIDAD_SOCIO,
                P_NTYPE_DOCUMENT, P_SNUMBER_DOCUMENT_INSURED, P_SCENTRO_TRABAJO, P_SCARGO, C_TABLE,
                P_NCODE, P_SMESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);

                if (odr.HasRows)
                {
                    var societarios = new List<Societario>();
                    while (odr.Read())
                    {
                        societarios.Add(new Societario
                        {
                            SROL = GetString(odr, "SROL"),
                            SRAZON_SOCIAL = GetString(odr, "SRAZON_SOCIAL"),
                            SRUC = GetString(odr, "SRUC"),
                            NPORCENTAJE = odr["NPORCENTAJE"] == DBNull.Value ? 0m : Convert.ToDecimal(odr["NPORCENTAJE"].ToString())
                        });
                    }
                    entities.P_SOCIETARIOS = societarios;
                }

                entities.P_NOCCUPATION = Convert.ToInt32(P_NOCCUPATION.Value.ToString());
                entities.P_NNATUSA = Convert.ToInt32(P_NNATUSA.Value.ToString());
                entities.P_NCONPARGC = Convert.ToInt32(P_NCONPARGC.Value.ToString());
                entities.P_NOFISTRI = Convert.ToInt32(P_NOFISTRI.Value.ToString());
                entities.P_NOBLIGATED_SUBJECT = Convert.ToInt32(P_NOBLIGATED_SUBJECT.Value.ToString());  // VIGP-KAFG 02/04/2025
                entities.P_NCALIDAD_SOCIO = Convert.ToInt32(P_NCALIDAD_SOCIO.Value.ToString());  // VIGP-KAFG 10/07/2025
                entities.P_NTYPE_DOCUMENT = Convert.ToInt32(P_NTYPE_DOCUMENT.Value.ToString());
                entities.P_SNUMBER_DOCUMENT_INSURED = P_SNUMBER_DOCUMENT_INSURED.Value.ToString();
                entities.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                entities.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                entities.P_SCENTRO_TRABAJO = P_SCENTRO_TRABAJO.Value.ToString();
                entities.P_SCARGO = P_SCARGO.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("ConsultDataComplementary", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return entities;
        }

        /// <summary>
        /// Valida si el documento ya pertenece a otro intermediario.
        /// Origen: ProspectDA.ValidateClientProspect (SP PKG_PD_PROSPECTS.SP_VALIDATE_INTERMED_PROSPECT).
        /// </summary>
        public ResponseVM ValidateClientProspect(ProspectClientBM data)
        {
            var entities = new ResponseVM();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_Prospect, "SP_VALIDATE_INTERMED_PROSPECT");
            OracleDataReader odr = null;

            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_SDOCUMENT", OracleDbType.Varchar2, 100, data.P_SNUMBER_DOCUMENT, ParameterDirection.Input),
                new OracleParameter("P_NTYPCLIENTDOC", OracleDbType.Int16, data.P_NTYPE_DOCUMENT, ParameterDirection.Input),
                new OracleParameter("P_SUSERNAME", OracleDbType.Varchar2, data.P_SUSERNAME, ParameterDirection.Input),
                new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, data.P_NBRANCH, ParameterDirection.Input),
                new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, data.P_NPRODUCT, ParameterDirection.Input),
                new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, data.P_NIDUSER, ParameterDirection.Input),
                P_NCODE, P_SMESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);
                entities.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                entities.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                entities.P_NCODE = 1;
                entities.P_SMESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return entities;
        }

        /// <summary>
        /// Aprueba o rechaza el registro negativo de un prospecto.
        /// Origen: ProspectDA.ApproveNegativeRecord (SP PKG_PD_PROSPECTS.SP_APPROVE_NEGATIVE_RECORD).
        /// </summary>
        public ResponseVM ApproveNegativeRecord(ApproveRegNegBM data)
        {
            var response = new ResponseVM();
            string storedProcedureName = ProcedureName.pkg_Prospect + ".SP_APPROVE_NEGATIVE_RECORD";
            OracleDataReader odr = null;

            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_PROSPECT", OracleDbType.Int32, data.P_NID_PROSPECT, ParameterDirection.Input),
                new OracleParameter("P_NESTADO_RIESGON", OracleDbType.Int32, data.P_NESTADO_RIESGON, ParameterDirection.Input),
                new OracleParameter("P_COMENTARIO", OracleDbType.NVarchar2, data.P_COMENTARIO, ParameterDirection.Input),
                P_NCODE, P_MESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(storedProcedureName, parameters);
                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_SMESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("ApproveNegativeRecord", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Dirección, feriados e intermediarios
        // =====================================================================

        /// <summary>
        /// Graba la dirección del cliente en la BDU.
        /// Origen: ProspectDA.SaveDirectionClient (SP PKG_BDU_CLIENTE.SP_INS_DIRECCION, paquete compartido).
        /// </summary>
        public ResponseVM SaveDirectionClient(ProspectClientAddressBM data)
        {
            var entities = new ResponseVM();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_BDUCliente, "SP_INS_DIRECCION");
            OracleDataReader odr = null;

            // El SP tiene ~60 parámetros; la pantalla solo informa estos. El resto va en nulo, como en el legado.
            OracleParameter In(string name, object value) =>
                new OracleParameter(name, OracleDbType.NVarchar2, value ?? DBNull.Value, ParameterDirection.Input);
            OracleParameter Null(string name) => In(name, DBNull.Value);

            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.NVarchar2, 4000, null, ParameterDirection.Output);

            // El orden es el del legado (Oracle enlaza por posición salvo que BindByName esté activo).
            var parameters = new List<OracleParameter>
            {
                Null("P_STI_ACCION"),
                In("P_NRECOWNER", data.P_NRECOWNER),
                In("P_SRECTYPE", data.P_SRECTYPE),
                Null("P_DEFFECDATE"),
                Null("P_SSTREET"),
                Null("P_SZONE"),
                In("P_NIDDOC_TYPE", data.P_NIDDOC_TYPE),
                In("P_SIDDOC", data.P_SIDDOC),
                Null("P_SCERTYPE"),
                Null("P_SE_MAIL"),
                Null("P_NLAT_SECOND"),
                Null("P_NLON_SECOND"),
                Null("P_NLAT_COORD"),
                Null("P_NLON_COORD"),
                Null("P_NCONTRAT"),
                Null("P_NLAT_CARDIN"),
                Null("P_NLAT_MINUTE"),
                Null("P_NLON_CARDIN"),
                Null("P_NLON_MINUTE"),
                Null("P_NCERTIF"),
                Null("P_NCLAIM"),
                Null("P_NPOLICY"),
                Null("P_NZIP_CODE"),
                Null("P_NLAT_GRADE"),
                In("P_NCOUNTRY", data.P_NCOUNTRY),
                Null("P_NLON_GRADE"),
                In("P_NUSERCODE", data.P_NUSERCODE),
                Null("P_NBK_AGENCY"),
                Null("P_NBANK_CODE"),
                Null("P_NBRANCH"),
                Null("P_NOFFICE"),
                In("P_NPROVINCE", data.P_NPROVINCE),
                Null("P_NPRODUCT"),
                In("P_NLOCAL", data.P_NLOCAL),
                Null("P_SBUILD"),
                In("P_NMUNICIPALITY", data.P_NMUNICIPALITY),
                Null("P_NFLOOR"),
                Null("P_SDEPARTMENT"),
                Null("P_SPOPULATION"),
                Null("P_SINFOR"),
                Null("P_SPOBOX"),
                Null("P_SDESCADD"),
                Null("P_NCOD_AGREE"),
                In("P_SREFERENCE", data.P_SREFERENCE),
                Null("P_STI_DIRE"),
                In("P_SNOM_DIRECCION", data.P_SNOM_DIRECCION),
                Null("P_SNUM_DIRECCION"),
                Null("P_STI_BLOCKCHALET"),
                Null("P_SBLOCKCHALET"),
                Null("P_STI_INTERIOR"),
                Null("P_SNUM_INTERIOR"),
                Null("P_STI_CJHT"),
                Null("P_SNOM_CJHT"),
                Null("P_SETAPA"),
                Null("P_SMANZANA"),
                Null("P_SLOTE"),
                Null("P_SREFERENCIA"),
                Null("P_SCOD_DEP_UBI_DOM"),
                Null("P_SCOD_PRO_UBI_DOM"),
                Null("P_SCOD_DIS_UBI_DOM"),
                Null("P_SDES_DEP_DOM"),
                Null("P_SDES_PRO_DOM"),
                Null("P_SDES_DIS_DOM"),
                Null("P_SISRENIEC_IND"),
                Null("P_SKEYADDRESS"),
                Null("P_NROW"),
                new OracleParameter("P_SORIGEN", OracleDbType.Varchar2, data.P_SORIGEN, ParameterDirection.Input),
                P_NCODE,
                P_SMESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);
                entities.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                entities.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("SaveDirectionClient", ex.ToString(), "3");
                entities.P_NCODE = 1;
                entities.P_SMESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return entities;
        }

        /// <summary>
        /// Feriados del mes en curso (para calcular fechas hábiles en el front).
        /// Origen: ProspectDA.GetHolidaysBetweenCurrentMonth (SP PKG_PD_PROSPECTS.SP_GET_HOLIDAYS_BETWEEN_CURRENT_MONTH).
        /// </summary>
        public List<string> GetHolidaysBetweenCurrentMonth()
        {
            var holidays = new List<string>();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_Prospect, "SP_GET_HOLIDAYS_BETWEEN_CURRENT_MONTH");
            OracleDataReader odr = null;

            var parameters = new List<OracleParameter>
            {
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);
                while (odr.Read())
                {
                    // Paridad: el legado devuelve DateTime.ToString() con la cultura del servidor.
                    holidays.Add(odr["DHOLIDAY"] == DBNull.Value ? "" : odr["DHOLIDAY"].ToString());
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetHolidaysBetweenCurrentMonth", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return holidays;
        }

        /// <summary>
        /// Otros intermediarios para reasignar un prospecto.
        /// Origen: ProspectDA.GetIntermeds (SP PKG_PD_PROSPECTS.SP_CONSULT_INTERMED_OTHERS).
        /// </summary>
        public IntermedsVM GetIntermeds(IntermedsBM data)
        {
            var entities = new IntermedsVM { C_TABLE = new List<IntermedsVM.Intermeds>() };
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_Prospect, "SP_CONSULT_INTERMED_OTHERS");
            OracleDataReader reader = null;

            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NINTERMED", OracleDbType.NVarchar2, data.P_NINTERMED, ParameterDirection.Input),
                P_NCODE,
                P_SMESSAGE,
                new OracleParameter("P_CTABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                reader = (OracleDataReader)ExecuteVigp(procedure, parameters);
                while (reader.Read())
                {
                    entities.C_TABLE.Add(new IntermedsVM.Intermeds
                    {
                        SNAME = GetString(reader, "SNAME"),
                        SUSER = GetString(reader, "SUSER"),
                        NINTERMED = GetString(reader, "NINTERMED"),
                        SCLIENT = GetString(reader, "SCLIENT")
                    });
                }

                var options = new Dictionary<string, string>();
                foreach (var item in entities.C_TABLE)
                {
                    options[item.NINTERMED] = item.SNAME;
                }
                entities.P_LIST = options;
                entities.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                entities.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            finally { ELog.CloseConnection(reader); }
            // Paridad: el legado relanza la excepción (no la captura).

            return entities;
        }

        /// <summary>
        /// Reasigna el prospecto a otro intermediario.
        /// Origen: ProspectDA.ReasignarIntermediario (SP PKG_PD_PROSPECTS.SP_REASIGN_INTERMED).
        /// </summary>
        public ResponseVM ReasignarIntermediario(ReasignBM data)
        {
            var entities = new ResponseVM();
            var procedure = string.Format("{0}.{1}", ProcedureName.pkg_Prospect, "SP_REASIGN_INTERMED");
            OracleDataReader odr = null;

            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
            var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
            var parameters = new List<OracleParameter>
            {
                // El legado usa OracleDbType.Long (LONG de Oracle) para un id numérico; se mantiene por paridad.
                new OracleParameter("P_NID_PROSPECT", OracleDbType.Long, data.P_NID_PROSPECT, ParameterDirection.Input),
                new OracleParameter("P_NINTERMED", OracleDbType.NVarchar2, data.P_NINTERMED, ParameterDirection.Input),
                P_NCODE,
                P_SMESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);
                entities.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                entities.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            finally { ELog.CloseConnection(odr); }
            // Paridad: el legado relanza la excepción (no la captura).

            return entities;
        }
    }
}
