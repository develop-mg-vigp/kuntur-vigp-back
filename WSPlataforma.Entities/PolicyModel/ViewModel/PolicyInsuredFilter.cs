using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolicyInsuredFilter
    {
        public dynamic NRO_COTIZACION { get; set; }
        public int NTYPE_TRANSAC { get; set; }
        public string NOMBRE { get; set; }
        public string NRO_DOC { get; set; }
        public string FEC_NAC { get; set; }
        public string DFECHA_MOVIMIENTO { get; set; }
    }
}
