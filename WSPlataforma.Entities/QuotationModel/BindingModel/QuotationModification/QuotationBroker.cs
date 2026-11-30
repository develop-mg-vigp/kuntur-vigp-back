namespace WSPlataforma.Entities.QuotationModel.BindingModel.QuotationModification
{
    /// <summary>
    /// Datos de broker de cotización
    /// </summary>
    public class QuotationBroker
    {
        /// <summary>
        /// Comisión propuesta para Salud
        /// </summary>
        public double HealthProposedCommission { get; set; }
        /// <summary>
        /// Comisión propuesta para Pensión
        /// </summary>
        public double PensionProposedCommission { get; set; }
        /// <summary>
        /// Id de tipo de canal
        /// </summary>
        public string ChannelTypeId { get; set; }
        /// <summary>
        /// Id de canal
        /// </summary>
        public string ChannelId { get; set; }
        /// <summary>
        /// Id de cliente
        /// </summary>
        public string ClientId { get; set; }
        /// <summary>
        /// Comisión de Salud
        /// </summary>
        public double HealthCommission { get; set; }
        /// <summary>
        /// Comisión de Pensión
        /// </summary>
        public double PensionCommission { get; set; }
        /// <summary>
        /// Es un broker principal?
        /// </summary>
        public bool IsPrincipal { get; set; }
        /// <summary>
        /// Comisión compartida de todos los brokers
        /// </summary>
        public double SharedCommission { get; set; }
    }
}
