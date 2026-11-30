using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class ErrorCode
    {
        public Int32 P_COD_ERR { get; set; }
        public string P_MESSAGE { get; set; }
        public Int32 P_ORDER { get; set; }
    }

    public class CipInfoData
    {
        public string SLINK_PEN { get; set; }
        public string SLINK_SAL { get; set; }
        public long? NIDPAYMENT_PEN { get; set; }
        public long? NIDPAYMENT_SAL { get; set; }
    }

    public class CipInfoObj
    {
        public int NCODE { get; set; }
        public string MESSAGE { get; set; }
        public List<CipInfoData> DATA { get; set; }
    }

}
