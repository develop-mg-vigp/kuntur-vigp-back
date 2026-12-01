using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    // Origen: shared-kuntur-backend/WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs.

    /// <summary>Respuesta de GetQuotationDefinitiveConsult.</summary>
    public class ResponseQuotationDefinitiveVM
    {
        public List<ListQuotationDefinitiveVM> C_TABLE { get; set; }
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    /// <summary>Fila de la bandeja "Solicitudes de cotización". SEST_ABO y SEST_FIR no los llena el SP (igual que en el legado).</summary>
    public class ListQuotationDefinitiveVM
    {
        public string NCOTIZACION { get; set; }
        public string NPOLIZA { get; set; }
        public string SDOC_CON { get; set; }
        public string SNOMBRE_CONTRATANTE { get; set; }
        public string SDOC_ASE { get; set; }
        public string SNOMBRE_ASEGURADO { get; set; }
        public string DFECHA_COT_DEF { get; set; }
        public string SEST_ABO { get; set; }
        public string SEST_FIR { get; set; }
        public string SEST_FILE { get; set; }
        public string NID_PROSPECT { get; set; }
        public int SSTATREGT { get; set; }
        public string SMODE { get; set; }
        public string SEST_COT { get; set; }
    }

    /// <summary>Estado del file del cliente (combo de "Solicitudes de cotización"). Los nombres se mantienen como en el legado.</summary>
    public class StatusFileClientVM
    {
        public int Ncode { get; set; }
        public string Sdescripction { get; set; }
    }
}
