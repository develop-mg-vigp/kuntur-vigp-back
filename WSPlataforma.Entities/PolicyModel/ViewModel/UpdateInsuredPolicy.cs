using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class UpdateInsuredPolicy
    {
        public string nidProc { get; set; }
        public string sclient { get; set; }
        public string updateSclient { get; set; }
        public string nroDoc { get; set; }
        public string typeDoc { get; set; }
        public double npolicy { get; set; }
        public int nbranch { get; set; }
        public int nproduct { get; set; }
        public Int64 nidheaderproc { get; set; }
        public string sruta { get; set; }
        public int suser { get; set; }
    }
}
