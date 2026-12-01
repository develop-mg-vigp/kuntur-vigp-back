using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Acceso a BD de los documentos de la cotización VIGP (regeneración y estado de firma).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (ReGenDocumentsVIGP, UpdateSignatureStatus).
    /// </summary>
    /// <remarks>
    /// En el legado la lectura/escritura de carpetas del NAS también estaba en QuotationDA; aquí pasa a VigpDocumentCORE
    /// y este DA queda solo con los SPs. Cambia el ejecutor (<see cref="VidaInversionDABase.ExecuteVigp"/>, INSUDB@VISUALTIME7).
    /// </remarks>
    public class VigpDocumentDA : VidaInversionDABase
    {
        /// <summary>Marca en BD los documentos de la cotización para que se vuelvan a generar.</summary>
        /// <remarks>
        /// SP: PKG_PD_PROSPECTS.SP_REGEN_DOCUMENTOS_VIGP.
        /// Lanza la excepción del SP: en el legado el SP y el borrado de carpetas estaban en el mismo try, y si el SP
        /// fallaba no se borraba nada y se devolvía 1. VigpDocumentCORE.ReGenDocumentsVIGP mantiene ese comportamiento.
        /// </remarks>
        public void ReGenDocumentsVIGP(DatosReGenDocumentosVIGP data)
        {
            string storeprocedure = ProcedureName.pkg_Prospect + ".SP_REGEN_DOCUMENTOS_VIGP";
            var parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                // Orden de parámetros = el del legado (Oracle enlaza por posición).
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NDOC", OracleDbType.Int32, data.P_NDOCUMENT, ParameterDirection.Input));

                odr = (OracleDataReader)ExecuteVigp(storeprocedure, parameter);
            }
            finally { ELog.CloseConnection(odr); }
        }

        /// <summary>Actualiza el estado de firma de la cotización (ErrorCode 0 = OK).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS</remarks>
        public SignatureStatusVM UpdateSignatureStatus(SignatureStatusBM data)
        {
            string storedProcedure = ProcedureName.pkg_quotation_process_vigp + ".SP_UPD_SIGNATURE_STATUS";
            var parameter = new List<OracleParameter>();
            var result = new SignatureStatusVM();
            OracleDataReader odr = null;

            try
            {
                // Orden de parámetros = el del legado (Oracle enlaza por posición).
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSTATE_SIGN", OracleDbType.Int32, data.P_NSTATE_SIGN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NINSDOC_CHANGSIGN", OracleDbType.Int32, data.P_NINSDOC_CHANGSIGN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_OPCION", OracleDbType.Int32, (data.P_OPCION ?? 0), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_USER", OracleDbType.Varchar2, data.P_USER, ParameterDirection.Input));

                var P_N_CODE = new OracleParameter("P_N_CODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_S_MESSAGE = new OracleParameter("P_S_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };

                parameter.Add(P_N_CODE);
                parameter.Add(P_S_MESSAGE);

                odr = (OracleDataReader)ExecuteVigp(storedProcedure, parameter);

                result.ErrorCode = Convert.ToInt32(P_N_CODE.Value.ToString());
                result.MessageError = Convert.ToString(P_S_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                // Paridad: el legado devuelve el detalle de la excepción en MessageError.
                result.ErrorCode = 1;
                result.MessageError = ex.ToString();
                LogControl.save("UpdateSignatureStatus", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>
        /// Parámetro de SP_REA_PARAM_CONFIG del esquema VIGP (SIZE_IMG, SIZE_DOC, UPLOAD_RATE_LIMIT_*), para la política
        /// de validación de adjuntos. Cadena vacía si no existe o hay error.
        /// </summary>
        public string ReadParamConfig(string param) => GetParamConfig(param);
    }
}
