using Microsoft.Extensions.DependencyInjection;
using WSPlataforma.Core.VidaInversion;
using WSPlataforma.DA.VidaInversion;

namespace WSPlataforma
{
    /// <summary>
    /// Registro de dependencias del módulo Vida Inversión (VIGP).
    /// Cada CORE/DA nuevo del módulo se registra aquí; Program.cs solo llama a AddVidaInversionModule().
    /// </summary>
    public static class VidaInversionModule
    {
        public static IServiceCollection AddVidaInversionModule(this IServiceCollection services)
        {
            // Transversales del módulo
            services.AddScoped<VigpEmailService>();

            // Prospectos
            services.AddScoped<ProspectDA>();
            services.AddScoped<ProspectCORE>();

            // Cumplimiento (Idecon, World Check, Reg. Negativo, origen PEP)
            services.AddScoped<ComplianceDA>();
            services.AddScoped<ComplianceCORE>();

            // Cliente (homologación)
            services.AddScoped<VigpClientDA>();
            services.AddScoped<VigpClientCORE>();

            // Cotización (núcleo)
            services.AddScoped<VigpQuotationDA>();
            services.AddScoped<VigpQuotationCORE>();

            // Cotización (generación GenerateQuotation y cambio de asegurado ChangeInsuredPd)
            services.AddScoped<VigpGenerateQuotationDA>();
            services.AddScoped<VigpGenerateQuotationCORE>();

            // Scoring, perfilamiento y datos PEP (familiares, parientes, trabajos)
            services.AddScoped<VigpScoringDA>();
            services.AddScoped<VigpScoringCORE>();

            // Detalle de origen de fondos y proveedores (instituciones financieras)
            services.AddScoped<VigpOriginDetailDA>();
            services.AddScoped<VigpOriginDetailCORE>();

            // Documentos de la cotización (Read/Save/Delete/ReGenDocumentsVIGP, GetRoutesDocsPep)
            services.AddScoped<VigpDocumentDA>();
            services.AddScoped<VigpDocumentCORE>();

            // Comentarios / derivaciones de la cotización (GetCommentsCotiVIGP, InsCommentsCotiVIGP)
            services.AddScoped<VigpCommentDA>();
            services.AddScoped<VigpCommentCORE>();

            // Autorización de promociones (AcceptPromotions, GetCurrentPromotionValue)
            services.AddScoped<VigpPromotionDA>();
            services.AddScoped<VigpPromotionCORE>();

            // Consulta de cotizaciones (GetQuotationsVIGP, GetStatusList, UpdateCambioFirma)
            services.AddScoped<VigpQueryDA>();
            services.AddScoped<VigpQueryCORE>();

            // Flujo de estados de la cotización (acciones FSM, InsUpdCotiStatesVIGP[Doc], ValidarListoParaEmitir, tipo/estado de firma)
            services.AddScoped<VigpWorkflowDA>();
            services.AddScoped<VigpWorkflowCORE>();

            // Pago / voucher (GetBancosVigp, GetStatusPaymentQuotationVigp, UpdateStatusTotalPayment)
            services.AddScoped<VigpPaymentDA>();
            services.AddScoped<VigpPaymentCORE>();

            // Firma electrónica (InsFirmaElectronicaVIGP): cliente del proveedor de firma + DA + CORE
            services.AddScoped<VigpSignatureProviderClient>();
            services.AddScoped<VigpSignatureDA>();
            services.AddScoped<VigpSignatureCORE>();

            // Datos complementarios (UpdDataComplementaryVIGP, CleanBeneficiar)
            services.AddScoped<VigpDataComplementaryDA>();
            services.AddScoped<VigpDataComplementaryCORE>();

            // Envío de la cotización por correo (Api/PDFGenerator: SendDocument, SendDocumentList)
            services.AddScoped<VigpDocumentSendDA>();
            services.AddScoped<VigpDocumentSendCORE>();

            // Descarga de documentos (Api/SharedManager/DownloadQuotationDocuments)
            services.AddScoped<VigpSharedDA>();
            services.AddScoped<VigpSharedCORE>();

            return services;
        }
    }
}
