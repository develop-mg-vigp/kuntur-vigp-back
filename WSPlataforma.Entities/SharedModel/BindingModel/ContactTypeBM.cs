using System;

namespace WSPlataforma.Entities.SharedModel.BindingModel
{
    public class ContactTypeBM
    {
        public Int64 P_NIDDOC_TYPE { get; set; }
        public String P_SIDDOC { get; set; }
        public String P_SORIGEN { get; set; }
    }

    public class DateTypeBM
    {
        public DateTime ddate { get; set; }
        public string freq { get; set; }
    }
}