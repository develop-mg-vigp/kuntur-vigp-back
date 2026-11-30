namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class TipoPlanVM
    {
        public int ID_PLAN { get; set; }
        public string TIPO_PLAN { get; set; }
    }
    public class PrimaPlanVM
    {
        public string codProceso { get; set; }
        public string codPlan { get; set; }
        public string desPlan { get; set; }
        public string prima { get; set; }
        public string igv { get; set; }
        public string primaTotal { get; set; }
        public string asegPrima { get; set; }
        public string asegIgv { get; set; }
        public string asegPrimaTotal { get; set; }
    }

    public class ReponsePrimaPlanVM
    {
        public string codError { get; set; }
        public string sMessage { get; set; }
        public string sPremium { get; set; }
    }
    public class RulesLogic
    {
        public bool flagComision { get; set; }
        public bool flagCobertura { get; set; }
        public bool flagAsistencia { get; set; }
        public bool flagBeneficio { get; set; }
        public bool flagSiniestralidad { get; set; }
        public bool flagAlcance { get; set; }
        public bool flagTemporalidad { get; set; }
        public bool flagTrama { get; set; }
        public bool flagTasa { get; set; }
        public bool flagPrima { get; set; }
    }
}
