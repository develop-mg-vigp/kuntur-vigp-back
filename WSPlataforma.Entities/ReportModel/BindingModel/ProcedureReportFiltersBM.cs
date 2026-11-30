using System;

namespace WSPlataforma.Entities.ReportModel.BindingModel
{
    public class ProcedureReportFiltersBM
    {

        public Int64 nBranch { get; set; }
        public Int64 nProduct { get; set; }
        public Int64 nTypeReport { get; set; }
        public Int64 nCut { get; set; }
        public Int64 nProcedure { get; set; }
        public Int64 nQuotation { get; set; }
        public Int64 nPolicy { get; set; }
        public Int64 nState { get; set; }
        public Int64 nTypeBill { get; set; }
        public Int64 nTypeRequest { get; set; }
        public Int64 nUserCode { get; set; }
        public Int64 flagDate { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }
    }
}
