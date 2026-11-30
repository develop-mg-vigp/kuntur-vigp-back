namespace WSPlataforma.Entities.DocQuotationModel.ViewModel.Dto
{
    public class InfoInsuredQuotationVM
    {
        public dynamic DET_MODULEC { get; set; }
        public dynamic NNUM_TRABAJADORES { get; set; }
        public dynamic TOT_PLANILLA_MENSUAL { get; set; }
        public dynamic SMONTH_PAYROLL_T { get; set; } // JDD
        public dynamic SMONTH_PAYROLL_E { get; set; } // JDD
        //INI RQ-IMPL-SLIP-SCTR MARC
        public dynamic SACTIVIDAD { get; set; }
        public dynamic SPAYROLL_TOTAL { get; set; }
        public dynamic SRATE_NET { get; set; }
        //INI RQ-IMPL-SLIP-SCTR MARC
        public dynamic SNAME_ASEG { get; set; }
    }
}
