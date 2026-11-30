using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.BindingModel.QuotationModification
{
    /// <summary>
    /// Datos principales de modificación de cotización
    /// </summary>
    public class QuotationModification
    {
        /// <summary>
        /// Número de cotización
        /// </summary>
        public string Number { get; set; }
        /// <summary>
        /// Rama de cotización
        /// </summary>
        public string Branch { get; set; }
        /// <summary>
        /// Usuario
        /// </summary>
        public string User { get; set; }
        public List<QuotationRisk> RiskList { get; set; }
        public List<QuotationBroker> BrokerList { get; set; }
        public StatusChangeBM StatusChangeData { get; set; }
        public string STARTDATE_ASE { get; set; }
        public string EXPIRDAT_ASE { get; set; }
        public string TRANSAC { get; set; }
    }
}
