namespace WSPlataforma.Entities.HistoryCreditServiceModel.ViewModel
{
    public class ConsultVM
    {
        public string sclient { get; set; }
        public int usercode { get; set; }
        public string state { get; set; }
        public string score { get; set; }
        public string error { get; set; }
        public int nbranch { get; set; }
    }

    public class RequestExperian
    {
        public string TipDoc { get; set; }
        public string NroDoc { get; set; }
        public string Sclient { get; set; }
        public string CodSistema { get; set; }
    }
}