/*************************************************************************************************/
/*  NOMBRE              :   ListadoFilter.CS                                                  */
/*  DESCRIPCION         :   Capa Entitie Binding model, declaración de entidades.                */
/*  AUTOR               :   MATERIAGRIS - JOSUE CORONEL FLORES                                   */
/*  FECHA               :   08-11-2022                                                           */
/*  VERSION             :   1.0                                                                  */
/*************************************************************************************************/

using System;

namespace WSPlataforma.Entities.ReporteNotaCreditoModel.BindingModel
{
    public class ListarNotaCreditoFilter
    {
        public int nBranch { get; set; }
        public int nParameter { get; set; }
        public int nProduct { get; set; }
        public string idPoliza { get; set; }
        public string idComprobante { get; set; }
        public string idCliDocument { get; set; }
        public string idTipoConsulta { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
        public string codCanal { get; set; }
        public string initDate { get; set; }
        public string endDateC { get; set; }
        public int nTipDocu { get; set; }
        public string rucBroker { get; set; }
        public string desCanal { get; set; }

    }
}
