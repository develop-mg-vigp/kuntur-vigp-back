using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    /// <summary>
    /// Datos para la inserción de la tasa autorizada
    /// </summary>
    public class AuthorizedRateBM
    {
        /// <summary>
        /// Producto
        /// </summary>
        public string ProductId { get; set; }
        /// <summary>
        /// Tasa autorizada
        /// </summary>
        public Double AuthorizedRate { get; set; }
        /// <summary>
        /// Riesgo
        /// </summary>
        public string RiskTypeId { get; set; }
        /// <summary>
        /// Prima calculada con la tasa autorizada
        /// </summary>
        public Double AuthorizedPremium { get; set; }
        /// <summary>
        /// Prima mínima autorizada
        /// </summary>
        public Double AuthorizedMinimunPremium { get; set; }
    }
}
