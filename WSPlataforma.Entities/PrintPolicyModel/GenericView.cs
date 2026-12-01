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
    public class GenericView : IRequestVM, IParticularConditionsVM, IGeneralConditionsVM, ISummaryVM,
                               IInsuredProofVM, ICertificateVM, IInfoGeneralQuotationVM, IEndorsementnVM,
                               IBaseGenerateAccountStatusVM
    {
        public PrintRequestVM requestVM { get; set; } = new PrintRequestVM();
        public ParticularConditionsVM particularConditionsVM { get; set; }
        public GeneralConditionsVM generalConditionsVM { get; set; }
        public ElectronicPolicyVM electronicPolicyVM { get; set; }
        public CoverComplementAdVM coverComplementAdVM { get; set; }
        public SummaryVM summaryVM { get; set; }
        public InsuredProofVM insuredProofVM { get; set; }
        public CertificateVM certificateVM { get; set; }
        public CancellationVM cancellationVM { get; set; }
        public InfoGeneralQuotationVM infoGeneralQuotationVM { get; set; }
        public EndorsementVM endorsementVM { get; set; }
        public BaseGenerateAccountStatusVM baseAccountStatusVM { get; set; }
        public ProvisionalRecordVM provisionalRecordVM { get; set; }
    }

    public interface IRequestVM { PrintRequestVM requestVM { get; set; } }
    public interface IParticularConditionsVM { ParticularConditionsVM particularConditionsVM { get; set; } }
    public interface IGeneralConditionsVM { GeneralConditionsVM generalConditionsVM { get; set; } }
    public interface IElectronicPolicyVM { ElectronicPolicyVM electronicPolicyVM { get; set; } }
    public interface ICoverComplementAdVM { CoverComplementAdVM coverComplementAdVM { get; set; } }
    public interface ISummaryVM { SummaryVM summaryVM { get; set; } }
    public interface IInsuredProofVM { InsuredProofVM insuredProofVM { get; set; } }
    public interface ICertificateVM { CertificateVM certificateVM { get; set; } }
    public interface IInfoGeneralQuotationVM { InfoGeneralQuotationVM infoGeneralQuotationVM { get; set; } }
    public interface IEndorsementnVM { EndorsementVM endorsementVM { get; set; } }
    public interface IBaseGenerateAccountStatusVM { BaseGenerateAccountStatusVM baseAccountStatusVM { get; set; } }
    public interface IProvisionalRecordVM { ProvisionalRecordVM provisionalRecordVM { get; set; } }
}

