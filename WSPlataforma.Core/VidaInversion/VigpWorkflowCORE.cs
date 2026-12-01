using System;
using System.Linq;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Flujo de estados de la cotización VIGP: acciones por perfil, cambios de estado, tipo y estado de firma y
    /// validación "listo para emitir".
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (allí solo delega en QuotationDA).
    /// </summary>
    /// <remarks>
    /// La lógica que el legado tenía en QuotationDA.InsUpdCotiStatesVIGP después del SP (borrar el file del cliente
    /// firmado al derivar a firmas por cambio de firma) vive aquí y reutiliza <see cref="VigpDocumentCORE.DeleteDocumentsVIGP"/>.
    /// UpdateHandwrittenStatus reutiliza <see cref="VigpDocumentDA.UpdateSignatureStatus"/> (mismo método del legado).
    /// </remarks>
    public class VigpWorkflowCORE
    {
        /// <summary>Estado "en firmas" (derivado a firmas).</summary>
        private const int StateEnFirmas = 28;

        /// <summary>Documento que se borra al volver a firmas por cambio de firma.</summary>
        private const string DocFileClienteFirmado = "file_del_cliente_firmado";

        /// <summary>Tipo de documento "otros" en documentsNumbVIGP (no se toca).</summary>
        private const string DocTypeOtros = "3";

        private readonly VigpWorkflowDA _workflowDA;
        private readonly VigpDocumentDA _documentDA;
        private readonly VigpDocumentCORE _documentCORE;

        public VigpWorkflowCORE(VigpWorkflowDA workflowDA, VigpDocumentDA documentDA, VigpDocumentCORE documentCORE)
        {
            _workflowDA = workflowDA;
            _documentDA = documentDA;
            _documentCORE = documentCORE;
        }

        /// <summary>
        /// Cambia el estado de la cotización. Si el SP responde OK y es una derivación a firmas (28) por cambio de firma
        /// (P_ISCHANGSIGN = 1), borra la carpeta file_del_cliente_firmado y resetea el estado de firma (P_OPCION 1).
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_UPD_COTI_STATE_VIGP (+ SP_UPD_SIGNATURE_STATUS vía DeleteDocumentsVIGP).
        /// Paridad: el resultado de DeleteDocumentsVIGP se ignora (si la carpeta no existe o el reseteo falla, la respuesta
        /// sigue siendo la del SP). Si algo lanza en este paso (p. ej. documentsNumbVIGP con un valor no numérico), el
        /// legado lo atrapaba en el mismo try del SP: P_NCODE 1 con la excepción, aunque el estado ya se haya grabado.
        /// También lo llama ObtenerDocumentoVIGP del legado (estado 30, usuario 0), que no está migrado.
        /// </remarks>
        public ResponseVIGPVM InsUpdCotiStatesVIGP(QuotationSaveStateVIGPBM data)
        {
            var response = _workflowDA.InsUpdCotiStatesVIGP(data);

            try
            {
                // VALIDA CUANDO ENVIA DERIVADO A FIRMAS
                if (response.P_NCODE == 0 && data.P_SSTATREGT_COT == StateEnFirmas && data.P_ISCHANGSIGN == 1)
                {
                    var documents = ELog.obtainConfig("documentsListVIGP").Split(',');
                    var numbers = ELog.obtainConfig("documentsNumbVIGP").Split(',');
                    int canReg = Math.Min(documents.Count(), numbers.Count());

                    for (int i = 0; i < canReg; i++)
                    {
                        // Distinto a documentos tipo otros; solo se elimina el file del cliente firmado.
                        if (numbers[i] != DocTypeOtros && documents[i] == DocFileClienteFirmado)
                        {
                            var dataEliminarDoc = new DocumentsVIGPBM
                            {
                                P_FLAG = int.Parse(numbers[i]),
                                P_DESCRI = documents[i],
                                P_NID_COTIZACION = data.P_NID_COTIZACION.ToString(),
                                P_USER = data.P_NUSERCODE.ToString(),
                                P_ISCHANGSIGN = data.P_ISCHANGSIGN,
                                P_OPCION = 1
                            };

                            _documentCORE.DeleteDocumentsVIGP(dataEliminarDoc);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("InsCotiStatesVIGP", ex.ToString(), "3");
                response.P_NCODE = 1;
                response.P_MESSAGE = ex.ToString();
            }

            return response;
        }

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_UPD_COTI_VIGP_DOC</remarks>
        public ResponseVIGPVM InsUpdCotiStatesVIGPDoc(QuotationSaveStateVIGPDOC data) => _workflowDA.InsUpdCotiStatesVIGPDoc(data);

        /// <remarks>SP: PKG_PD_FSM_VIGP.SP_PD_GET_ACTIONS_VIGP</remarks>
        public QuotationGetActionsVIGPVM GetQuotationActionsVigp(QuotationGetActionsVIGPBM data) => _workflowDA.GetQuotationActionsVigp(data);

        /// <remarks>SP: PKG_PD_FSM_VIGP.SP_PD_VALIDATE_ACTION_VIGP</remarks>
        public QuotationValidateActionVIGPVM ValQuoatationActionVigp(QuotationValidateActionVIGPBM data) => _workflowDA.ValQuoatationActionVigp(data);

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_VALIDAR_LISTO_PARA_EMITIR</remarks>
        public ListoParaEmitirVM ValidarListoParaEmitir(ListoParaEmitirBM request) => _workflowDA.ValidarListoParaEmitir(request);

        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.UPDATE_SIGNATURE_TYPE</remarks>
        public UpdateSignatureTypeVM UpdateSignatureType(UpdateSignatureTypeBM request) => _workflowDA.UpdateSignatureType(request);

        /// <summary>Estado de la firma manuscrita (ruta UpdateHandwrittenStatus; en el legado, QuotationCORE.UpdateSignatureStatus).</summary>
        /// <remarks>SP: PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS</remarks>
        public SignatureStatusVM UpdateSignatureStatus(SignatureStatusBM request) => _documentDA.UpdateSignatureStatus(request);
    }
}
