using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /// <summary>
    /// Rescate, rescate parcial, DPS y coberturas de la cotización (pantalla de evaluación).
    /// Origen: shared-kuntur-backend/WSPlataforma.Entities/QuotationModel/ViewModel/AdditionalInformationPolicyVM.cs.
    /// </summary>
    public class AdditionalInformationPolicyVM
    {
        public string Rescue { get; set; }
        public string Partial_rescue { get; set; }
        public string Dps { get; set; }
        public List<CoverItem> CoverList { get; set; }
    }

    public class CoverItem
    {
        public string Sdescript { get; set; }

        /// <summary>Paridad: en el legado era dynamic (número de la BD, o "" si viene nulo). El front lo formatea.</summary>
        public object Ncapital { get; set; }

        public int? Nagemining { get; set; }
        public int Nagemaxing { get; set; }
        public int Nageper { get; set; }
    }
}
