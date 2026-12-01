using System;
using System.Linq;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SourceXClientModel.BindingModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Datos complementarios del contratante/asegurado de la cotización VIGP y regrabación de beneficiarios.
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (UpdDataComplementaryVIGP solo delega en el DA)
    /// y QuotationController.CleanBeneficiar (la orquestación estaba en el controlador; aquí queda en el CORE).
    /// </summary>
    public class VigpDataComplementaryCORE
    {
        /// <summary>Rol de beneficiario en SP_INS_TBL_PD_CLIENT_AGE_STATUS.</summary>
        private const int RoleBeneficiario = 16;

        private readonly VigpDataComplementaryDA _dataComplementaryDA;
        private readonly VigpGenerateQuotationDA _generateDA;

        public VigpDataComplementaryCORE(VigpDataComplementaryDA dataComplementaryDA, VigpGenerateQuotationDA generateDA)
        {
            _dataComplementaryDA = dataComplementaryDA;
            _generateDA = generateDA;
        }

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_DATOS_COMPLEMENTARIOS_VIGP</remarks>
        public ResponseVIGPVM UpdDataComplementaryVIGP(DatosComplentariosVIGPBM data) => _dataComplementaryDA.UpdDataComplementaryVIGP(data);

        /// <summary>
        /// Vuelve a grabar los beneficiarios de la cotización: borra los del proceso, inserta la lista recibida en la
        /// trama, genera los beneficiarios y registra si cada uno es mayor o menor de edad.
        /// Recibe el texto del campo "objeto" del multipart (QuotationCabBM en JSON). codError 0 = OK.
        /// </summary>
        /// <remarks>
        /// SPs: PKG_PD_VALIDACION_GEN.SP_CLEAN_BENEFICIAR, SP_INSERT_TBL_PD_CARGA_MAS_SCTR (por beneficiario),
        /// PKG_PD_VALIDACION_GEN.SP_GEN_BENEFICIARIO, PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_TBL_PD_CLIENT_AGE_STATUS
        /// (por beneficiario). Los tres últimos reutilizan VigpGenerateQuotationDA (ya portados para GenerateQuotation).
        /// <para>Paridad (rarezas del legado que se mantienen):</para>
        /// <list type="bullet">
        /// <item>Sin try: "objeto" ausente, JSON inválido, List_beneficiary nulo o NumeroCotizacion nulo con
        /// beneficiarios → excepción y HTTP 500.</item>
        /// <item>Si falla la inserción en la trama responde desError pero codError 0 (el front lo toma como éxito).</item>
        /// <item>Si SP_GEN_BENEFICIARIO devuelve "-1" marca codError 1 pero sigue con la edad de los beneficiarios.</item>
        /// <item>nid_proc de cada beneficiario es el que manda el front (aquí no se regenera, a diferencia de GenerateQuotation).</item>
        /// <item>El front no envía P_NBRANCH: a SP_GEN_BENEFICIARIO llega "0" como en el legado.</item>
        /// </list>
        /// </remarks>
        public validaTramaVM CleanBeneficiar(string objeto)
        {
            var response = new validaTramaVM();

            // Como JsonConvert.DeserializeObject(null) del legado: si el campo no vino, se lanza.
            if (objeto == null)
            {
                throw new ArgumentNullException("value");
            }

            var cotizacion = JsonHelper.Deserialize<QuotationCabBM>(objeto);

            foreach (var item in cotizacion.List_beneficiary) // Código de sexo => letra
            {
                if (item.ssexclien == "1")
                {
                    item.ssexclien = "M";
                }
                else if (item.ssexclien == "2")
                {
                    item.ssexclien = "F";
                }
            }

            var clean_response = _dataComplementaryDA.CleanBeneficiar(cotizacion);

            if (clean_response.codError == 1)
            {
                response.codError = 1;
                response.desError = "Ocurrió un error al eliminar los registros.";
                return response;
            }

            if (cotizacion.List_beneficiary.Count() <= 0)
            {
                return response;
            }

            SalidaTramaBaseVM save_beneficiaries = _generateDA.InsertAseguradosBulk(cotizacion.List_beneficiary, 0); // TBL_PD_CARGA_MAS_SCTR

            if (save_beneficiaries.P_COD_ERR == "1")
            {
                // Paridad: el legado no marca codError aquí (queda en 0).
                response.desError = "Ocurrió un problema al registrar los Beneficiarios";
                return response;
            }

            var request_benefactors = new validaTramaVM
            {
                codProceso = cotizacion.CodigoProceso,
                datosPoliza = new DatosPoliza { codTipoPerfil = cotizacion.P_NTYPE_PROFILE },
                codUsuario = cotizacion.P_NUSERCODE.ToString(),
                nroCotizacion = cotizacion.NumeroCotizacion,
                nbranch = cotizacion.P_NBRANCH.ToString()
            };
            // Como el legado: por ahora el tipo de perfil se envía también como tipo de producto.
            request_benefactors.datosPoliza.codTipoProducto = cotizacion.P_NTYPE_PROFILE;

            var response_benefactors = _generateDA.InsGenBenefactors(request_benefactors);

            if (response_benefactors.P_COD_ERR == "-1")
            {
                response.codError = 1;
                response.desError = response_benefactors.P_MESSAGE;
            }

            foreach (var item in cotizacion.List_beneficiary) // Check de beneficiario menor/mayor de edad
            {
                var beneficiary = new ClientAgeStatusBM
                {
                    NidProc = request_benefactors.codProceso,
                    NidCotizacion = request_benefactors.nroCotizacion.Value, // Paridad: el legado hacía (long)nroCotizacion (lanza si es nulo)
                    Sdoc = item.siddoc,
                    IsLegalAge = item.IsLegalAge,
                    Nrole = RoleBeneficiario
                };

                var clientAgeStatusRes = _generateDA.ClientAgeStatus(beneficiary, 1);

                if (clientAgeStatusRes.p_NCODE == 1)
                {
                    response.codError = clientAgeStatusRes.p_NCODE;
                    response.desError = "Ocurrio un problema al registrar la información menor o mayor de edad del beneficiario.";
                    return response;
                }
            }

            return response;
        }
    }
}
