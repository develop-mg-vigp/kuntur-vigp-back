using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.CobranzasModel
{
    public class EntityPaymentClientStatusBM
    {
        public int idRamo { get; set; }
        public string desRamo { get; set; }
        public int idProducto { get; set; }
        public string desProducto { get; set; }
        public int idTipoDocumento { get; set; }
        public string desTipoDocumento { get; set; }
        public string documento { get; set; }
        public string descripcion { get; set; }
        public string observacion { get; set; }

        public int idRestriccion { get; set; }
        public string desRestriccion { get; set; }
        public int idusuario { get; set; }
        public string desUsuario { get; set; }
        public string FInitPago { get; set; }
        public string FVigenPago { get; set; }


    }
}
