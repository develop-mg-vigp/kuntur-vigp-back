using System.Collections.ObjectModel;
using WSPlataforma.Entities.CobranzasModel;
using WSPlataforma.Entities.DocQuotationModel.ViewModel.Dto;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Cancellation;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Certificate;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Cover_complement_clause_additional;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Electronic_policy;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Endorsement;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.General_conditions;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Insured_proof;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Particular_conditions;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Request;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel.Summary;

namespace WSPlataforma.Entities.PrintPolicyModel
{
    public class GenericObservableCollection : IObservaleCollectionRequestVM, IObservaleCollectionParticularConditionstVM,
                                               IObservaleCollectionSummaryVM, IObservaleCollectionInsuredProofVM,
                                               IObservaleCollectionCertificateVM, IObservaleCollectionInfoGeneralQuotationVM,
                                               IObservaleCollectionEndorsementVM, IObservaleCollectionBaseAccountStatusVM

    {
        public ObservableCollection<PrintRequestVM> requestCollection { get; set; }
        public ObservableCollection<ParticularConditionsVM> particularConditionsCollection { get; set; }
        public ObservableCollection<GeneralConditionsVM> generalConditionsCollection { get; set; }
        public ObservableCollection<ElectronicPolicyVM> electronicPolicyCollection { get; set; }
        public ObservableCollection<CoverComplementAdVM> coverComplementAdCollection { get; set; }
        public ObservableCollection<SummaryVM> summaryCollection { get; set; }
        public ObservableCollection<InsuredProofVM> insuredProofCollection { get; set; }
        public ObservableCollection<CertificateVM> certificateCollection { get; set; }
        public ObservableCollection<InfoGeneralQuotationVM> quotationCollection { get; set; }
        public ObservableCollection<EndorsementVM> endorsementCollection { get; set; }
        public ObservableCollection<BaseGenerateAccountStatusVM> accountStatusCollection { get; set; }
        public ObservableCollection<CancellationVM> cancellationCollection { get; set; }
        public ObservableCollection<ProvisionalRecordVM> provisionalRecordCollection { get; set; }
    }
    public interface IObservaleCollectionRequestVM { ObservableCollection<PrintRequestVM> requestCollection { get; set; } }
    public interface IObservaleCollectionParticularConditionstVM { ObservableCollection<ParticularConditionsVM> particularConditionsCollection { get; set; } }
    public interface IObservaleCollectionSummaryVM { ObservableCollection<SummaryVM> summaryCollection { get; set; } }
    public interface IObservaleCollectionInsuredProofVM { ObservableCollection<InsuredProofVM> insuredProofCollection { get; set; } }
    public interface IObservaleCollectionCertificateVM { ObservableCollection<CertificateVM> certificateCollection { get; set; } }
    public interface IObservaleCollectionInfoGeneralQuotationVM { ObservableCollection<InfoGeneralQuotationVM> quotationCollection { get; set; } }
    public interface IObservaleCollectionEndorsementVM { ObservableCollection<EndorsementVM> endorsementCollection { get; set; } }
    public interface IObservaleCollectionBaseAccountStatusVM { ObservableCollection<BaseGenerateAccountStatusVM> accountStatusCollection { get; set; } }

}
