using System;

namespace WSPlataforma.Entities.SourceXClientModel.BindingModel
{
    public class SourceXClientBM
    {
        public string Sclient { get; set; }
    }

    public class ClientAgeStatusBM
    {
        public string NidProc { get; set; }
        public Int64 NidCotizacion { get; set; }
        //public string Sclient { get; set; }
        public string Sdoc { get; set; }
        public int IsLegalAge { get; set; }
        public int Nrole { get; set; }

    }
}
