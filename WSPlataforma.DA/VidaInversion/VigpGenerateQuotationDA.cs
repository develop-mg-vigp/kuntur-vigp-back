using Microsoft.AspNetCore.Http;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using WSPlataforma.Entities.Cliente360.BindingModel;
using WSPlataforma.Entities.Graphql;
using WSPlataforma.Entities.PerfilamientoModel.BindingModel;
using WSPlataforma.Entities.PerfilamientoModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SourceXClientModel.BindingModel;
using WSPlataforma.Entities.SourceXClientModel.ViewModel;
using WSPlataforma.Entities.VidaInversionModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Generación de la cotización VIGP (GenerateQuotation) y cambio de asegurado (ChangeInsuredPd).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs.
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros (en el mismo orden, el binding es por posición), tipos y manejo
    /// de errores, incluidas sus rarezas (se comentan donde aplica). Cambios respecto al legado:
    /// <list type="bullet">
    /// <item>Todo va al esquema de VIGP (cnxStringOracleQA) vía <see cref="VidaInversionDABase.ExecuteVigp"/>,
    /// <see cref="VidaInversionDABase.ExecuteVigpTrx"/> y <see cref="VidaInversionDABase.SaveVigpBulkCopy"/>.</item>
    /// <item>De los métodos compartidos (InsertQuotation, InsertQuotationDetAP, ...) solo se porta la rama que corre
    /// para ramo 71 / producto 6; las demás se indican en comentarios.</item>
    /// <item>Las fechas que el legado convertía con la cultura del servidor (es-MX) se convierten con
    /// <see cref="VidaInversionDABase.LegacyCulture"/>.</item>
    /// </list>
    /// </remarks>
    public class VigpGenerateQuotationDA : VidaInversionDABase
    {
        private readonly WebServiceUtil _webServiceUtil = new WebServiceUtil();

        // =====================================================================
        // Configuración y validaciones previas
        // =====================================================================

        /// <summary>
        /// Parámetro de configuración del esquema VIGP. SP SP_REA_PARAM_CONFIG.
        /// Lo usa la validación de adjuntos (SIZE_IMG / SIZE_DOC), que en el legado (ValFiles) leía de INSUDB@VISUALTIME7.
        /// </summary>
        public string ReadParamConfig(string param) => GetParamConfig(param);

        /// <summary>
        /// Indica si la cotización aún no existe (IS_VALID = true). SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDATE_EXIST_QUOTATION.
        /// </summary>
        public ValidateFundDateVM ValidateExistQuotation(long? nid_cotizacion)
        {
            var response = new ValidateFundDateVM();
            OracleDataReader odr = null;

            try
            {
                var P_RESULTADO = new OracleParameter("P_RESULTADO", OracleDbType.Int32, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, nid_cotizacion, ParameterDirection.Input),
                    P_RESULTADO
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VALIDATE_EXIST_QUOTATION", parameters);

                response.P_NCODE = 0;
                response.IS_VALID = Convert.ToInt32(P_RESULTADO.Value.ToString()) == 0;
                response.P_SMESSAGE = response.IS_VALID ? "Cotización válida." : "La cotización ya existe.";
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("ValidateExistQuotation", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Intermediarios comercializadores del usuario. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_GET_INTERMED_COT_COMER_VIGP.
        /// Si falla devuelve la lista vacía (paridad).
        /// </summary>
        public List<QuotizacionComBM> GetIntermedCotComerVigp(long userCode)
        {
            var response = new List<QuotizacionComBM>();
            OracleDataReader odr = null;

            try
            {
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NUSERCODE", OracleDbType.Int64, userCode, ParameterDirection.Input),
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                    new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output),
                    new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_GET_INTERMED_COT_COMER_VIGP", parameters);

                while (odr.Read())
                {
                    response.Add(new QuotizacionComBM
                    {
                        P_NIDTYPECHANNEL = GetInt(odr, "NIDTYPECHANNEL"),
                        P_NINTERMED = GetInt(odr, "NINTERMED"),
                        P_SCLIENT_COMER = odr["SCLIENT_COMER"] == DBNull.Value ? null : odr["SCLIENT_COMER"].ToString(),
                    });
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetIntermedCotComerVigp", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Trama (asegurado, contratante, beneficiarios)
        // =====================================================================

        /// <summary>
        /// Inserta cada registro en la trama. primary = 0: SP SP_INSERT_TBL_PD_CARGA_MAS_SCTR;
        /// primary = 1: SP SP_INSERT_TBL_PD_CARGA_MAS_SCTR_TRAMA.
        /// </summary>
        /// <remarks>Paridad: la respuesta es la del último registro procesado; un error no detiene el resto.</remarks>
        public SalidaTramaBaseVM InsertAseguradosBulk(List<aseguradoMas> asegurados, int primary)
        {
            var response = new SalidaTramaBaseVM();
            var storedProcedure = primary == 0 ? "SP_INSERT_TBL_PD_CARGA_MAS_SCTR" : "SP_INSERT_TBL_PD_CARGA_MAS_SCTR_TRAMA";

            foreach (var item in asegurados)
            {
                try
                {
                    var P_COD_ERR = new OracleParameter("P_ES_ERROR", OracleDbType.Int32, ParameterDirection.Output);
                    var P_MESSAGE = new OracleParameter("P_ERROR_MSG", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 4000 };

                    var parameters = new List<OracleParameter>
                    {
                        new OracleParameter("P_NID_COTIZACION", OracleDbType.Varchar2, item.nid_cotizacion, ParameterDirection.Input),
                        new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, item.nid_proc, ParameterDirection.Input),
                        new OracleParameter("P_SFIRSTNAME", OracleDbType.Varchar2, item.sfirstname, ParameterDirection.Input),
                        new OracleParameter("P_SLASTNAME", OracleDbType.Varchar2, item.slastname, ParameterDirection.Input),
                        new OracleParameter("P_SLASTNAME2", OracleDbType.Varchar2, item.slastname2, ParameterDirection.Input),
                        new OracleParameter("P_NMODULEC", OracleDbType.Varchar2, item.nmodulec, ParameterDirection.Input),
                        new OracleParameter("P_NNATIONALITY", OracleDbType.Varchar2, item.nnationality, ParameterDirection.Input),
                        new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Varchar2, item.niiddoc_type, ParameterDirection.Input),
                        new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, item.siddoc, ParameterDirection.Input),
                        new OracleParameter("P_DBIRTHDAT", OracleDbType.Varchar2, item.dbirthdat, ParameterDirection.Input),
                        new OracleParameter("P_NREMUNERACION", OracleDbType.Varchar2, item.nremuneracion, ParameterDirection.Input),
                        new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Varchar2, item.nidclientlocation, ParameterDirection.Input),
                        new OracleParameter("P_NCOD_NETEO", OracleDbType.Varchar2, item.ncod_neteo, ParameterDirection.Input),
                        new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, item.nusercode, ParameterDirection.Input),
                        new OracleParameter("P_SSTATREGT", OracleDbType.Varchar2, item.sstatregt, ParameterDirection.Input),
                        new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, item.scomment, ParameterDirection.Input),
                        new OracleParameter("P_NID_REG", OracleDbType.Varchar2, item.nid_reg, ParameterDirection.Input),
                        new OracleParameter("P_SSEXCLIEN", OracleDbType.Varchar2, item.ssexclien, ParameterDirection.Input),
                        new OracleParameter("P_NACTION", OracleDbType.Varchar2, item.naction, ParameterDirection.Input),
                        new OracleParameter("P_SROLE", OracleDbType.Varchar2, item.srole, ParameterDirection.Input),
                        new OracleParameter("P_SCIVILSTA", OracleDbType.Varchar2, item.scivilsta, ParameterDirection.Input),
                        new OracleParameter("P_SSTREET", OracleDbType.Varchar2, item.sstreet, ParameterDirection.Input),
                        new OracleParameter("P_SPROVINCE", OracleDbType.Varchar2, item.sprovince, ParameterDirection.Input),
                        new OracleParameter("P_SLOCAL", OracleDbType.Varchar2, item.slocal, ParameterDirection.Input),
                        new OracleParameter("P_SMUNICIPALITY", OracleDbType.Varchar2, item.smunicipality, ParameterDirection.Input),
                        new OracleParameter("P_SE_MAIL", OracleDbType.Varchar2, item.se_mail, ParameterDirection.Input),
                        new OracleParameter("P_SPHONE_TYPE", OracleDbType.Varchar2, item.sphone_type, ParameterDirection.Input),
                        new OracleParameter("P_SPHONE", OracleDbType.Varchar2, item.sphone, ParameterDirection.Input),
                        new OracleParameter("P_NIDDOC_TYPE_BENEFICIARY", OracleDbType.Varchar2, item.niddoc_type_beneficiary, ParameterDirection.Input),
                        new OracleParameter("P_SIDDOC_BENEFICIARY", OracleDbType.Varchar2, item.siddoc_beneficiary, ParameterDirection.Input),
                        new OracleParameter("P_TYPE_PLAN", OracleDbType.Varchar2, item.type_plan, ParameterDirection.Input),
                        new OracleParameter("P_PERCEN_PARTICIPATION", OracleDbType.Varchar2, item.percen_participation, ParameterDirection.Input),
                        new OracleParameter("P_SRELATION", OracleDbType.Varchar2, item.srelation, ParameterDirection.Input),
                        new OracleParameter("P_SAPE_CASADA", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_SLASTNAME2CONCAT", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, item.sclient, ParameterDirection.Input),
                        new OracleParameter("P_NCERTIF_CLI", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_SCREDITNUM", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_DINIT_CRE", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_DEND_CRE", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NAMOUNT_CRE", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NAMOUNT_ACT", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NQ_QUOT", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NTYPPREMIUM", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NPREMIUMN", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NIGV", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NDE", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NPREMIUM", OracleDbType.Varchar2, null, ParameterDirection.Input),
                        new OracleParameter("P_NIDDOC_TYPE_CONT", OracleDbType.Varchar2, item.niddoc_type_cont, ParameterDirection.Input),
                        new OracleParameter("P_SIDDOC_CONT", OracleDbType.Varchar2, item.siddoc_cont, ParameterDirection.Input),
                        new OracleParameter("P_NGRADO", OracleDbType.Varchar2, item.ngrado, ParameterDirection.Input),
                        P_COD_ERR,
                        P_MESSAGE
                    };

                    ExecuteVigp(storedProcedure, parameters, enuTypeExecute.ExecuteNonQuery);

                    response.P_COD_ERR = Convert.ToString(P_COD_ERR.Value.ToString());
                    response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
                }
                catch (Exception ex)
                {
                    response.P_COD_ERR = "1";
                    response.P_MESSAGE = ex.ToString();
                    LogControl.save("InsertAseguradosBulk", ex.ToString(), "3");
                }
            }

            return response;
        }

        /// <summary>Genera los beneficiarios de la cotización a partir de la trama. SP PKG_PD_VALIDACION_GEN.SP_GEN_BENEFICIARIO.</summary>
        public SalidaTramaBaseVM InsGenBenefactors(validaTramaVM data)
        {
            var result = new SalidaTramaBaseVM();
            OracleDataReader odr = null;

            try
            {
                var P_ERROR = new OracleParameter("P_ERROR", OracleDbType.Varchar2, result.P_COD_ERR, ParameterDirection.Output) { Size = 9000 };
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_PROD", OracleDbType.Varchar2, data.codProceso, ParameterDirection.Input),
                    new OracleParameter("P_NMODULEC", OracleDbType.Int32, 1, ParameterDirection.Input),
                    new OracleParameter("P_NTYPE_PROFILE", OracleDbType.Int32, data.datosPoliza.codTipoPerfil, ParameterDirection.Input),
                    new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.codUsuario, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.datosPoliza.codTipoProducto, ParameterDirection.Input),
                    new OracleParameter("P_NFLAG_REC", OracleDbType.Int32, 0, ParameterDirection.Input),
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.nroCotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.nbranch, ParameterDirection.Input),
                    P_ERROR,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_ValidadorGenPD + ".SP_GEN_BENEFICIARIO", parameters);

                result.P_COD_ERR = P_ERROR.Value.ToString();
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                // Paridad: el legado no registra este error en el log.
                result.P_COD_ERR = "1";
                result.P_MESSAGE = ex.ToString();
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>
        /// Carga contratante (ascon = "1"), beneficiarios o asegurado en la trama de Vida Inversión.
        /// SP PKG_PD_VALIDACION_GEN.SP_INS_CARGA_MAS_SCTR_ESPECIAL.
        /// </summary>
        public SalidaErrorBaseVM InsCargaMasVidInversion(validaTramaVM data)
        {
            var response = new SalidaErrorBaseVM();
            var storedProcedure = ProcedureName.pkg_ValidadorGenPD + ".SP_INS_CARGA_MAS_SCTR_ESPECIAL";
            var parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                if (data.datosContratante.ascon == "1")
                {
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Varchar2, data.nroCotizacion == 0 ? null : data.nroCotizacion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.codProceso, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, data.datosPoliza.branch.ToString(), ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SFIRSTNAME", OracleDbType.Varchar2, data.datosContratante.nombre, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SLASTNAME", OracleDbType.Varchar2, data.datosContratante.apePaterno, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SLASTNAME2", OracleDbType.Varchar2, data.datosContratante.apeMaterno, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int64, 1, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NNATIONALITY", OracleDbType.Int64, !string.IsNullOrEmpty(data.datosContratante.nacionalidad) ? Convert.ToInt64(data.datosContratante.nacionalidad) : 1, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Int64, Convert.ToInt64(data.datosContratante.codDocumento), ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, data.datosContratante.documento, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_DBIRTHDAT", OracleDbType.Varchar2, ToLegacyShortDate(data.datosContratante.fechaNacimiento), ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NREMUNERACION", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NCOD_NETEO", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, data.codUsuario, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SSTATREGT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NID_REG", OracleDbType.Varchar2, "1", ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SSEXCLIEN", OracleDbType.Varchar2, data.datosContratante.sexo, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NACTION", OracleDbType.Int64, 0, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SROLE", OracleDbType.Int64, 2, ParameterDirection.Input)); // Rol asegurado (como el legado)
                    parameter.Add(new OracleParameter("P_SCIVILSTA", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SSTREET", OracleDbType.Varchar2, data.datosContratante.sstreet, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SPROVINCE", OracleDbType.Varchar2, data.datosContratante.department, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SLOCAL", OracleDbType.Varchar2, data.datosContratante.province, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SMUNICIPALITY", OracleDbType.Varchar2, data.datosContratante.district, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SE_MAIL", OracleDbType.Varchar2, data.datosContratante.email, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SPHONE_TYPE", OracleDbType.Varchar2, data.datosContratante.desTelefono, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SPHONE", OracleDbType.Varchar2, data.datosContratante.telefono, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NIDDOC_TYPE_BENEFICIARY", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SIDDOC_BENEFICIARY", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TYPE_PLAN", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_PERCEN_PARTICIPATION", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SRELATION", OracleDbType.Varchar2, null, ParameterDirection.Input));

                    var P_COD_ERR = new OracleParameter("P_NERROR", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
                    var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                    parameter.Add(P_COD_ERR);
                    parameter.Add(P_MESSAGE);

                    odr = (OracleDataReader)ExecuteVigp(storedProcedure, parameter);

                    response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                    response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
                }
                else if (data.datosBeneficiario != null && data.datosBeneficiario.ascon == "1")
                {
                    foreach (DatosBeneficiary beneficiario in data.beneficiariesListBD)
                    {
                        parameter.Clear();

                        parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Varchar2, data.nroCotizacion, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.codProceso, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, data.datosPoliza.branch, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SFIRSTNAME", OracleDbType.Varchar2, beneficiario.nombre, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SLASTNAME", OracleDbType.Varchar2, beneficiario.apePaterno, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SLASTNAME2", OracleDbType.Varchar2, beneficiario.apeMaterno, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Varchar2, "1", ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NNATIONALITY", OracleDbType.Varchar2, !string.IsNullOrEmpty(beneficiario.nacionalidad) ? beneficiario.nacionalidad : "1", ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Varchar2, beneficiario.codDocumento, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, beneficiario.documento, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_DBIRTHDAT", OracleDbType.Varchar2, ToLegacyShortDate(beneficiario.fechaNacimiento), ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NREMUNERACION", OracleDbType.Varchar2, null, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Varchar2, null, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NCOD_NETEO", OracleDbType.Varchar2, null, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, data.codUsuario, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SSTATREGT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NID_REG", OracleDbType.Varchar2, "1", ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SSEXCLIEN", OracleDbType.Varchar2, beneficiario.sexo, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NACTION", OracleDbType.Int64, 0, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SROLE", OracleDbType.Int64, 16, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SCIVILSTA", OracleDbType.Varchar2, null, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SSTREET", OracleDbType.Varchar2, beneficiario.sstreet, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SPROVINCE", OracleDbType.Varchar2, beneficiario.department, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SLOCAL", OracleDbType.Varchar2, beneficiario.province, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SMUNICIPALITY", OracleDbType.Varchar2, beneficiario.district, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SE_MAIL", OracleDbType.Varchar2, beneficiario.email, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SPHONE_TYPE", OracleDbType.Varchar2, beneficiario.desTelefono, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SPHONE", OracleDbType.Varchar2, beneficiario.telefono, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_NIDDOC_TYPE_BENEFICIARY", OracleDbType.Varchar2, beneficiario.desCodDocumentoBeneficiary, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SIDDOC_BENEFICIARY", OracleDbType.Varchar2, beneficiario.codDocumentoBeneficiary, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_TYPE_PLAN", OracleDbType.Varchar2, null, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_PERCEN_PARTICIPATION", OracleDbType.Varchar2, beneficiario.porcentaParticipacion, ParameterDirection.Input));
                        parameter.Add(new OracleParameter("P_SRELATION", OracleDbType.Varchar2, beneficiario.nrelation, ParameterDirection.Input));

                        var P_COD_ERR = new OracleParameter("P_NERROR", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
                        var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                        parameter.Add(P_COD_ERR);
                        parameter.Add(P_MESSAGE);

                        odr = (OracleDataReader)ExecuteVigp(storedProcedure, parameter);

                        response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                        response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
                    }
                }
                else
                {
                    parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Varchar2, data.nroCotizacion == 0 ? null : data.nroCotizacion, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.codProceso, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, data.datosPoliza.branch, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SFIRSTNAME", OracleDbType.Varchar2, data.datosAsegurado.nombre, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SLASTNAME", OracleDbType.Varchar2, data.datosAsegurado.apePaterno, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SLASTNAME2", OracleDbType.Varchar2, data.datosAsegurado.apeMaterno, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int64, 1, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NNATIONALITY", OracleDbType.Int64, !string.IsNullOrEmpty(data.datosAsegurado.nacionalidad) ? data.datosAsegurado.nacionalidad : "1", ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Int64, Convert.ToInt64(data.datosAsegurado.codDocumento), ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, data.datosAsegurado.documento, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_DBIRTHDAT", OracleDbType.Varchar2, ToLegacyShortDate(data.datosAsegurado.fechaNacimiento), ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NREMUNERACION", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NCOD_NETEO", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, data.codUsuario, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SSTATREGT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NID_REG", OracleDbType.Varchar2, "1", ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SSEXCLIEN", OracleDbType.Varchar2, data.datosAsegurado.sexo, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NACTION", OracleDbType.Int64, 0, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SROLE", OracleDbType.Int64, 2, ParameterDirection.Input)); // Rol asegurado (como el legado)
                    parameter.Add(new OracleParameter("P_SCIVILSTA", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SSTREET", OracleDbType.Varchar2, data.datosAsegurado.sstreet, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SPROVINCE", OracleDbType.Varchar2, data.datosAsegurado.department, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SLOCAL", OracleDbType.Varchar2, data.datosAsegurado.province, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SMUNICIPALITY", OracleDbType.Varchar2, data.datosAsegurado.district, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SE_MAIL", OracleDbType.Varchar2, data.datosAsegurado.email, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SPHONE_TYPE", OracleDbType.Varchar2, data.datosAsegurado.desTelefono, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SPHONE", OracleDbType.Varchar2, data.datosAsegurado.telefono, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_NIDDOC_TYPE_BENEFICIARY", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SIDDOC_BENEFICIARY", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_TYPE_PLAN", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_PERCEN_PARTICIPATION", OracleDbType.Varchar2, null, ParameterDirection.Input));
                    parameter.Add(new OracleParameter("P_SRELATION", OracleDbType.Varchar2, null, ParameterDirection.Input));

                    var P_COD_ERR = new OracleParameter("P_NERROR", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
                    var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                    parameter.Add(P_COD_ERR);
                    parameter.Add(P_MESSAGE);

                    odr = (OracleDataReader)ExecuteVigp(storedProcedure, parameter);

                    response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                    response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("InsCargaMasVidInversion", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Elimina el asegurado de la trama (cambio de asegurado). SP PKG_PD_VALIDACION_GEN.SP_DELETE_INSURED.</summary>
        public SalidaErrorBaseVM DeletInsured(validaTramaVM request)
        {
            var result = new SalidaErrorBaseVM();
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, request.nroCotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.codProceso, ParameterDirection.Input),
                    P_NCODE,
                    P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_ValidadorGenPD + ".SP_DELETE_INSURED", parameters);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_MESSAGE = Convert.ToString(P_SMESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("DeletInsured", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        // =====================================================================
        // Tarifario VIGP (servicio externo) y lo que se graba de su respuesta
        // =====================================================================

        /// <summary>
        /// Tarifa del plan VIGP (servicio externo; URL en la clave tarifarioVIGP con "0","0", tipo de servicio 2).
        /// Si falla devuelve IsSuccessful = false con el detalle (paridad).
        /// </summary>
        /// <remarks>
        /// Los campos dynamic de la respuesta (NcoverRate, NmortalityRate, NstartRange, NendRange, Nvalue, Nvalue2) se
        /// normalizan a long/double/string como los dejaba Newtonsoft: System.Text.Json los deja como JsonElement,
        /// que no se puede enviar a Oracle ni guardar en un DataTable.
        /// </remarks>
        public async Task<TariffPlanVigpVM> GetTarifarioVigp(TariffPlanVigpBM data)
        {
            var response = new TariffPlanVigpVM();

            try
            {
                string url = string.Format(ELog.obtainConfig("tarifarioVIGP"), "0", "0");

                LogControl.save("GetTarifarioVigp-Request", data.ToString(), "2");
                string requestJson = JsonHelper.Serialize(data);
                LogControl.save("GetTarifarioVigp-Request-Json", requestJson, "2");

                string serviceResponse = await _webServiceUtil.InvocarTarifario(url, requestJson, 2);
                LogControl.save("GetTarifarioVigp-Reponse", serviceResponse.ToString(), "2");
                response = JsonHelper.Deserialize<TariffPlanVigpVM>(serviceResponse);

                NormalizeTariffDynamics(response);
            }
            catch (Exception ex)
            {
                LogControl.save("GetTarifarioVigp", ex.ToString(), "3");
                response.IsSuccessful = false;
                response.Message = ex.ToString();
            }

            return response;
        }

        /// <summary>
        /// Graba una cobertura del tarifario en la cotización (transacción propia). SP PKG_REA_DATA_OF_AP.INS_COVER_COT.
        /// Para ramo 71, P_SCOVERUSE sale de "optional" (la rama "required" de otros ramos no aplica).
        /// </summary>
        public SalidaErrorBaseVM InsertCoverRequeridDes(validaTramaVM request, CoverageDes cobertura)
        {
            var response = new SalidaErrorBaseVM();
            var parameter = new List<OracleParameter>();
            string storedProcedure = ProcedureName.pkg_ReaDataAP + ".INS_COVER_COT";

            DbConnection DataConnection = CreateVigpConnection();
            DataConnection.Open();
            DbTransaction trx = DataConnection.BeginTransaction();

            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.codProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.datosPoliza.branch, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.datosPoliza.codTipoProducto, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCURRENCY", OracleDbType.Int32, request.datosPoliza.codMon, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PRODUCT", OracleDbType.Int32, request.datosPoliza.codTipoNegocio, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PROFILE", OracleDbType.Int32, request.datosPoliza.codTipoPerfil, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, ELog.obtainConfig("planMaestro" + request.datosPoliza.branch), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STYPE_TRANSAC", OracleDbType.Varchar2, request.datosPoliza.trxCode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOVERGEN", OracleDbType.Int64, cobertura.code, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCAPITAL", OracleDbType.Double, cobertura.capital.@base, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCAPITAL_PRO", OracleDbType.Double, cobertura.capital.@base, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCAPITAL_MAX", OracleDbType.Double, cobertura.capital.max, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCAPITAL_MIN", OracleDbType.Double, cobertura.capital.min, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCAPITAL_AUT", OracleDbType.Double, 0, ParameterDirection.Input));
                // Ramo 71 (vidaIndividualBranch): P_SCOVERUSE sale de "optional". La rama de otros ramos ("required") no aplica.
                parameter.Add(new OracleParameter("P_SCOVERUSE", OracleDbType.Varchar2, Convert.ToBoolean(cobertura.optional) ? "0" : "1", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPERCCOVERED", OracleDbType.Double, cobertura.capitalCovered, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAGEMINPER", OracleDbType.Int32, cobertura.stayAge.min, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAGEMAXPER", OracleDbType.Int32, cobertura.stayAge.max, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAGEMINING", OracleDbType.Int32, cobertura.entryAge.min, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAGEMAXING", OracleDbType.Int32, cobertura.entryAge.max, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.datosPoliza.InicioVigPoliza, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int64, request.codUsuario, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NLIMIT", OracleDbType.Double, cobertura.limit, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NHOUR", OracleDbType.Int64, cobertura.hours, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SDESCRIPT", OracleDbType.Varchar2, cobertura.description, ParameterDirection.Input));

                var P_COD_ERR = new OracleParameter("P_ERROR", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                parameter.Add(new OracleParameter("P_NFACTOR", OracleDbType.Int32, null, ParameterDirection.Input));
                // Ramo 71 + producto VIGP (datosPoliza.codTipoProducto): id de la cobertura del tarifario; si no, null.
                // Se conserva la condición del legado porque mira datosPoliza.codTipoProducto, no codProducto.
                bool isVigpProduct = request.datosPoliza.branch.ToString() == ELog.obtainConfig("vidaIndividualBranch")
                    && request.datosPoliza.codTipoProducto == ELog.obtainConfig("vigpCodProduct");
                parameter.Add(new OracleParameter("P_ID_COVER", OracleDbType.Varchar2, isVigpProduct ? cobertura.id : null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DES_COVER", OracleDbType.Varchar2, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PENSION_BASE", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PENSION_MAX", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PENSION_MIN", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PENSION_PROP", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PORCEN_BASE", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PORCEN_MAX", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PORCEN_MIN", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PORCEN_PROP", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_LACK_PERIOD", OracleDbType.Double, null, ParameterDirection.Input));
                // En VISUALTIME7 P_DEDUCTIBLE es CLOB. El legado lo enviaba como Double (BINARY_DOUBLE), que no convierte a CLOB:
                // ORA-06550 / PLS-00306 "número o tipos de argumentos erróneos al llamar a 'INS_COVER_COT'".
                parameter.Add(new OracleParameter("P_DEDUCTIBLE", OracleDbType.Clob, DBNull.Value, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_COPAYMENT", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_MAX_ACCUMULATION", OracleDbType.Double, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, null, ParameterDirection.Input));
                // Ramo 71 + producto VIGP: tasas y edad de permanencia del tarifario; si no, null (misma condición del legado).
                parameter.Add(new OracleParameter("P_NCOVER_RATE", OracleDbType.Double, isVigpProduct ? (object)cobertura.nCoverRate : null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMORTALITY_RATE", OracleDbType.Double, isVigpProduct ? (object)cobertura.nMortalityRate : null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAGEPER", OracleDbType.Int32, isVigpProduct ? (object)cobertura.stayAge.perm : null, ParameterDirection.Input));

                ExecuteVigpTrx(storedProcedure, parameter, DataConnection, trx);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("insertCoverRequeridDes", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }

                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(DataConnection);
            }

            return response;
        }

        /// <summary>Graba las reglas de negocio del tarifario. OracleBulkCopy a TBL_PD_COTIZACION_REGLAS (ProcedureName.tbl_CotizacionReglas).</summary>
        public SalidaTramaBaseVM InsertRulesVigp(TariffPlanBussinessRulesVigp data, validaTramaVM info)
        {
            var response = new SalidaTramaBaseVM();

            try
            {
                var dataTable = GenerateDataTableRulesVigp(data, info);
                response = SaveUsingOracleBulkCopy(dataTable, ProcedureName.tbl_CotizacionReglas);
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.ToString();
                LogControl.save("insertRulesVigp", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>Graba los costos/gastos del tarifario. OracleBulkCopy a TBL_PD_COTIZACION_SURCHARGE (ProcedureName.tbl_CotizacionRecargos).</summary>
        public SalidaTramaBaseVM InsertCostsVigp(TariffPlanCategoriesCostsVigp data, validaTramaVM info)
        {
            var response = new SalidaTramaBaseVM();

            try
            {
                var dataTable = GenerateDataTableCostsVigp(data, info);
                response = SaveUsingOracleBulkCopy(dataTable, ProcedureName.tbl_CotizacionRecargos);
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.ToString();
                LogControl.save("insertCostsVigp", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>
        /// OracleBulkCopy de un DataTable a la tabla indicada del esquema VIGP (p. ej. TBL_PD_COMMISSIONS_X_YEAR).
        /// Origen: QuotationDA.SaveUsingOracleBulkCopy(DataTable, string).
        /// </summary>
        public SalidaTramaBaseVM SaveUsingOracleBulkCopy(DataTable dt, string destTableName)
        {
            var resultPackage = new SalidaTramaBaseVM { errorList = new List<ErroresVM>() };

            try
            {
                resultPackage = SaveVigpBulkCopy(destTableName, dt);
            }
            catch (Exception ex)
            {
                resultPackage.P_COD_ERR = "1";
                resultPackage.P_MESSAGE = ex.ToString();
                LogControl.save("SaveUsingOracleBulkCopy", ex.ToString(), "3");
            }

            return resultPackage;
        }

        /// <summary>Graba el fondo de la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_INS_QUOTATION_FUNDS.</summary>
        /// <remarks>Paridad: si falla solo se registra en el log y P_COD_ERR queda null (el flujo continúa).</remarks>
        public SalidaTramaBaseVM InsQuotationFunds(QuotationFunds data, validaTramaVM objValida)
        {
            var response = new SalidaTramaBaseVM();
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, null, ParameterDirection.Output);
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, null, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, objValida.codProceso, ParameterDirection.Input),
                    new OracleParameter("P_SDESCRIPT", OracleDbType.Varchar2, data.P_SDESCRIPT, ParameterDirection.Input),
                    new OracleParameter("P_NFUNDS", OracleDbType.Int64, data.P_NFUNDS, ParameterDirection.Input),
                    new OracleParameter("P_NCOREFUND", OracleDbType.Int64, data.P_NCOREFUND, ParameterDirection.Input),
                    new OracleParameter("P_NPARTICIP", OracleDbType.Double, data.P_NPARTICIP, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, int.Parse(objValida.codRamo), ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, int.Parse(objValida.codProducto), ParameterDirection.Input),
                    new OracleParameter("P_NUSERCODE", OracleDbType.Int16, data.P_NUSERCODE, ParameterDirection.Input),
                    new OracleParameter("P_SREADDRESS", OracleDbType.NVarchar2, data.P_SREADDRESS, ParameterDirection.Input),
                    new OracleParameter("P_NQUAN_AVAIL", OracleDbType.Double, data.P_NQUAN_AVAIL, ParameterDirection.Input),
                    new OracleParameter("P_SACTIVFOUND", OracleDbType.NVarchar2, data.P_SACTIVFOUND, ParameterDirection.Input),
                    new OracleParameter("P_NORIGIN", OracleDbType.Int16, data.P_NORIGIN, ParameterDirection.Input),
                    new OracleParameter("P_SAPV", OracleDbType.NVarchar2, data.P_SAPV, ParameterDirection.Input),
                    new OracleParameter("P_NINTPROY", OracleDbType.Int16, null, ParameterDirection.Input),
                    new OracleParameter("P_NINTPROYVAR", OracleDbType.Int16, data.P_NINTPROYVAR, ParameterDirection.Input),
                    new OracleParameter("P_NSCENERY1", OracleDbType.Double, data.P_NSCENERY1, ParameterDirection.Input),
                    new OracleParameter("P_NSCENERY2", OracleDbType.Double, data.P_NSCENERY2, ParameterDirection.Input),
                    new OracleParameter("P_NSCENERY3", OracleDbType.Double, data.P_NSCENERY3, ParameterDirection.Input),
                    P_NCODE,
                    P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_VIGP_INS_QUOTATION_FUNDS", parameters);

                response.P_COD_ERR = P_NCODE.Value.ToString();
                response.P_MESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("InsQuotationFunds", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Calcula y graba cabecera/detalle de la trama de cotización (TBL_PD_LOAD_QUOTATION_HEADER/DETAIL), en transacción propia.
        /// SP PKG_PD_VALIDACION_GEN.SP_INS_CAL_COT.
        /// </summary>
        /// <remarks>
        /// Paridad: si la conexión no llega a abrirse, trx es null y el finally lanza NullReferenceException
        /// (en el legado pasa igual; el que llama lo captura).
        /// </remarks>
        public SalidaTramaBaseVM InsertReCotizaTrama(validaTramaVM request)
        {
            var response = new SalidaTramaBaseVM();
            DbConnection DataConnection = CreateVigpConnection();
            DbTransaction trx = null;

            try
            {
                DataConnection.Open();
                trx = DataConnection.BeginTransaction();

                response = InsReCotizaTrama(request, DataConnection, trx);
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.ToString();
                LogControl.save("InsertReCotizaTrama", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == "0")
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }

                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(DataConnection);
            }

            return response;
        }

        // =====================================================================
        // Cotización (cabecera, detalle, comercializadores, tablas VIGP) en una transacción
        // =====================================================================

        /// <summary>
        /// Graba la cotización VIGP en una transacción. SPs (PKG_PV_COTIZACION): INS_COTIZACION_CAB_PD (o UPD_COTIZACION_CAB_REC
        /// si llega NumeroCotizacion), INS_COTIZACION_DET_PD, INS_COTIZACION_COMER, INS_COTIZACION_COL_PD, UPD_COTIZACION_NID_PD;
        /// y (PKG_PD_PROCCES_QUOTATION_VIGP) INS_COTIZACION_PRE_PD, INS_TARIF_VIGP.
        /// </summary>
        /// <remarks>
        /// Origen: QuotationDA.InsertQuotation del legado (genérico para todos los ramos). Solo se porta lo que corre para
        /// ramo 71 + producto 6; lo omitido se indica en comentarios. Se mantienen sus rarezas de transacción (ver comentarios).
        /// </remarks>
        public QuotationResponseVM InsertQuotation(QuotationCabBM request, List<IFormFile> files)
        {
            var NID_COTIZACION = 0;
            long NID_TRAMITE = 0; // En el legado solo lo llena InsertTransact (VCF / Vida Ley); para VIGP queda en 0.
            QuotationResponseVM response = null;
            DbConnection DataConnection = CreateVigpConnection();
            DbTransaction trx = null;

            request.P_SRUTA = request.FlagCotEstado == 2
                ? ELog.obtainConfig("pathCotizacion") + request.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\"
                : ELog.obtainConfig("pathCotizacion");

            try
            {
                DataConnection.Open();
                trx = DataConnection.BeginTransaction();

                if (request.NumeroCotizacion != null && request.NumeroCotizacion.Value != 0)
                {
                    response = UpdateQuotationCab(request, DataConnection, trx);
                    NID_COTIZACION = request.NumeroCotizacion.Value;
                }
                else
                {
                    // Ramo 71 está en la lista "con tabla de cálculos" (lRamosCC) => INS_COTIZACION_CAB_PD.
                    // La rama "sin tabla de cálculos" (lRamosSC: Vida Ley / SCTR, INS_COTIZACION_CAB) no aplica.
                    response = InsertQuotationCabAP(request, DataConnection, trx);
                    NID_COTIZACION = response.P_NID_COTIZACION != "null" ? Convert.ToInt32(response.P_NID_COTIZACION) : 0;
                }

                // Omitido: envío a DPS (invocarServicioDPS + UpdateDPS), solo ramo 71 con producto distinto de VIGP (VCF).

                if (response.P_COD_ERR == 0 && request.TrxCode != "EX")
                {
                    // Omitido: agrupación por categoría/rango e INS_COTIZACION_DET, solo Vida Ley.
                    if (request.QuotationDet != null)
                    {
                        foreach (var item in request.QuotationDet)
                        {
                            if (response.P_COD_ERR == 0)
                            {
                                item.P_NID_COTIZACION = NID_COTIZACION;
                                // Ramo 71 => "con tabla de cálculos" => INS_COTIZACION_DET_PD.
                                response = InsertQuotationDetAP(request, item, DataConnection, trx);
                                response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                            }
                        }
                    }
                }

                // Omitido: UpdateQuotationDetPremium, solo Vida Ley.

                if (response.P_COD_ERR == 0 && request.TrxCode != "EX")
                {
                    if (request.QuotationCom != null)
                    {
                        // Omitido: UpdateDetalleModFinal cuando QuotationCom viene vacío, solo Vida Ley.
                        var num = 0;

                        foreach (var item in request.QuotationCom)
                        {
                            if (response.P_COD_ERR == 0)
                            {
                                item.P_NPRINCIPAL = num;
                                item.P_NID_COTIZACION = NID_COTIZACION;
                                response = InsertQuotationCom(request, item, DataConnection, trx);
                                response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                            }
                            num++;
                        }
                    }
                }

                if (response.P_COD_ERR == 0 && request.TrxCode != "EX")
                {
                    if (request.QuotationCol != null)
                    {
                        foreach (var item in request.QuotationCol)
                        {
                            item.nid_cotizacion = NID_COTIZACION;
                            response = InsertQuotationCol(request, item, DataConnection, trx);
                            response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                        }
                    }
                }

                if (response.P_COD_ERR == 0 && response.P_NID_COTIZACION != "0")
                {
                    // Omitido: UpdateCodQuotation (lRamosSC: Vida Ley / SCTR) y la rama de Desgravamen (74).
                    response = UpdateCodQuotationPD(response.P_NID_COTIZACION, request, DataConnection, trx);
                    response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                }

                if (response.P_COD_ERR == 0 && response.P_NID_COTIZACION != "0")
                {
                    var rutaFinal = string.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathCotizacion") + response.P_NID_COTIZACION + "\\" + ELog.obtainConfig("cotizacionKey") + "\\");

                    if (files != null && files.Count > 0)
                    {
                        if (!Directory.Exists(rutaFinal))
                        {
                            Directory.CreateDirectory(rutaFinal);
                        }

                        foreach (var item in files)
                        {
                            using (var stream = new FileStream(rutaFinal + item.FileName, FileMode.Create))
                            {
                                item.CopyTo(stream);
                            }
                        }
                    }

                    // Omitido: rama P_SAPLICACION == "EC" (UpdateCargaEC / UpdateStatusCotizacion / UpdateCotProrrateo).
                    // vigp-front siempre envía P_SAPLICACION = "PD".
                    if (request.P_SAPLICACION != "EC")
                    {
                        // VIGP (la rama "else" de este if era VCF: InsertTransact).
                        response = InsertQuotationPre(NID_COTIZACION, request, DataConnection, trx); // TBL_PD_COTIZACION_PRE
                        if (response.P_COD_ERR == 1)
                        {
                            throw new Exception("Ocurrió un error al registrar la información en la tabla de VIGP.");
                        }

                        response = InsertTarifVigp(NID_COTIZACION, request, DataConnection, trx); // TBL_PD_TARIFARIO_VIGP
                        if (response.P_COD_ERR == 1)
                        {
                            throw new Exception("Ocurrió un error al registrar la información en la tabla del tarifario VIGP.");
                        }
                    }

                    // Omitido: trámite Vida Ley (flagComerExclu == 0), validación de retroactividad (ValRetroCotizacion /
                    // ValCotizacion: ramos 73, 77, 61, 72) y UdpRangosVL / SP_PD_UPD_COTIZACION_CAB_RMV (Vida Ley).

                    if (response.P_COD_ERR == 0 && response.P_NID_COTIZACION != "0")
                    {
                        if (request.P_SAPLICACION != "EC")
                        {
                            // Ramo 71: se aprueba directamente (no pasa por ValCotizacion).
                            response.P_SAPROBADO = "S";
                        }

                        response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                        response.P_NIDPROC = request.CodigoProceso;
                        response.P_NID_TRAMITE = NID_TRAMITE;
                    }
                    else
                    {
                        // Paridad: en el legado esta rama hace rollback y luego igual llama a Commit, que lanza
                        // (transacción ya terminada) y termina en el catch con P_COD_ERR = 1. Para VIGP no es alcanzable:
                        // InsertTarifVigp con error lanza antes y su respuesta no trae P_NID_COTIZACION "0".
                        if (trx.Connection != null)
                        {
                            trx.Rollback();
                            trx.Dispose();
                        }
                        DataConnection.Close();
                        DataConnection.Dispose();
                    }

                    trx.Commit();
                    trx.Dispose();
                    DataConnection.Close();
                }
                else
                {
                    if (trx.Connection != null)
                    {
                        trx.Rollback();
                        trx.Dispose();
                    }
                    DataConnection.Close();
                    DataConnection.Dispose();
                }
            }
            catch (Exception ex)
            {
                // Paridad: si falla antes de tener respuesta (p. ej. al abrir la conexión), response es null y
                // esto lanza NullReferenceException, igual que el legado (lo captura el CORE).
                response.P_NCODE = 1;
                response.P_SMESSAGE = ex.ToString();
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                if (trx.Connection != null)
                {
                    trx.Rollback();
                    trx.Dispose();
                }
                DataConnection.Close();
                DataConnection.Dispose();
                LogControl.save("InsertQuotation", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>
        /// Registra el historial de la trama de la cotización. SP PKG_PV_COTIZACION.INSUPD_COTIZA_HIS_TRAMA.
        /// Origen: QuotationDA.insertHistTrama (variante sin transacción). Si falla solo se registra en el log.
        /// </summary>
        public QuotationResponseVM InsertHistTrama(ValidaTramaBM trama)
        {
            var result = new QuotationResponseVM();

            try
            {
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, trama.NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, trama.NTYPE_TRANSAC, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, trama.NID_PROC, ParameterDirection.Input)
                };

                ExecuteVigp(ProcedureName.pkg_Cotizacion + ".INSUPD_COTIZA_HIS_TRAMA", parameter);
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("insertHistTrama", ex.ToString(), "3");
            }

            return result;
        }

        // =====================================================================
        // Perfilamiento y edad de beneficiarios
        // =====================================================================

        /// <summary>
        /// Scoring del perfilamiento guardado para la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.GET_SCORING_PERFILAMIENTO_RESPONSE.
        /// Si falla devuelve P_COD_ERR = 1 sin mensaje (paridad).
        /// </summary>
        public PerfilamientoVM RequestScoring(PerfilamientoBM data)
        {
            var result = new PerfilamientoVM();
            var items = new List<PefilamietoItemVM>();
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_SUM_SCORING = new OracleParameter("P_SUM_SCORING", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_DESC_SCORING = new OracleParameter("P_DESC_SCORING", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_RECOMENDACION = new OracleParameter("P_RECOMENDACION", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.P_NBRANCH, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.P_NPRODUCT, ParameterDirection.Input),
                    new OracleParameter("P_SCORING", OracleDbType.Int32, data.P_SCORING, ParameterDirection.Input),
                    P_NCODE,
                    P_SUM_SCORING,
                    P_DESC_SCORING,
                    P_RECOMENDACION,
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".GET_SCORING_PERFILAMIENTO_RESPONSE", parameters);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SUM_SCORING = P_SUM_SCORING.Value.ToString();
                result.P_DESC_SCORING = P_DESC_SCORING.Value.ToString();
                result.P_RECOMENDACION = P_RECOMENDACION.Value.ToString();

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        items.Add(new PefilamietoItemVM
                        {
                            P_NQUESTION = GetInt(odr, "NQUESTION"),
                            P_SANSWER = GetString(odr, "SANSWER"),
                            P_NVALUE = GetInt(odr, "NVALUE"),
                        });
                    }

                    result.P_PERFILAMIENTO_ITEMS_RESPONSE = items;
                }

                odr.Close();
            }
            catch (Exception ex)
            {
                result = new PerfilamientoVM { P_COD_ERR = 1 };
                LogControl.save("RequestScoring", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>
        /// Graba las respuestas del perfilamiento y recalcula el scoring, en una transacción.
        /// SPs (PKG_PD_PROCCES_QUOTATION_VIGP): DELETE_PERFILAMIENTO_ANSWERS (si P_UPDATE_PERFILAMIENTO),
        /// INS_PERFILAMIENTO_ANSWER (por respuesta), UPD_SCORING_PERFILAMIENTO.
        /// </summary>
        /// <remarks>En el legado era async sin ningún await real (Task.FromResult); aquí es síncrono.</remarks>
        public PerfilamientoVM InsPerfilamiento(PerfilamientoBM data)
        {
            var response = new PerfilamientoVM();
            DbConnection DataConnection = CreateVigpConnection();
            DbTransaction trx = null;

            try
            {
                DataConnection.Open();
                trx = DataConnection.BeginTransaction();

                if (data.P_UPDATE_PERFILAMIENTO == true)
                {
                    response = DeleteAnswersScoring(data.P_NID_COTIZACION, data.P_NBRANCH, data.P_NPRODUCT, DataConnection, trx);

                    if (response.P_COD_ERR == 1)
                    {
                        if (trx.Connection != null)
                        {
                            trx.Rollback();
                            trx.Dispose();
                        }
                        DataConnection.Close();
                        DataConnection.Dispose();
                        return response;
                    }
                }

                for (int i = 0; i < data.P_PERFILAMIENTO_ITEMS.Count; i++)
                {
                    var responseItem = InsRegisterPerfilamiento(data.P_PERFILAMIENTO_ITEMS[i], data.P_NID_COTIZACION, data.P_NBRANCH, data.P_NPRODUCT, DataConnection, trx);

                    if (responseItem.ErrorCode == 1)
                    {
                        response.P_COD_ERR = 1;
                        response.P_SMESSAGE = responseItem.MessageError.ToString();
                        if (trx.Connection != null)
                        {
                            trx.Rollback();
                            trx.Dispose();
                        }
                        DataConnection.Close();
                        DataConnection.Dispose();
                        LogControl.save("InsPerfilamiento", responseItem.MessageError.ToString(), "3");
                        return response;
                    }
                }

                response = UpdScoringPerfilamiento(data.P_NID_COTIZACION, data.P_NBRANCH, data.P_NPRODUCT, DataConnection, trx);

                if (response.P_COD_ERR == 1)
                {
                    if (trx.Connection != null)
                    {
                        trx.Rollback();
                        trx.Dispose();
                    }
                    DataConnection.Close();
                    DataConnection.Dispose();
                }
                else
                {
                    trx.Commit();
                    trx.Dispose();
                    DataConnection.Close();
                    DataConnection.Dispose();
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_SMESSAGE = ex.ToString();
                if (trx.Connection != null)
                {
                    trx.Rollback();
                    trx.Dispose();
                }
                DataConnection.Close();
                DataConnection.Dispose();
                LogControl.save("InsPerfilamiento", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>
        /// Registra si el cliente (beneficiario, Nrole 16) es mayor o menor de edad. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_TBL_PD_CLIENT_AGE_STATUS.
        /// </summary>
        public SourceXClientVM ClientAgeStatus(ClientAgeStatusBM data, int flag_delete = 0)
        {
            var response = new SourceXClientVM();
            OracleDataReader odr = null;

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 5000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.NidProc, ParameterDirection.Input),
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, data.NidCotizacion, ParameterDirection.Input),
                    new OracleParameter("P_SDOC", OracleDbType.Varchar2, data.Sdoc, ParameterDirection.Input),
                    new OracleParameter("P_IS_LEGAL_AGE", OracleDbType.Int32, data.IsLegalAge, ParameterDirection.Input),
                    new OracleParameter("P_NROLE", OracleDbType.Int32, data.Nrole, ParameterDirection.Input),
                    new OracleParameter("P_FLAG_DELETE", OracleDbType.Int32, flag_delete, ParameterDirection.Input),
                    // Orden de la BD: P_NCODE (pos. 7) y luego P_SMESSAGE (pos. 8). El legado los tenía invertidos: con enlace
                    // por posición, un mensaje de texto en P_SMESSAGE iba a un Int32 (ORA-06502) y p_NCODE leía el mensaje.
                    P_NCODE,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_INS_TBL_PD_CLIENT_AGE_STATUS", parameters);

                response.p_NCODE = int.TryParse(P_NCODE.Value?.ToString(), out int result) ? result : 0;
                response.p_MESSAGE = P_MESSAGE.Value?.ToString() ?? string.Empty;
            }
            catch (Exception ex)
            {
                response.p_NCODE = 1;
                response.p_MESSAGE = ex.ToString();
                LogControl.save("ClientAgeStatus", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Privados: SPs dentro de la transacción de InsertQuotation
        // =====================================================================

        /// <summary>Actualiza la cabecera cuando llega NumeroCotizacion. SP PKG_PV_COTIZACION.UPD_COTIZACION_CAB_REC.</summary>
        private QuotationResponseVM UpdateQuotationCab(QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var parameter = new List<OracleParameter>();
            var result = new QuotationResponseVM();

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion == 0 ? null : request.NumeroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, ParseLegacyDate(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, request.P_DEXPIRDAT != null ? ParseLegacyDate(request.P_DEXPIRDAT) : ParseLegacyDate(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, request.P_NTIP_RENOV == 0 ? null : request.P_NTIP_RENOV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.P_NPAYFREQ == 0 ? null : request.P_NPAYFREQ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_NCOMISSION", OracleDbType.Int32, request.P_NTIP_NCOMISSION == 0 ? null : request.P_NTIP_NCOMISSION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, request.P_SCOD_ACTIVITY_TEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_CIUU", OracleDbType.Varchar2, request.P_SCOD_CIUU, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE == 0 ? 0 : request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE_ASE", OracleDbType.Date, ParseLegacyDate(request.P_DSTARTDATE_ASE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Date, ParseLegacyDate(request.P_DEXPIRDAT_ASE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NREM_EXC", OracleDbType.Double, request.P_NREM_EXC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDPLAN", OracleDbType.Double, request.planId, ParameterDirection.Input));

                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output) { Size = 9000 };
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output) { Size = 9000 };
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, request.P_SPOL_ESTADO == 1 ? "1" : new[] { "IN", "RE", "DE", "EX" }.Contains(request.TrxCode ?? "") ? "1" : "0", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, request.P_SCOMMENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, request.P_SRUTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NACT_MINA", OracleDbType.Int32, request.P_NACT_MINA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SPOL_ESTADO", OracleDbType.Int32, request.P_SPOL_ESTADO, ParameterDirection.Input));

                ExecuteVigpTrx(ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_CAB_REC", parameter, connection, trx);

                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                // Paridad: el legado no registra este error en el log.
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
            }

            return result;
        }

        /// <summary>Inserta la cabecera (productos con tabla de cálculos). SP PKG_PV_COTIZACION.INS_COTIZACION_CAB_PD.</summary>
        private QuotationResponseVM InsertQuotationCabAP(QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var parameter = new List<OracleParameter>();
            var result = new QuotationResponseVM();

            try
            {
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Char, request.P_SCLIENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCURRENCY", OracleDbType.Int32, request.P_NCURRENCY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, ParseLegacyDate(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, request.P_DEXPIRDAT != null ? ParseLegacyDate(request.P_DEXPIRDAT) : ParseLegacyDate(request.P_DSTARTDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Int64, request.P_NIDCLIENTLOCATION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, request.P_SCOMMENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, request.P_SRUTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NACT_MINA", OracleDbType.Int32, request.P_NACT_MINA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, request.P_NTIP_RENOV == 0 ? null : request.P_NTIP_RENOV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, request.P_NPAYFREQ == 0 ? null : request.P_NPAYFREQ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, request.P_SCOD_ACTIVITY_TEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOD_CIUU", OracleDbType.Varchar2, request.P_SCOD_CIUU, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_NCOMISSION", OracleDbType.Int32, request.P_NTIP_NCOMISSION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));
                // Fechas en texto: las convierte OracleParameterNormalizer (dd/MM/yyyy primero), como hacía ODP con es-MX.
                parameter.Add(new OracleParameter("P_DSTARTDATE_ASE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Date, request.P_DEXPIRDAT_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMPANY_LNK", OracleDbType.Int32, request.P_NEPS, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOTIZA_LNK", OracleDbType.Varchar2, request.P_QUOTATIONNUMBER_EPS, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDPLAN", OracleDbType.Int32, request.planId, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLIZA_MATRIZ", OracleDbType.Int32, request.P_NPOLIZA_MATRIZ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NFACTURA_ANTICIPADA", OracleDbType.Int32, request.P_NFACTURA_ANTICIPADA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SFLAG_SIN_TRAMA", OracleDbType.Int32, request.P_SFLAG_SIN_TRAMA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOBERTURA_ADICIONAL", OracleDbType.Int32, request.P_NCOBERTURA_ADICIONAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PROFILE", OracleDbType.Int32, request.P_NTYPE_PROFILE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PRODUCT", OracleDbType.Int32, request.P_NTYPE_PRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_MODALITY", OracleDbType.Int32, request.P_NTYPE_MODALITY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIPO_FACTURACION", OracleDbType.Int32, request.P_NTIPO_FACTURACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDERIVA_TECNICA", OracleDbType.Int32, request.P_NDERIVA_TECNICA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTEMPORALITY", OracleDbType.Int32, request.P_NTEMPORALITY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSCOPE", OracleDbType.Int32, request.P_NSCOPE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_LOCATION", OracleDbType.Int32, request.P_NTYPE_LOCATION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NLOCATION", OracleDbType.Int32, request.P_NLOCATION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC_TARIFARIO", OracleDbType.Int32, request.P_NMODULEC_TARIFARIO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SDESCRIPT_TARIFARIO", OracleDbType.Varchar2, request.P_SDESCRIPT_TARIFARIO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT_PROVIDER", OracleDbType.Varchar2, request.P_SCLIENT_PROVIDER, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NNUM_CREDIT", OracleDbType.Int64, request.P_NNUM_CREDIT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NNUM_CUOTA", OracleDbType.Int32, request.P_NNUM_CUOTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DFEC_OTORGAMIENTO", OracleDbType.Date, request.P_DFEC_OTORGAMIENTO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCAPITAL", OracleDbType.Int32, request.P_NCAPITAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SAPLICACION", OracleDbType.Varchar2, request.P_SAPLICACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STIMEREN ", OracleDbType.Varchar2, request.P_STIMEREN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SID_DPS", OracleDbType.Varchar2, request.P_SID_DPS, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STOKEN_DPS", OracleDbType.Varchar2, request.P_STOKEN_DPS, ParameterDirection.Input));

                var P_NID_COTIZACION = new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, 9000, result.P_NID_COTIZACION, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 9000, result.P_MESSAGE, ParameterDirection.Output);
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, 9000, result.P_COD_ERR, ParameterDirection.Output);
                parameter.Add(P_NID_COTIZACION);
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                parameter.Add(new OracleParameter("P_OCCUPATION", OracleDbType.Int32, Convert.ToInt32(request.P_OCCUPATION), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ACTIVITY", OracleDbType.Int32, Convert.ToInt32(request.P_ACTIVITY), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPENSIONES_RE", OracleDbType.Int32, Convert.ToInt32(request.P_NPENSIONES_RE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NASIG_COLEGIO", OracleDbType.Int32, Convert.ToInt32(request.P_NASIG_COLEGIO), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NFLAG_CONTACTCLIENT", OracleDbType.Int32, Convert.ToInt32(request.P_NFLAG_CONTACTCLIENT), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMERCIALNAME", OracleDbType.Varchar2, request.P_SCUSTOM_NAME, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NFLAG_DOC", OracleDbType.Varchar2, request.P_NFLAG_DOC, ParameterDirection.Input));

                ExecuteVigpTrx(ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_CAB_PD", parameter, connection, trx);

                result.P_NID_COTIZACION = P_NID_COTIZACION.Value.ToString();
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("InsertQuotationCabAP", ex.ToString(), "3");
            }

            return result;
        }

        /// <summary>Inserta el detalle (productos con tabla de cálculos). SP PKG_PV_COTIZACION.INS_COTIZACION_DET_PD.</summary>
        private QuotationResponseVM InsertQuotationDetAP(QuotationCabBM request, QuotationDetBM request2, DbConnection connection, DbTransaction trx)
        {
            var parameter = new List<OracleParameter>();
            var result = new QuotationResponseVM();
            var primaTasa = request2.P_TIPO_COT == "RATE" ? "1" : "0"; // TASA CALCULADA
            // En el legado vale "1" solo para AP / Vida Grupo con P_STRAN = "EN"; para ramo 71 siempre es "0".
            var transacEndoso = "0";

            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request2.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTOTAL_TRABAJADORES", OracleDbType.Int64, request2.P_NTOTAL_TRABAJADORES, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_CALCULADA", OracleDbType.Decimal, request2.P_NTASA_CALCULADA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_PROP", OracleDbType.Decimal, request2.P_NTASA_PROP, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MIN", OracleDbType.Decimal, request2.P_NPREMIUM_MIN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MIN_PR", OracleDbType.Decimal, request2.P_NPREMIUM_MIN_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_END", OracleDbType.Decimal, request2.P_NPREMIUM_END, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NRATE", OracleDbType.Decimal, request2.P_NRATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDISCOUNT", OracleDbType.Decimal, request2.P_NDISCOUNT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NACTIVITYVARIACTION", OracleDbType.Decimal, request2.P_NACTIVITYVARIATION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG", OracleDbType.Int32, request2.P_FLAG, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLIZA_MATRIZ", OracleDbType.Int32, request.P_NPOLIZA_MATRIZ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SID_TARIFARIO", OracleDbType.Varchar2, request2.P_SID_TARIFARIO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NVERSION_TARIFARIO", OracleDbType.Int32, string.IsNullOrEmpty(request2.P_NVERSION_TARIFARIO) ? "0" : request2.P_NVERSION_TARIFARIO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SNAME_TARIFARIO", OracleDbType.Varchar2, request2.P_SNAME_TARIFARIO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOT_TARIFARIO", OracleDbType.Varchar2, request2.P_NCOT_TARIFARIO, ParameterDirection.Input));
                // En VISUALTIME7 el SP tiene P_NMODULEC_TARIFARIO en la posición 22 (con DEFAULT). El legado no lo enviaba y,
                // como Oracle enlaza por posición, todo lo siguiente se corría un lugar (P_MESSAGE caía en P_SCOMERCIALNAME).
                // Se envía el mismo módulo del tarifario que va a la cabecera (INS_COTIZACION_CAB_PD).
                parameter.Add(new OracleParameter("P_NMODULEC_TARIFARIO", OracleDbType.Int32, request.P_NMODULEC_TARIFARIO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Double, request2.P_NAMO_AFEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Double, request2.P_NIVA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Double, request2.P_NAMOUNT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDE", OracleDbType.Double, request2.P_NDE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_MAX_PENSION", OracleDbType.Double, Convert.ToDouble(request2.P_NMONTO_PLANILLA), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TOT_ASEGURADOS", OracleDbType.Int32, Convert.ToInt32(request2.P_NTOTAL_TRABAJADORES), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_VALIDA_TRAMA", OracleDbType.Varchar2, request2.P_VALIDA_TRAMA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PRIMA_TASA", OracleDbType.Varchar2, primaTasa, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO_COTIZACION", OracleDbType.Varchar2, request2.P_TIPO_COT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTRANSAC_ENDOSO", OracleDbType.Varchar2, transacEndoso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC_ANT", OracleDbType.Varchar2, request.P_NID_PROC_ANT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG_RENOV", OracleDbType.Int32, request.flagRenovModi, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMERCIALNAME", OracleDbType.Varchar2, request.P_SCOMERCIALNAME, ParameterDirection.Input));

                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output) { Size = 9000 };
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);
                var P_FLAG_AUT = new OracleParameter("P_FLAG_AUT", OracleDbType.Int32, result.P_FLAG_AUT, ParameterDirection.Output);
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);
                parameter.Add(P_FLAG_AUT);

                // Omitido: P_TASA_SEGURO / P_TASA_AHORRO / P_CUMULO_MAX, que el legado solo agrega para Desgravamen (74).

                ExecuteVigpTrx(ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_DET_PD", parameter, connection, trx);

                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                result.P_FLAG_AUT = Convert.ToInt32(P_FLAG_AUT.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("InsertQuotationDetAP", ex.ToString(), "3");
            }

            return result;
        }

        /// <summary>Inserta un comercializador de la cotización. SP PKG_PV_COTIZACION.INS_COTIZACION_COMER.</summary>
        private QuotationResponseVM InsertQuotationCom(QuotationCabBM request, QuotizacionComBM request2, DbConnection connection, DbTransaction trx)
        {
            var parameter = new List<OracleParameter>();
            var result = new QuotationResponseVM();

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request2.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDTYPECHANNEL", OracleDbType.Int32, request2.P_NIDTYPECHANNEL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NINTERMED", OracleDbType.Int32, request2.P_NINTERMED, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT_COMER", OracleDbType.Varchar2, request2.P_SCLIENT_COMER, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_SAL", OracleDbType.Decimal, request2.P_NCOMISION_SAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_SAL_PR", OracleDbType.Decimal, request2.P_NCOMISION_SAL_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_PEN", OracleDbType.Decimal, request2.P_NCOMISION_PEN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCOMISION_PEN_PR", OracleDbType.Decimal, request2.P_NCOMISION_PEN_PR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRINCIPAL", OracleDbType.Int32, request2.P_NPRINCIPAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSHARE", OracleDbType.Int32, request2.P_NSHARE, ParameterDirection.Input));

                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output) { Size = 9000 };
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Varchar2, result.P_COD_ERR, ParameterDirection.Output) { Size = 9000 };
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                parameter.Add(new OracleParameter("P_NLOCAL", OracleDbType.Int32, request2.P_NLOCAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE_TRANSAC", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_NCOMISSION", OracleDbType.Int32, request.P_NTIP_NCOMISSION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG_COMISSION_PEN", OracleDbType.Int32, request.flagComisionPension, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG_COMISSION_SAL", OracleDbType.Int32, request.flagComisionSalud, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FLAG_IGV_COM", OracleDbType.Int32, request.flagIGV_Comision, ParameterDirection.Input));

                ExecuteVigpTrx(ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_COMER", parameter, connection, trx);

                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = P_COD_ERR.Value.ToString() == "null" ? 0 : Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("InsertQuotationCom", ex.ToString(), "3");
            }

            return result;
        }

        /// <summary>Inserta un cliente colectivo de la cotización. SP PKG_PV_COTIZACION.INS_COTIZACION_COL_PD.</summary>
        /// <remarks>vigp-front no envía QuotationCol; se porta porque la condición del legado no depende del ramo.</remarks>
        private QuotationResponseVM InsertQuotationCol(QuotationCabBM request, QuotizacionColBM request2, DbConnection connection, DbTransaction trx)
        {
            var result = new QuotationResponseVM();

            try
            {
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output) { Size = 9000 };
                var P_NCOD_ERR = new OracleParameter("P_NCOD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, request.P_NBRANCH, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input),
                    new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, request.P_SCLIENT, ParameterDirection.Input),
                    new OracleParameter("P_SCLIENT_C", OracleDbType.Varchar2, request2.sclient, ParameterDirection.Input),
                    new OracleParameter("P_NUSER", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input),
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request2.nid_cotizacion, ParameterDirection.Input),
                    P_MESSAGE,
                    P_NCOD_ERR
                };

                ExecuteVigpTrx(ProcedureName.pkg_Cotizacion + ".INS_COTIZACION_COL_PD", parameter, connection, trx);

                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_NCOD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("InsertQuotationCol", ex.ToString(), "3");
            }

            return result;
        }

        /// <summary>Asocia el id de proceso (trama) a la cotización. SP PKG_PV_COTIZACION.UPD_COTIZACION_NID_PD.</summary>
        private QuotationResponseVM UpdateCodQuotationPD(string cotizacion, QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var result = new QuotationResponseVM();

            try
            {
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output) { Size = 9000 };
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output) { Size = 9000 };
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, request.P_NPRODUCT, ParameterDirection.Input),
                    new OracleParameter("P_NUSERCODE", OracleDbType.Varchar2, request.P_NUSERCODE, ParameterDirection.Input),
                    new OracleParameter("P_NACT_MINA", OracleDbType.Varchar2, request.P_NACT_MINA, ParameterDirection.Input),
                    new OracleParameter("P_SCOD_ACTIVITY_TEC", OracleDbType.Varchar2, request.P_SCOD_ACTIVITY_TEC, ParameterDirection.Input),
                    new OracleParameter("P_NPOLIZA_MATRIZ", OracleDbType.Varchar2, request.P_NPOLIZA_MATRIZ, ParameterDirection.Input),
                    new OracleParameter("P_NCOMISION_SAL_PR", OracleDbType.Varchar2, request.P_NCOMISION_SAL_PR, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, request.P_NBRANCH, ParameterDirection.Input),
                    new OracleParameter("P_NTYPE_PRODUCT", OracleDbType.Varchar2, request.P_NTYPE_PRODUCT, ParameterDirection.Input),
                    new OracleParameter("P_NTYPE_PROFILE", OracleDbType.Varchar2, request.P_NTYPE_PROFILE, ParameterDirection.Input),
                    new OracleParameter("P_NIDPLAN", OracleDbType.Varchar2, request.planId, ParameterDirection.Input),
                    new OracleParameter("P_DEFFECDATE", OracleDbType.Varchar2, request.P_DSTARTDATE, ParameterDirection.Input),
                    new OracleParameter("P_NCAPITAL_PRO", OracleDbType.Varchar2, request.P_NCAPITAL_PRO, ParameterDirection.Input),
                    new OracleParameter("P_NFACTURA_ANTICIPADA", OracleDbType.Varchar2, request.P_NFACTURA_ANTICIPADA, ParameterDirection.Input),
                    P_MESSAGE,
                    P_COD_ERR
                };

                ExecuteVigpTrx(ProcedureName.pkg_Cotizacion + ".UPD_COTIZACION_NID_PD", parameter, connection, trx);

                result.P_MESSAGE = P_MESSAGE.Value.ToString();
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                // Paridad: el legado no registra este error en el log.
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
            }

            return result;
        }

        /// <summary>Datos VIGP de la cotización (aporte, fondo, fecha de abono). SP PKG_PD_PROCCES_QUOTATION_VIGP.INS_COTIZACION_PRE_PD.</summary>
        private QuotationResponseVM InsertQuotationPre(int NID_COTIZACION, QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var result = new QuotationResponseVM();

            try
            {
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NSAVING_TIME", OracleDbType.Int64, 7, ParameterDirection.Input), // Fijo en el legado ("vendrá del tarifario")
                    new OracleParameter("P_CONTRIBUTION", OracleDbType.Double, request.P_CONTRIBUTION, ParameterDirection.Input),
                    new OracleParameter("P_NFUNDS", OracleDbType.Double, request.P_NFUNDS, ParameterDirection.Input),
                    new OracleParameter("P_DDATE_FUND", OracleDbType.Varchar2, ToLegacyShortDate(request.P_DDATE_FUND), ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Int64, request.P_NBRANCH, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int64, request.P_NPRODUCT, ParameterDirection.Input),
                    new OracleParameter("P_NIDPROD", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROSPECT", OracleDbType.Int64, request.P_NID_PROSPECT, ParameterDirection.Input),
                    new OracleParameter("P_NUSERCODE", OracleDbType.Int64, request.P_NUSERCODE, ParameterDirection.Input),
                    new OracleParameter("P_NFACTURA_ANTICIPADA", OracleDbType.Int64, request.P_NFACTURA_ANTICIPADA, ParameterDirection.Input),
                    P_MESSAGE,
                    P_COD_ERR
                };

                ExecuteVigpTrx(ProcedureName.pkg_quotation_process_vigp + ".INS_COTIZACION_PRE_PD", parameter, connection, trx);

                result.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("InsertQuotationPre", ex.ToString(), "3");
            }

            return result;
        }

        /// <summary>Datos del tarifario usados en la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.INS_TARIF_VIGP.</summary>
        private QuotationResponseVM InsertTarifVigp(int NID_COTIZACION, QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var result = new QuotationResponseVM();

            try
            {
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, NID_COTIZACION, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, request.P_NBRANCH, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, request.P_NPRODUCT, ParameterDirection.Input),
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input),
                    new OracleParameter("P_NID_TARIF", OracleDbType.Varchar2, request.P_NID_TARIFF, ParameterDirection.Input),
                    new OracleParameter("P_DESC_TARIF", OracleDbType.Varchar2, request.P_SDESCRIPT_TARIFARIO, ParameterDirection.Input),
                    new OracleParameter("P_NID_TARIFFPLAN", OracleDbType.Varchar2, request.P_NID_TARIFFPLAN, ParameterDirection.Input),
                    new OracleParameter("P_NID_TARIFFPLAN_VERSION", OracleDbType.Varchar2, request.P_NID_TARIFFPLAN_VERSION, ParameterDirection.Input),
                    new OracleParameter("P_NCURRENCY", OracleDbType.Int32, request.P_NCURRENCY, ParameterDirection.Input),
                    new OracleParameter("P_NMODULEC_TARIFARIO", OracleDbType.Int32, request.P_NMODULEC_TARIFARIO, ParameterDirection.Input),
                    new OracleParameter("P_NUNIQUE_PREMIUM", OracleDbType.Double, request.P_NUNIQUE_PREMIUM, ParameterDirection.Input),
                    new OracleParameter("P_NMONTHLY_PREMIUM", OracleDbType.Double, request.P_NMONTHLY_PREMIUM, ParameterDirection.Input),
                    new OracleParameter("P_NEFFECTRATE", OracleDbType.Double, request.P_NEFFECTRATE, ParameterDirection.Input),
                    P_MESSAGE,
                    P_COD_ERR
                };

                ExecuteVigpTrx(ProcedureName.pkg_quotation_process_vigp + ".INS_TARIF_VIGP", parameter, connection, trx);

                result.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
                result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result.P_MESSAGE = ex.ToString();
                result.P_COD_ERR = 1;
                LogControl.save("InsertTarifVigp", ex.ToString(), "3");
            }

            return result;
        }

        /// <summary>Cálculo de la trama dentro de la transacción. SP PKG_PD_VALIDACION_GEN.SP_INS_CAL_COT.</summary>
        private SalidaTramaBaseVM InsReCotizaTrama(validaTramaVM data, DbConnection connection, DbTransaction trx)
        {
            var response = new SalidaTramaBaseVM();
            var parameter = new List<OracleParameter>();
            var flagPM = GenerateFlagPM(data);

            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.codProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PRODUCT", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codTipoNegocio), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, Convert.ToInt32(ELog.obtainConfig("planMaestro" + data.datosPoliza.branch)), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_PROFILE", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codTipoPerfil), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODALITY", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codTipoModalidad), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_EMPLOYEE", OracleDbType.Varchar2, data.datosPoliza.type_employee, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.branch), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_RENOV", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codTipoRenovacion), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codTipoFrecuenciaPago), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOLINVOT", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codTipoFacturacion), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCIUU", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.CodActividadRealizar), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCURRENCY", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codMon), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE_POL", OracleDbType.Varchar2, data.datosPoliza.InicioVigPoliza, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_POL", OracleDbType.Varchar2, data.datosPoliza.FinVigPoliza, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE_ASE", OracleDbType.Varchar2, data.datosPoliza.InicioVigAsegurado, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Varchar2, data.datosPoliza.FinVigAsegurado, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STYPE_TRANSAC", OracleDbType.Varchar2, data.datosPoliza.trxCode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, Convert.ToInt32(data.codUsuario), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM", OracleDbType.Double, Convert.ToDouble(data.premium), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMON_PLA", OracleDbType.Decimal, data.montoPlanilla, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCAN_TRAB", OracleDbType.Int64, Convert.ToInt64(data.CantidadTrabajadores), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codTipoProducto), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NFLAG", OracleDbType.Int32, 1, ParameterDirection.Input)); // 0 trama / 1 sin trama
                parameter.Add(new OracleParameter("P_NFLAG_SA", OracleDbType.Int32, Convert.ToInt32(data.flag), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.nid_cotizacion), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, Convert.ToInt32(data.type_mov), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SAPLICACION", OracleDbType.Varchar2, data.codAplicacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUMN", OracleDbType.Double, Convert.ToDouble(data.premium), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUMN_ANU", OracleDbType.Double, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLIZA_MATRIZ", OracleDbType.Int32, flagPM, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIPO_FACTURACION", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.codTipoFacturacion), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUMN_ASEG", OracleDbType.Double, Convert.ToDouble(data.asegPremium), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIGV_ASEG", OracleDbType.Double, Convert.ToDouble(data.asegIgv), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUMT_ASEG", OracleDbType.Double, Convert.ToDouble(data.asegPremiumTotal), ParameterDirection.Input));

                var P_COD_ERR = new OracleParameter("P_ERROR", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                parameter.Add(new OracleParameter("P_PRORRATDATE", OracleDbType.Varchar2, data.datosPoliza.fechaProrrateo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_OCCUPATION", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.occupation), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NROCUOTAS", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.nroCuotas), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ACTIVITY", OracleDbType.Int32, Convert.ToInt32(data.datosPoliza.activity), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA", OracleDbType.Decimal, data.ntasa_tariff, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUMN_PRO", OracleDbType.Double, Convert.ToDouble(data.premium_pro), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUMN_ASEG_PRO", OracleDbType.Double, Convert.ToDouble(data.asegPremium_pro), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIGV_ASEG_PRO", OracleDbType.Double, Convert.ToDouble(data.asegIgv_pro), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUMT_ASEG_PRO", OracleDbType.Double, Convert.ToDouble(data.asegPremiumTotal_pro), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTASA_PRO", OracleDbType.Decimal, data.tasaProp, ParameterDirection.Input));

                ExecuteVigpTrx(ProcedureName.pkg_ValidadorGenPD + ".SP_INS_CAL_COT", parameter, connection, trx);

                response.P_COD_ERR = P_COD_ERR.Value.ToString();
                response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = "1";
                response.P_MESSAGE = ex.ToString();
                LogControl.save("InsReCotizaTrama", ex.ToString(), "3");
            }

            return response;
        }

        /// <summary>Borra las respuestas previas del perfilamiento. SP PKG_PD_PROCCES_QUOTATION_VIGP.DELETE_PERFILAMIENTO_ANSWERS.</summary>
        private PerfilamientoVM DeleteAnswersScoring(int id_cotizacion, int ramo, int cod_prd, DbConnection connection, DbTransaction trx)
        {
            var result = new PerfilamientoVM();

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, id_cotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, ramo, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, cod_prd, ParameterDirection.Input),
                    P_NCODE,
                    P_SMESSAGE
                };

                ExecuteVigpTrx(ProcedureName.pkg_quotation_process_vigp + ".DELETE_PERFILAMIENTO_ANSWERS", parameter, connection, trx);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("DELETE_PERFILAMIENTO_ANSWERS", ex.ToString(), "3");
            }

            return result;
        }

        /// <summary>Graba una respuesta del perfilamiento. SP PKG_PD_PROCCES_QUOTATION_VIGP.INS_PERFILAMIENTO_ANSWER.</summary>
        private GenericResponseVM InsRegisterPerfilamiento(PefilamietoItem data, int id_cotizacion, int ramo, int cod_prd, DbConnection connection, DbTransaction trx)
        {
            var result = new GenericResponseVM();

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, id_cotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, ramo, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, cod_prd, ParameterDirection.Input),
                    new OracleParameter("P_NQUESTION", OracleDbType.Int32, data.P_NQUESTION, ParameterDirection.Input),
                    new OracleParameter("P_SANSWER", OracleDbType.Varchar2, 4, data.P_SANSWER, ParameterDirection.Input),
                    P_NCODE,
                    P_MESSAGE
                };

                ExecuteVigpTrx(ProcedureName.pkg_quotation_process_vigp + ".INS_PERFILAMIENTO_ANSWER", parameter, connection, trx);

                result.ErrorCode = Convert.ToInt32(P_NCODE.Value.ToString());
                result.MessageError = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                result.ErrorCode = 1;
                result.MessageError = ex.ToString();
                LogControl.save("InsRegisterPerfilamiento", ex.ToString(), "3");
            }

            return result;
        }

        /// <summary>Recalcula el scoring del perfilamiento. SP PKG_PD_PROCCES_QUOTATION_VIGP.UPD_SCORING_PERFILAMIENTO.</summary>
        private PerfilamientoVM UpdScoringPerfilamiento(int id_cotizacion, int ramo, int cod_prd, DbConnection connection, DbTransaction trx)
        {
            var result = new PerfilamientoVM();

            try
            {
                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_SUM_SCORING = new OracleParameter("P_SUM_SCORING", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_DESC_SCORING = new OracleParameter("P_DESC_SCORING", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var P_RECOMENDACION = new OracleParameter("P_RECOMENDACION", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, id_cotizacion, ParameterDirection.Input),
                    new OracleParameter("P_NBRANCH", OracleDbType.Int32, ramo, ParameterDirection.Input),
                    new OracleParameter("P_NPRODUCT", OracleDbType.Int32, cod_prd, ParameterDirection.Input),
                    P_NCODE,
                    P_SUM_SCORING,
                    P_DESC_SCORING,
                    P_RECOMENDACION
                };

                ExecuteVigpTrx(ProcedureName.pkg_quotation_process_vigp + ".UPD_SCORING_PERFILAMIENTO", parameter, connection, trx);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SUM_SCORING = P_SUM_SCORING.Value.ToString();
                result.P_DESC_SCORING = P_DESC_SCORING.Value.ToString();
                result.P_RECOMENDACION = P_RECOMENDACION.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_SUM_SCORING = "";
                result.P_DESC_SCORING = "";
                result.P_RECOMENDACION = "";
                LogControl.save("UpdScoringPerfilamiento", ex.ToString(), "3");
            }

            return result;
        }

        // =====================================================================
        // Privados: armado de datos
        // =====================================================================

        /// <summary>Fecha de texto a "dd/MM/yyyy" (Convert.ToDateTime(x).ToString("dd/MM/yyyy") del legado, cultura es-MX).</summary>
        private static string ToLegacyShortDate(string value) => ParseLegacyDate(value).ToString("dd/MM/yyyy", LegacyCulture);

        /// <summary>Flag de póliza matriz para SP_INS_CAL_COT (mismo cálculo que el legado).</summary>
        private static int GenerateFlagPM(validaTramaVM data)
        {
            int flagPM;

            try
            {
                flagPM = Convert.ToBoolean(data.PolizaMatriz) ? 1 : 0;
            }
            catch (Exception)
            {
                if (!string.IsNullOrEmpty(data.PolizaMatriz))
                {
                    flagPM = new[] { "0", "1" }.Contains((string)data.PolizaMatriz) ? Convert.ToInt32(data.PolizaMatriz) : 0;
                }
                else
                {
                    flagPM = 0;
                }
            }

            return flagPM;
        }

        /// <summary>
        /// DataTable para TBL_PD_COTIZACION_REGLAS (columnas en el orden de la tabla: OracleBulkCopy mapea por posición).
        /// </summary>
        /// <remarks>
        /// Paridad: dentro del bucle de reglas el legado asigna varias columnas a la fila de la categoría (dr) en lugar de a
        /// la de la regla (dr2), p. ej. STYPE_TRANSAC. Se mantiene igual para no cambiar lo que se graba.
        /// </remarks>
        private static DataTable GenerateDataTableRulesVigp(TariffPlanBussinessRulesVigp request, validaTramaVM info)
        {
            var dt = new DataTable();

            var column = new DataColumn("NID_PROC");
            var column2 = new DataColumn("NID_COTIZACION", typeof(int));
            var column3 = new DataColumn("NBRANCH", typeof(int));
            var column4 = new DataColumn("NPRODUCT", typeof(int));
            var column5 = new DataColumn("STYPE_TRANSAC");
            var column6 = new DataColumn("NRULE");
            var column7 = new DataColumn("SIDRULE");
            var column8 = new DataColumn("NCODE");
            var column9 = new DataColumn("NORDER");
            var column10 = new DataColumn("STYPE");
            var column11 = new DataColumn("SDESCRIPT");
            var column12 = new DataColumn("NRANGEMIN", typeof(int));
            var column13 = new DataColumn("NRANGEMAX", typeof(int));
            var column14 = new DataColumn("SRANGETYPE");
            var column15 = new DataColumn("SCONDITION");
            var column16 = new DataColumn("SVALUES");
            var column17 = new DataColumn("NINCLUSION", typeof(int));
            var column18 = new DataColumn("NVALIDATE", typeof(int));
            var column19 = new DataColumn("DCOMPDATE", typeof(DateTime));
            var column20 = new DataColumn("DNULLDATE", typeof(DateTime));
            var column21 = new DataColumn("SOPERATION");
            var column22 = new DataColumn("SCONDITION2");
            var column23 = new DataColumn("SCONDITION_TYPE");
            var column24 = new DataColumn("SREQUIREMENT");
            var column25 = new DataColumn("SCLIENT_TYPE");
            var column26 = new DataColumn("SQUOTATION_TYPE");
            var column27 = new DataColumn("SSTATE");
            var column28 = new DataColumn("NCATEGORY", typeof(int));
            var column29 = new DataColumn("NTYPE", typeof(int));
            var column30 = new DataColumn("NVALUE", typeof(int));
            var column31 = new DataColumn("NVALUE2", typeof(int));
            var column32 = new DataColumn("NID_CATEGORY");
            var column33 = new DataColumn("NKEY", typeof(int));
            var column34 = new DataColumn("SAPPROVAL");

            column12.AllowDBNull = true;
            column13.AllowDBNull = true;
            column14.AllowDBNull = true;
            column17.AllowDBNull = true;
            column18.AllowDBNull = true;
            column28.AllowDBNull = true;
            column29.AllowDBNull = true;
            column30.AllowDBNull = true;
            column31.AllowDBNull = true;
            column33.AllowDBNull = true;

            dt.Columns.AddRange(new[]
            {
                column, column2, column3, column4, column5, column6, column7, column8, column9, column10,
                column11, column12, column13, column14, column15, column16, column17, column18, column19, column20,
                column21, column22, column23, column24, column25, column26, column27, column28, column29, column30,
                column31, column32, column33, column34
            });

            foreach (var category in request.Acategories) // Categorías
            {
                DataRow dr = dt.NewRow();
                dr["NID_PROC"] = info.codProceso;
                dr["NID_COTIZACION"] = info.nroCotizacion == null ? 0 : info.nroCotizacion;
                dr["NBRANCH"] = info.datosPoliza.branch;
                dr["NPRODUCT"] = info.datosPoliza.codTipoProducto;
                dr["STYPE_TRANSAC"] = info.datosPoliza.typeTransac;
                dr["NRULE"] = null;
                dr["SIDRULE"] = null;
                dr["NCODE"] = null;
                dr["NORDER"] = null;
                dr["STYPE"] = null;
                dr["SDESCRIPT"] = category.Description.ToString();
                dr["NRANGEMIN"] = DBNull.Value;
                dr["NRANGEMAX"] = DBNull.Value;
                dr["SRANGETYPE"] = null;
                dr["SCONDITION"] = null;
                dr["SVALUES"] = null;
                dr["NINCLUSION"] = DBNull.Value;
                dr["NVALIDATE"] = DBNull.Value;
                dr["DCOMPDATE"] = DateTime.Now;
                dr["DNULLDATE"] = DBNull.Value;
                dr["SOPERATION"] = null;
                dr["SCONDITION2"] = null;
                dr["SCONDITION_TYPE"] = null;
                dr["SREQUIREMENT"] = null;
                dr["SCLIENT_TYPE"] = null;
                dr["SAPPROVAL"] = null;
                dr["SQUOTATION_TYPE"] = null;
                dr["SSTATE"] = null;
                dr["NCATEGORY"] = DBNull.Value;
                dr["NTYPE"] = DBNull.Value;
                dr["NVALUE"] = DBNull.Value;
                dr["NVALUE2"] = DBNull.Value;
                dr["NID_CATEGORY"] = category.Id.ToString();
                dr["NKEY"] = DBNull.Value;

                dt.Rows.Add(dr);

                foreach (var rule in category.Adata) // Reglas
                {
                    DataRow dr2 = dt.NewRow();

                    dr2["NID_PROC"] = info.codProceso;
                    dr2["NID_COTIZACION"] = info.nroCotizacion == null ? 0 : info.nroCotizacion;
                    dr2["NBRANCH"] = info.datosPoliza.branch;
                    dr2["NPRODUCT"] = info.datosPoliza.codTipoProducto;
                    dr["STYPE_TRANSAC"] = info.datosPoliza.typeTransac; // (sic) fila de la categoría, como el legado
                    dr2["NRULE"] = rule.Nid.ToString();
                    dr2["SIDRULE"] = null;
                    dr["NCODE"] = null;
                    dr["NORDER"] = null;
                    dr["STYPE"] = null;
                    dr2["SDESCRIPT"] = rule.Sdescription == null ? "" : rule.Sdescription;
                    dr2["NRANGEMIN"] = rule.NstartRange == null ? DBNull.Value : (object)rule.NstartRange;
                    dr2["NRANGEMAX"] = rule.NendRange == null ? DBNull.Value : (object)rule.NendRange;
                    dr["SRANGETYPE"] = null;
                    dr["SCONDITION"] = null;
                    dr["SVALUES"] = null;
                    dr["NINCLUSION"] = DBNull.Value;
                    dr["NVALIDATE"] = DBNull.Value;
                    dr2["DCOMPDATE"] = DateTime.Now;
                    dr2["DNULLDATE"] = DBNull.Value;
                    dr["SOPERATION"] = null;
                    dr["SCONDITION2"] = null;
                    dr["SCONDITION_TYPE"] = null;
                    dr["SREQUIREMENT"] = null;
                    dr["SCLIENT_TYPE"] = null;
                    dr["SAPPROVAL"] = null;
                    dr["SQUOTATION_TYPE"] = null;
                    dr2["SSTATE"] = rule.Sstate == null ? "" : rule.Sstate.ToString();
                    dr2["NCATEGORY"] = rule.Ncategory;
                    dr2["NTYPE"] = rule.Ntype;
                    dr2["NVALUE"] = rule.Nvalue == null ? DBNull.Value : (object)rule.Nvalue;
                    dr2["NVALUE2"] = rule.Nvalue2 == null ? DBNull.Value : (object)rule.Nvalue2;
                    dr2["NID_CATEGORY"] = category.Id.ToString();
                    dr2["NKEY"] = rule.Nkey.ToString();

                    dt.Rows.Add(dr2);
                }
            }

            return dt;
        }

        /// <summary>
        /// DataTable para TBL_PD_COTIZACION_SURCHARGE (columnas en el orden de la tabla: OracleBulkCopy mapea por posición).
        /// </summary>
        private static DataTable GenerateDataTableCostsVigp(TariffPlanCategoriesCostsVigp request, validaTramaVM info)
        {
            var dt = new DataTable();

            var column = new DataColumn("NID_COTIZACION", typeof(int));
            var column2 = new DataColumn("NID_PROC");
            var column3 = new DataColumn("NBRANCH", typeof(int));
            var column4 = new DataColumn("NPRODUCT", typeof(int));
            var column5 = new DataColumn("NMODULEC", typeof(int));
            var column6 = new DataColumn("NCOD_SURCHARGE");
            var column7 = new DataColumn("SDESC_SURCHARGE");
            var column8 = new DataColumn("NPERCENT", typeof(decimal));
            var column9 = new DataColumn("NAMOUNT", typeof(decimal));
            var column10 = new DataColumn("DEFFECDATE", typeof(DateTime));
            var column11 = new DataColumn("DEXPIRDAT", typeof(DateTime));
            var column12 = new DataColumn("DNULLDATE", typeof(DateTime));
            var column13 = new DataColumn("DCOMPDATE", typeof(DateTime));
            var column14 = new DataColumn("NUSERCODE", typeof(int));
            var column15 = new DataColumn("NSTATREGT", typeof(int));
            var column16 = new DataColumn("SSURCHARGEUSE");
            var column17 = new DataColumn("NIGV", typeof(int));
            var column18 = new DataColumn("ID_CATEGORY", typeof(int));
            var column19 = new DataColumn("NTYPE", typeof(int));
            var column20 = new DataColumn("NPAY_FREQ", typeof(int));
            var column21 = new DataColumn("SCOMMENT", typeof(int));
            var column22 = new DataColumn("SDOCUMENT_LOCATION", typeof(int));
            var column23 = new DataColumn("NKEY", typeof(int));

            column.AllowDBNull = true;
            column3.AllowDBNull = true;
            column4.AllowDBNull = true;
            column5.AllowDBNull = true;
            column8.AllowDBNull = true;
            column9.AllowDBNull = true;
            column10.AllowDBNull = true;
            column11.AllowDBNull = true;
            column12.AllowDBNull = true;
            column13.AllowDBNull = true;
            column14.AllowDBNull = true;
            column15.AllowDBNull = true;
            column17.AllowDBNull = true;
            column18.AllowDBNull = true;
            column19.AllowDBNull = true;
            column20.AllowDBNull = true;
            column21.AllowDBNull = true;
            column22.AllowDBNull = true;
            column23.AllowDBNull = true;

            dt.Columns.AddRange(new[]
            {
                column, column2, column3, column4, column5, column6, column7, column8, column9, column10,
                column11, column12, column13, column14, column15, column16, column17, column18, column19, column20,
                column21, column22, column23
            });

            foreach (var category in request.Acategories) // Categorías
            {
                DataRow dr = dt.NewRow();
                dr["NID_COTIZACION"] = info.nroCotizacion == null ? 0 : info.nroCotizacion;
                dr["NID_PROC"] = info.codProceso;
                dr["NBRANCH"] = info.datosPoliza.branch;
                dr["NPRODUCT"] = info.datosPoliza.codTipoProducto;
                dr["NMODULEC"] = DBNull.Value;
                dr["NCOD_SURCHARGE"] = DBNull.Value;
                dr["SDESC_SURCHARGE"] = category.Description;
                dr["NPERCENT"] = DBNull.Value;
                dr["NAMOUNT"] = DBNull.Value;
                dr["DEFFECDATE"] = DateTime.Now;
                dr["DEXPIRDAT"] = DBNull.Value;
                dr["DNULLDATE"] = DBNull.Value;
                dr["DCOMPDATE"] = DateTime.Now;
                dr["NUSERCODE"] = int.Parse(info.codUsuario);
                dr["NSTATREGT"] = DBNull.Value;
                dr["SSURCHARGEUSE"] = null;
                dr["NIGV"] = DBNull.Value;
                dr["ID_CATEGORY"] = category.Id;
                dr["NTYPE"] = DBNull.Value;
                dr["NPAY_FREQ"] = DBNull.Value;
                dr["SCOMMENT"] = DBNull.Value;
                dr["SDOCUMENT_LOCATION"] = DBNull.Value;
                dr["NKEY"] = DBNull.Value;

                dt.Rows.Add(dr);

                foreach (var cost in category.Adata) // Costos
                {
                    DataRow dr2 = dt.NewRow();
                    dr2["NID_COTIZACION"] = info.nroCotizacion == null ? 0 : info.nroCotizacion;
                    dr2["NID_PROC"] = info.codProceso;
                    dr2["NBRANCH"] = info.datosPoliza.branch;
                    dr2["NPRODUCT"] = info.datosPoliza.codTipoProducto;
                    dr2["NMODULEC"] = DBNull.Value;
                    dr2["NCOD_SURCHARGE"] = cost.Nid;
                    dr2["SDESC_SURCHARGE"] = cost.Sdescription;

                    if (cost.Ntype == 2)
                    {
                        dr2["NPERCENT"] = cost.Ncost;
                        dr2["NAMOUNT"] = DBNull.Value;
                    }
                    else
                    {
                        dr2["NPERCENT"] = DBNull.Value;
                        dr2["NAMOUNT"] = cost.Ncost;
                    }

                    dr2["DEFFECDATE"] = DateTime.Now;
                    dr2["DEXPIRDAT"] = DBNull.Value;
                    dr2["DNULLDATE"] = DBNull.Value;
                    dr2["DCOMPDATE"] = DateTime.Now;
                    dr2["NUSERCODE"] = int.Parse(info.codUsuario);
                    dr2["NSTATREGT"] = DBNull.Value;
                    dr2["SSURCHARGEUSE"] = null;
                    dr2["NIGV"] = DBNull.Value;
                    dr2["ID_CATEGORY"] = cost.Ncategory;
                    dr2["NTYPE"] = cost.Ntype;

                    var freqPd = GetPayFreqPDVigp(cost.Nfrecuency);
                    dr2["NPAY_FREQ"] = freqPd == null ? DBNull.Value : (object)freqPd;

                    dr2["SCOMMENT"] = DBNull.Value;
                    dr2["SDOCUMENT_LOCATION"] = DBNull.Value;
                    dr2["NKEY"] = cost.Nkey;

                    dt.Rows.Add(dr2);
                }
            }

            return dt;
        }

        /// <summary>Frecuencia de pago del tarifario a la de PD (mismo mapeo que el legado).</summary>
        private static int? GetPayFreqPDVigp(int? payFreqTariff)
        {
            switch (payFreqTariff)
            {
                case (int)PayFreqTariff.UNICO:
                    return (int)PayFreqPD.UNICO;
                case (int)PayFreqTariff.MENSUAL:
                case (int)PayFreqTariff.TRIMESTRAL:
                case (int)PayFreqTariff.SEMESTRAL:
                case (int)PayFreqTariff.ANUAL:
                    return (int)PayFreqPD.MENSUAL; // (sic) el legado mapea todas estas a MENSUAL
                default:
                    return null;
            }
        }

        /// <summary>Normaliza los campos dynamic de la respuesta del tarifario (ver <see cref="VigpLegacyJson"/>).</summary>
        private static void NormalizeTariffDynamics(TariffPlanVigpVM response)
        {
            var data = response?.Data;
            if (data == null) return;

            if (data.Acovers != null)
            {
                foreach (var cover in data.Acovers)
                {
                    cover.NcoverRate = VigpLegacyJson.Normalize((object)cover.NcoverRate);
                    cover.NmortalityRate = VigpLegacyJson.Normalize((object)cover.NmortalityRate);
                }
            }

            if (data.ObussinessRules?.Acategories != null)
            {
                foreach (var category in data.ObussinessRules.Acategories)
                {
                    if (category.Adata == null) continue;

                    foreach (var rule in category.Adata)
                    {
                        rule.NstartRange = VigpLegacyJson.Normalize((object)rule.NstartRange);
                        rule.NendRange = VigpLegacyJson.Normalize((object)rule.NendRange);
                        rule.Nvalue = VigpLegacyJson.Normalize((object)rule.Nvalue);
                        rule.Nvalue2 = VigpLegacyJson.Normalize((object)rule.Nvalue2);
                    }
                }
            }
        }
    }

    /// <summary>
    /// Compatibilidad de las propiedades <c>dynamic</c> con el legado.
    /// </summary>
    /// <remarks>
    /// Con Newtonsoft (legado) una propiedad dynamic/object recibía el valor primitivo (long, double, string, bool o null).
    /// System.Text.Json deja un JsonElement, con el que fallan los casts dinámicos ((decimal)x, Convert.ToBoolean(x)),
    /// los parámetros Oracle y las columnas de DataTable. Normalize devuelve lo mismo que dejaba Newtonsoft
    /// (los objetos/arreglos JSON se dejan como JsonElement).
    /// </remarks>
    public static class VigpLegacyJson
    {
        public static object Normalize(object value)
        {
            if (value is not JsonElement element) return value;

            switch (element.ValueKind)
            {
                case JsonValueKind.Null:
                case JsonValueKind.Undefined:
                    return null;
                case JsonValueKind.True:
                    return true;
                case JsonValueKind.False:
                    return false;
                case JsonValueKind.String:
                    return element.GetString();
                case JsonValueKind.Number:
                    // Entero => long; con decimales => double (como Newtonsoft). El cast a object evita que el ternario promueva long a double.
                    return element.TryGetInt64(out long l) ? (object)l : element.GetDouble();
                default:
                    return element;
            }
        }
    }
}
