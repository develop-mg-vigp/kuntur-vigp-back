namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolicyTransactionAllVM
    {
        public int NID_COTIZACION { get; set; }
        public string SRAMO { get; set; }
        public string SPRODUCTO { get; set; }
        public double NPOLIZA { get; set; }
        public string SCOTIZACION { get; set; }
        public string SCONTRATANTE { get; set; }
        public string SBROKER { get; set; }

        /*public DateTime? DFECHA_EMISION { get; set; }
        public DateTime? DINICIO_VIGENCIA { get; set; }
        public DateTime? DFIN_VIGENCIA { get; set; }*/
        public string DFECHA_EMISION { get; set; }
        public string DINICIO_VIGENCIA { get; set; }
        public string DFIN_VIGENCIA { get; set; }
        public string DINICIO_VIGENCIA_ASEG { get; set; }
        public string DFIN_VIGENCIA_ASEG { get; set; }
        public double NBRANCH { get; set; }
        public double NPRODUCT { get; set; }
        public int NFLAG_TRAMA { get; set; }
        public int NTIP_RENOV { get; set; }
        public int NPAYFREQ { get; set; }
        public string SDES_TYPE_PRODUCT { get; set; } //ACPER
        public int NCLIENT_SEG { get; set; }
        public string SCLIENT_SEG { get; set; }
        public string SDESCRIPT_SEG { get; set; }
        public int NFLAG_EXTERNO { get; set; }
        public string SNAME_COMERCIAL { get; set; }

    }
}
