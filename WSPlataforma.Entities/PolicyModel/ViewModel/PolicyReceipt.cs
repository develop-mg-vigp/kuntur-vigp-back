using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolicyReceipt
    {
        public Int64 nBranch { get; set; }
        public Int64 nProduct { get; set; }
        public long nReceipt { get; set; }
        public string dEffecDate { get; set; }
        public string dIssueDat { get; set; }
        public decimal nPremium { get; set; }
    }

    public class ProcessRequest
    {
        public ProcessRequest() { }
        public List<Recibo> recibos { get; set; }
    }
    public class Recibo
    {
        public long? numeroRecibo { get; set; }
    }
}
