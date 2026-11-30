using System.Text.Json.Serialization;
using WSPlataforma.Entities.Converters;

namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class PolicyTransactionAllSearchBM
    {
        public double NTYPE_HIST { get; set; }
        public double NBRANCH { get; set; }
        public double NPRODUCT { get; set; }
        [JsonConverter(typeof(FlexibleDoubleConverter))]
        public double NPOLICY { get; set; }
        public double NTYPE_DOC { get; set; }
        public string SIDDOC { get; set; }
        public string SFIRSTNAME { get; set; }
        public string SLASTNAME { get; set; }
        public string SLASTNAME2 { get; set; }
        public string SLEGALNAME { get; set; }
        public double NTYPE_DOC_BR { get; set; }
        public string SIDDOC_BR { get; set; }
        public string SFIRSTNAME_BR { get; set; }
        public string SLASTNAME_BR { get; set; }
        public string SLASTNAME2_BR { get; set; }
        public string SLEGALNAME_BR { get; set; }
        public string DINI { get; set; }
        public string DFIN { get; set; }
        public int NUSERCODE { get; set; }
    }
}
