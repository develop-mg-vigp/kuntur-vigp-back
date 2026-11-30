using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.MovementsModel.ViewModel
{
    public class InsuredPolicyResponse
    {
        public string validation { get; set; }
        public List<InruredList> inrureds { get; set; }
    }

    public class InruredList
    {
        public string sclient { get; set; }
        public string nombres { get; set; }
        public string nroDocumento { get; set; }
        public int tipoDocumento { get; set; }
        public string fechaNacimiento { get; set; }
        public string nidProc { get; set; }
    }
}
