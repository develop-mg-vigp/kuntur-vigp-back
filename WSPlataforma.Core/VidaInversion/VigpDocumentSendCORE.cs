using System.Threading.Tasks;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.ReportModel.BindingModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Envío por correo del PDF de la cotización VIGP (individual y por lista).
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/PDFGeneratorCORE.cs (SendDocument) y el bucle de
    /// GeneratorPDFController.SendDocumentList del legado.
    /// </summary>
    public class VigpDocumentSendCORE
    {
        private readonly VigpDocumentSendDA _documentSendDA;
        private readonly VigpEmailService _emailService;

        public VigpDocumentSendCORE(VigpDocumentSendDA documentSendDA, VigpEmailService emailService)
        {
            _documentSendDA = documentSendDA;
            _emailService = emailService;
        }

        /// <remarks>SP: PKG_PV_SEND_MAIL.SP_GET_QUOTATION_CLIENTS y PKG_PV_SEND_MAIL.SP_GET_ASESOR_SUPERVISOR</remarks>
        public Task<SendDocumentVM> SendDocument(SendDocumentBM data) => _documentSendDA.SendDocument(data, _emailService);

        /// <summary>
        /// Envía cada cotización de la lista, una tras otra, e ignora el resultado de cada una (igual que el legado).
        /// Siempre responde P_ERROR 0; si algo lanza excepción, se propaga y el controlador responde 500.
        /// </summary>
        /// <remarks>
        /// Paridad: el legado abre la conexión a \\Prtsrvnasapp\PRD (fijo en el código, no sale de appConfig) alrededor
        /// del bucle, y el mensaje dice "en segundo plano" aunque los envíos se esperan uno a uno antes de responder.
        /// SP: los de <see cref="SendDocument"/>, por cada cotización.
        /// </remarks>
        public async Task<SendDocumentVM> SendDocumentList(SendDocumentListBM request)
        {
            using (NetworkConnectionManager.Instance.Connect(@"\\Prtsrvnasapp\PRD", ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS")))
            {
                var result = new SendDocumentVM
                {
                    P_ERROR = 0,
                    P_MESSAGE = "Los correos se están enviando en segundo plano."
                };

                // Paridad: con P_LIST_QUOTATION nulo el legado lanzaba NullReferenceException (500).
                foreach (SendDocumentBM item in request.P_LIST_QUOTATION)
                {
                    await _documentSendDA.SendDocument(item, _emailService);
                }

                return result;
            }
        }
    }
}
