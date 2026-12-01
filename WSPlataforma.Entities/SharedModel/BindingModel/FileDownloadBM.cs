namespace WSPlataforma.Entities.SharedModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/SharedModel/BindingModel/FileDownloadBM.cs).
     * Body de Api/SharedManager/DownloadQuotationDocuments.
     */
    public class FileDownloadBM
    {
        /// <summary>Carpeta del documento dentro de la cotización (p. ej. Cotizacion_vigp_template); el PDF se llama igual.</summary>
        public string FilePath { get; set; }
        public string QuotationNumber { get; set; }
        public string CodProfileCh { get; set; }
        public string CodProfile { get; set; }
        public string NidUser { get; set; }
        public string Smessage { get; set; }
        public int ErrorCode { get; set; }
    }
}
