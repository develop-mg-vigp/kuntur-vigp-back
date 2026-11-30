using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class ValidaCambioPlanBM
    {
        public string PlanPropuesto { get; set; }
        public string PlanSeleccionado { get; set; }
        public string TipoTransaccion { get; set; }
    }
    public class EnvioPolizaMatriz
    {
        public string PlanPropuesto { get; set; }
        public string PlanSeleccionado { get; set; }
        public string TipoTransaccion { get; set; }
        public Boolean ReevaluarTecnica { get; set; }
        public Int32 P_NID_COTIZACION { get; set; }
        public Int32 P_NUSERCODE { get; set; }
    }

}
