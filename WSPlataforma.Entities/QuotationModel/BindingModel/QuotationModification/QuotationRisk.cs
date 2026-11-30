using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel.QuotationModification
{
    /// <summary>
    /// Riesgo de cotización
    /// </summary>
    public class QuotationRisk
    {
        /// <summary>
        /// Tipo de riesgo
        /// </summary>
        public string RiskTypeId { get; set; }
        /// <summary>
        /// Tipo de producto
        /// </summary>
        public string ProductTypeId { get; set; }
        /// <summary>
        /// Tasa propuesta
        /// </summary>
        public Double ProposedRate { get; set; }
        /// <summary>
        /// Cantidad de trabajadores
        /// </summary>
        public Int32 WorkersCount { get; set; }
        /// <summary>
        /// Monto de planilla
        /// </summary>
        public Double PayrollAmount { get; set; }
        /// <summary>
        /// Tasa calculada
        /// </summary>
        public Double CalculatedRate { get; set; }
        /// <summary>
        /// Prima por riesgo
        /// </summary>
        public Double PremimunPerRisk { get; set; }
        /// <summary>
        /// Prima mínima
        /// </summary>
        public Double MinimunPremium { get; set; }
        /// <summary>
        /// Prima mínima propuesta
        /// </summary>
        public Double ProposedMinimunPremium { get; set; }
        /// <summary>
        /// Prima de endoso
        /// </summary>
        public Double EndorsmentPremium { get; set; }
        /// <summary>
        /// Prima neta
        /// </summary>
        public Double NetPremium { get; set; }
        /// <summary>
        /// Prima bruta
        /// </summary>
        public Double GrossPremium { get; set; }
        /// <summary>
        /// IGV de prima
        /// </summary>
        public Double PremiumIGV { get; set; }
        /// <summary>
        /// Tasa de riesgo
        /// </summary>
        public Double RiskRate { get; set; }
        /// <summary>
        /// Descuento
        /// </summary>
        public string Discount { get; set; }
        /// <summary>
        /// Variación
        /// </summary>
        public string Variation { get; set; }
        /// <summary>
        /// Flag de tarifario
        /// </summary>
        public string TariffFlag { get; set; }
    }
}
