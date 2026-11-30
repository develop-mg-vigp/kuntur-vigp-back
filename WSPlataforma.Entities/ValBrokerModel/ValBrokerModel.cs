using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.ValBrokerModel
{

    public class RelanzarDocumentoVM
    {
        public Int64 npolicy { get; set; }
        public int nbranch { get; set; }
        public int nproduct { get; set; }
        public Int64 nidheaderproc { get; set; }
        public string sruta { get; set; }
        public List<string> srutalist { get; set; }
        public int suser { get; set; }
    }

}
