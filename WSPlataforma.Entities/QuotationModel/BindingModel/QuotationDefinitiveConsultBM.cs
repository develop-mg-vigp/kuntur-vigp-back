using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    /// <summary>
    /// Filtros de "Solicitudes de cotización" (consulta de cotizaciones definitivas VIGP).
    /// Origen: shared-kuntur-backend/WSPlataforma.Entities/QuotationModel/BindingModel/QuotationSearchBM.cs.
    /// </summary>
    public class QuotationDefinitiveConsultBM
    {
        public Int32 P_NBRANCH { get; set; }
        public Int32 P_NPRODUCT { get; set; }
        public Int32 P_NID_COTIZACION { get; set; }
        public string P_DFECHA_DESDE { get; set; }
        public string P_DFECHA_HASTA { get; set; }
        public string P_STIP_CLI { get; set; }
        public Int32 P_NTIP_DOC { get; set; }
        public string P_SNUM_DOC { get; set; }
        public string P_SNOMBRES { get; set; }
        public string P_APELLIDO_PAT { get; set; }
        public string P_APELLIDO_MAT { get; set; }
        public Nullable<Int32> P_QUOTATION_STATES { get; set; }
        public Nullable<Int32> P_STATUS_FILE { get; set; }
    }
}
