using System.Collections.ObjectModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Particular_conditions;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Request;

namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Endorsement
{
    public class EndorsementVM
    {
        public dynamic NENDOSO { get; set; }
        public dynamic INI_VIG_ENDOSO { get; set; }
        public dynamic FIN_VIG_ENDOSO { get; set; }
        public dynamic NPOLICY { get; set; }
        public dynamic DISSUEDAT { get; set; }
        public dynamic SRATEPAY { get; set; }
        public dynamic SWAY_PAY { get; set; }
        public dynamic DINI_VIG { get; set; }
        public dynamic DFIN_VIG { get; set; }
        public dynamic INI_VIG_POLICY { get; set; }
        public dynamic FIN_VIG_POLICY { get; set; }
        public dynamic SCLIENT_TIT { get; set; }
        public dynamic SIDDOC_TIT { get; set; }
        public dynamic SSTREET_TIT { get; set; }
        public dynamic SMUNI_PROV_TIT { get; set; }
        public dynamic SPHONE1_TIT { get; set; }
        public dynamic L_FECHA { get; set; }
        public dynamic FRECUENCIA_PAGO { get; set; }
        public dynamic FORMA_PAGO { get; set; }
        public dynamic DPUBLIC { get; set; }
        public dynamic NINSURED_M { get; set; }
        public dynamic NTYPE_POLICY { get; set; }
        public dynamic TYPDOC_TIT { get; set; }
        public dynamic NPLANILLA { get; set; }
        public dynamic NCOMMI_BROKER { get; set; }
        public dynamic NCOMMI_PROMO { get; set; }
        public dynamic NCOMMI_COMER { get; set; }
        public PrintRequestVM requestVM { get; set; }
        public ParticularConditionsVM particularConditionsVM { get; set; }
        public PrintRequestInsuredVM requestInsuredVM { get; set; }
        public ObservableCollection<PrintRequestInsuredVM> insuredList = new ObservableCollection<PrintRequestInsuredVM>();

    }
}
