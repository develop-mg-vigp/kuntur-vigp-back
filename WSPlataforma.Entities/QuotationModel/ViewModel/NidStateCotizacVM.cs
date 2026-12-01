using System;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /// <summary>Estado actual, preliminar y definitivo de la cotización VIGP (GetNidStateAndDefState). Copia del legado.</summary>
    public class NidStateAndDefStateVM
    {
        public Int32 P_DEF_STATE { get; set; }
        public Int32 P_NID_STATE { get; set; }
        public Int32 P_PRE_STATE { get; set; }
    }

    /// <summary>Estado actual de la cotización VIGP (GetNidStateCotizac). Copia del legado.</summary>
    public class NidStateCotizacVM
    {
        public Int32 P_DEF_STATE { get; set; }
        public Int32 P_NID_STATE { get; set; }
    }
}
