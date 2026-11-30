using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class RMVVM
    {
        public int FlagRMV { get; set; }

        public List<TypeRMV> TypeRMVList { get; set; }
    }
    public class TypeRMV
    {
        public int NCODE { get; set; }
        public string SDESCRIPT { get; set; }
    }
}
