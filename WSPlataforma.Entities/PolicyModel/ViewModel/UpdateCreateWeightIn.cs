using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class ListResponseObject
    {
        public int NID_CODE { get; set; }
        public string SMESSAGE { get; set; }
        public List<ObjectWeight> RESPONSEOBJECT { get; set; } = new List<ObjectWeight>();
        public int NFLAGVALIDACION { get; set; } = 0;
        public string SDESCRIPT { get; set; }
    }

    public class ObjectWeight
    {
        public string NMODULEC { get; set; }
        public string NCOVER { get; set; }
        public string DEFFECDATE { get; set; }
        public double WEIGHT { get; set; } = 0.00;
    }

}
