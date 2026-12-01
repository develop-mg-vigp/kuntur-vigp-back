using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Encodings.Web;
using System.Text.Json;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Datos complementarios del contratante/asegurado de la cotización VIGP (ocupación, FATCA, sujeto obligado, socios)
    /// y limpieza de beneficiarios de la trama (CleanBeneficiar).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (UpdDataComplementaryVIGP, CleanBeneficiar).
    /// </summary>
    public class VigpDataComplementaryDA : VidaInversionDABase
    {
        // El legado serializa P_SOCIETARIOS con Newtonsoft (incluye nulos, nombres tal cual). JsonHelper omite nulos,
        // así que aquí se usan opciones propias para que el SP reciba las mismas claves.
        private static readonly JsonSerializerOptions SocietariosJsonOptions = new JsonSerializerOptions
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        /// <summary>Actualiza los datos complementarios del cliente (P_NCODE 0 = OK).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_DATOS_COMPLEMENTARIOS_VIGP</remarks>
        public ResponseVIGPVM UpdDataComplementaryVIGP(DatosComplentariosVIGPBM data)
        {
            string storeprocedure = ProcedureName.pkg_quotation_process_vigp + ".SP_UPD_DATOS_COMPLEMENTARIOS_VIGP";
            var parameter = new List<OracleParameter>();
            var result = new ResponseVIGPVM();
            OracleDataReader odr = null;

            try
            {
                string jsonSocietarios = JsonSerializer.Serialize(data.P_SOCIETARIOS, SocietariosJsonOptions);

                // Orden de parámetros = el del legado (Oracle enlaza por posición).
                parameter.Add(new OracleParameter("P_NID_PROSPECT", OracleDbType.Int32, data.P_NID_PROSPECT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION.HasValue ? (object)data.P_NID_COTIZACION.Value : DBNull.Value, ParameterDirection.Input));   // VIGP-KAFG 02/04/2025
                parameter.Add(new OracleParameter("P_NTYPE_CLIENT", OracleDbType.Int32, data.P_NTYPE_CLIENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SNUMBER_DOCUMENT", OracleDbType.Varchar2, string.IsNullOrWhiteSpace(data.P_SNUMBER_DOCUMENT) ? (object)DBNull.Value : data.P_SNUMBER_DOCUMENT, ParameterDirection.Input));   // VIGP-KAFG 02/04/2025
                parameter.Add(new OracleParameter("P_NOCCUPATION", OracleDbType.Int32, data.P_NOCCUPATION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NNATUSA", OracleDbType.Int32, data.P_NNATUSA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NCONPARGC", OracleDbType.Int32, data.P_NCONPARGC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOFISTRI", OracleDbType.Int32, data.P_NOFISTRI, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOBLIGATED_SUBJECT", OracleDbType.Int32, data.P_NOBLIGATED_SUBJECT, ParameterDirection.Input));   // VIGP-KAFG 02/04/2025
                parameter.Add(new OracleParameter("P_NCALIDAD_SOCIO", OracleDbType.Int32, data.P_NCALIDAD_SOCIO, ParameterDirection.Input));   // VIGP-KAFG 10/07/2025
                parameter.Add(new OracleParameter("P_SOCIETARIOS", OracleDbType.Varchar2, jsonSocietarios, ParameterDirection.Input));  // VIGP-KAFG 10/07/2025
                parameter.Add(new OracleParameter("P_USER", OracleDbType.Int32, data.P_USER, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCENTRO_TRABAJO", OracleDbType.Varchar2, string.IsNullOrWhiteSpace(data.P_SCENTRO_TRABAJO) ? (object)DBNull.Value : data.P_SCENTRO_TRABAJO, ParameterDirection.Input));   // VIGP-KAFG 08/07/2025
                parameter.Add(new OracleParameter("P_SCARGO", OracleDbType.Varchar2, string.IsNullOrWhiteSpace(data.P_SCARGO) ? (object)DBNull.Value : data.P_SCARGO, ParameterDirection.Input));   // VIGP-KAFG 08/07/2025

                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };

                parameter.Add(P_NCODE);
                parameter.Add(P_MESSAGE);

                odr = (OracleDataReader)ExecuteVigp(storeprocedure, parameter);

                result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                // Paridad: el legado devuelve el detalle de la excepción en P_MESSAGE.
                result.P_NCODE = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("UpdDataComplementaryVIGP", ex.ToString(), "6");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>
        /// Borra los beneficiarios cargados en la trama del proceso (CodigoProceso) antes de volver a grabarlos.
        /// SP PKG_PD_VALIDACION_GEN.SP_CLEAN_BENEFICIAR.
        /// </summary>
        /// <remarks>
        /// Paridad (rareza del legado): si el SP lanza excepción solo se registra en el log y se responde codError 0
        /// (como si hubiera ido bien), así que CleanBeneficiar sigue con la grabación de beneficiarios.
        /// </remarks>
        public validaTramaVM CleanBeneficiar(QuotationCabBM data)
        {
            string sPackageName = ProcedureName.pkg_ValidadorGenPD + ".SP_CLEAN_BENEFICIAR";
            var response = new validaTramaVM();
            OracleDataReader odr = null;

            try
            {
                var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, response.codError, ParameterDirection.Output) { Size = 9000 };
                var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, response.desError, ParameterDirection.Output) { Size = 9000 };
                var parameter = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.CodigoProceso, ParameterDirection.Input),
                    P_COD_ERR,
                    P_MESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(sPackageName, parameter);

                response.codError = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.desError = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("CleanBeneficiar", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }
    }
}
