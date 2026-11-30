using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.ReportModel.BindingModel
{
    public class QuotationReportFiltersBM
    {
        public Int64 nBranch { get; set; }
        public Int64 nProduct { get; set; }
        public Int64 nQuotation { get; set; }
        public Int64 nPolicy { get; set; }
        public Int64 nState { get; set; }
        public Int64 trxPendiente { get; set; }
        public Int64 typeCanal { get; set; }
        public Int64 nIdDocType { get; set; }
        public string sDoc { get; set; }
        public string sName { get; set; }
        public string SLEGALNAME { get; set; }
        public string SFIRSTNAME { get; set; }
        public string SLASTNAME { get; set; }
        public string SLASTNAME2 { get; set; }
        public Int64 nIdDocType_BR { get; set; }
        public string sDoc_BR { get; set; }
        public string SFIRSTNAME_BR { get; set; }
        public string SLASTNAME_BR { get; set; }
        public string SLASTNAME2_BR { get; set; }
        public string SLEGALNAME_BR { get; set; }
        public Int64 nIdDocType_US { get; set; }
        public string sDoc_US { get; set; }
        public string SFIRSTNAME_US { get; set; }
        public string SLASTNAME_US { get; set; }
        public string SLASTNAME2_US { get; set; }
        public string SLEGALNAME_US { get; set; }
        public Int64 flagDate { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }

    }
}
