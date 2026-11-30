using System;
namespace WSPlataforma.Entities.ReportModel.BindingModel
{
    public class BillReportFiltersBM
    {
        public Int64 nBranch { get; set; }
        public Int64 nProduct { get; set; }
        public Int64 nPolicy { get; set; }
        public Int64 nPayType { get; set; }
        public string startDate { get; set; }
        public string endDate { get; set; }
        public Int64 nState { get; set; }
        public string sDoc { get; set; }
        public string sName { get; set; }
        public string SLEGALNAME { get; set; }
        public string SFIRSTNAME { get; set; }
        public string SLASTNAME { get; set; }
        public string SLASTNAME2 { get; set; }
        public Int64 nIdDocType { get; set; }
        public bool searchButtonPressed { get; set; }

        public string SFIRSTNAME_BR { get; set; }
        public string SLASTNAME_BR { get; set; }
        public string SLASTNAME2_BR { get; set; }
        public string SLEGALNAME_BR { get; set; }
        public string sDoc_BR { get; set; }
        public Int64 nIdDocType_BR { get; set; }
    }
}
