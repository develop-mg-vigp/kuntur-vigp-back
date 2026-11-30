namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class AmountPremiumQuotationVM
    {
        public int NCATEGORIA { get; set; } // Accidentes personales
        public string SCATEGORIA { get; set; }
        //public string SCATEGORIA_view { get; set; }
        public double CAPITAL { get; set; }
        public double NTASA { get; set; }
        public string DES_TASA { get; set; }
        public double NPREMIUMN_MEN { get; set; }
        public double NPREMIUMN_BIM { get; set; }
        public double NPREMIUMN_TRI { get; set; }
        public double NPREMIUMN_SEM { get; set; }
        public double NPREMIUMN_ANU { get; set; }
        public double NPREMIUMN_ESP { get; set; }
        public double NPREMIUMN_TOT { get; set; }
        public string SRANGO_EDAD { get; set; } //GCAA
    }
}
