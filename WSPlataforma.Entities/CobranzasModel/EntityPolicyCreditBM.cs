using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.CobranzasModel
{
    public class EntityPolicyCreditBM
    {
        public int idPolicyCredit { get; set; }
        public int tipoRiesgo { get; set; }
        public string desRiesgo { get; set; }
        public int idRamo { get; set; }
        public string desRamo { get; set; }
        public int idProduct { get; set; }
        public string desProduct { get; set; }
        public string description { get; set; }
        public decimal montoMaximo { get; set; }
        public decimal montoMinimo { get; set; }
        public int diasCredito { get; set; }
        public string FechaEfecto { get; set; }
        public string usercode { get; set; }
        public string desUsuario { get; set; }
        public string fechaAnulacion { get; set; }

    }
}
