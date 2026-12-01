using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    // Origen: shared-kuntur-backend/WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs
    // (el BM estaba en ViewModel en el legado; se mantiene el namespace para no cambiar nada más).

    /// <summary>Cotización de la que se pide el historial de evaluaciones.</summary>
    public class HistorialEvaluacionesBM
    {
        public long NumeroCotizacion { get; set; }
    }

    /// <summary>Historial de evaluaciones de la cotización. P_NCODE 0 = OK.</summary>
    public class HistorialEvaluacionesVM
    {
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public List<HistorialEvaluacionItemVM> Evaluaciones { get; set; }
    }

    public class HistorialEvaluacionItemVM
    {
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }
        public string Comentario { get; set; }
        public string NombreUsuario { get; set; }
        public string Perfil { get; set; }
    }
}
