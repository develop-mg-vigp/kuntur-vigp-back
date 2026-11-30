using WSPlataforma.Entities.Graphql;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class AssistsVM
    {
        public int num { get; set; }
        public string codAssist { get; set; }
        public string desAssist { get; set; }
        public string assist_pri { get; set; }
        public string sMark { get; set; }
        public Provider provider { get; set; }
        public ValueGeneric value { get; set; }
        public string document { get; set; }
    }
}

