using System.Collections.ObjectModel;
namespace WSPlataforma.Entities.PrintPolicyModel.ViewModel.Insured_proof
{
    public class InsuredProofVM
    {
        public dynamic NPOLICY { get; set; }
        public dynamic SCLIENT_TIT { get; set; }
        public dynamic DINI_VIG { get; set; }
        public dynamic DFIN_VIG { get; set; }
        public dynamic SCOD_SBS { get; set; }
        public dynamic NTYPE_POLICY { get; set; }
        public dynamic TYPDOC_TIT { get; set; }

        public ObservableCollection<InsuredProofClientVM> clientList = new ObservableCollection<InsuredProofClientVM>();
    }

    public class ProvisionalRecordVM
    {
        public dynamic NPOLICY { get; set; }
        public dynamic SCLIENT { get; set; }
        public dynamic DEFFECDATE { get; set; }
        public dynamic DEXPIRDAT { get; set; }
        public dynamic SADDRESS { get; set; }
        public dynamic NTASA { get; set; }
        public dynamic NMONTH { get; set; }
        public dynamic NYEAR { get; set; }
        public dynamic NMONTH_AUX { get; set; }
        public dynamic NYEAR_AUX { get; set; }

        public ObservableCollection<InsuredProofClientVM> clientList = new ObservableCollection<InsuredProofClientVM>();
    }
}
