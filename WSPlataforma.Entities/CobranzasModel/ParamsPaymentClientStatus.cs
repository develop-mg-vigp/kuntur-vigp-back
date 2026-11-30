using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.CobranzasModel
{
    public class ParamsPaymentClientStatus
    {
        public int idRamo { get; set; }
        public int idProducto { get; set; }
        public int idTipoDocumento { get; set; }
        public string nroDocumento { get; set; }
        public string observacion { get; set; }
        public int idRestric { get; set; }
        public string descripcion { get; set; }
        public string daysCreditEmi { get; set; }
        public string daysCreditInc { get; set; }
        public string daysCreditRen { get; set; }
        public string daysCreditExc { get; set; }
        public string daysCreditEnd { get; set; }
        public int usercode { get; set; }
        public int indEstado { get; set; }
        public string FDateInitPago { get; set; }
        public string FDateVigenPago { get; set; }



    }
}
