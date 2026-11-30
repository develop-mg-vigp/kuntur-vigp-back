namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Summary
{
    public class SummaryGlossProtectaVM : BaseFormatVM
    {
        public dynamic SGLOSA_PROTECTA { get; set; }
        public dynamic SGLOSA_OTROS { get; set; } //AP
    }

    public class InfoGlossOtherVM
    {
        public dynamic SGLOSA_PROTECTA { get; set; }
        public dynamic SGLOSA_OTROS { get; set; } // AP
        public dynamic NCOMMI_BROKER { get; set; }
        public dynamic NCOMMI_PROMO { get; set; }
        public dynamic NCOMMI_COMER { get; set; }
        public dynamic WAYPAY { get; set; }
        public dynamic NAGEMAXINSM { get; set; }
        public dynamic NAGEMAXPERM { get; set; }
        public dynamic DINI_VIG_CERT { get; set; }
        public dynamic DFIN_VIG_CERT { get; set; }
    }
}
