namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Request
{
    public class PrintRequestInsuredVM : BaseFormatVM
    {
        public dynamic SDESCRIPT_MODULEC { get; set; }
        public dynamic NCANT { get; set; }
        public dynamic NPLANILLA { get; set; }
        public dynamic NTASA { get; set; }
        public dynamic SCLIENT { get; set; }
        public dynamic SCLIENAME { get; set; }
        public dynamic STIPDOC { get; set; }
        public dynamic SIDDOC { get; set; }
        public dynamic SDBIRTHDAT { get; set; }
        public dynamic STIPASE { get; set; }
        public dynamic SPHONE { get; set; }
        public dynamic SMAIL { get; set; }
        public dynamic SDIRE { get; set; }
        public dynamic SFIRSTNAME { get; set; }
        public dynamic SLASTNAME { get; set; }
        public dynamic SLASTNAME2 { get; set; }
        public dynamic SDOC { get; set; }
        public dynamic NMODULEC { get; set; }
        public dynamic SCATEGORIA { get; set; }
        public dynamic NPLANILLA_END { get; set; }
        public dynamic NPRI_COMER { get; set; }
        public dynamic N { get; set; }
        public dynamic SAPE_PAT { get; set; }
        public dynamic SAPE_MAT { get; set; }
        public dynamic SNAME { get; set; }
        public dynamic DBIRTHDAT { get; set; }
        public dynamic REQUEST_INSURED_EX { get; set; }

        public void increment()
        {
            NITEM++;
        }
    }

}
