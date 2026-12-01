using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.VidaInversionModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Cumplimiento VIGP (Idecon, Registro Negativo, World Check, origen PEP).
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/ProspectCORE.cs (allí también solo delega en el DA).
    /// </summary>
    public class ComplianceCORE
    {
        private readonly ComplianceDA _complianceDA;

        public ComplianceCORE(ComplianceDA complianceDA)
        {
            _complianceDA = complianceDA;
        }

        // Consultas
        public ConsultaIdeconVM ConsultaIdecon(ConsultaIdeconBM data) => _complianceDA.ConsultaIdecon(data);
        public ConsultaRNVM ConsultaRegistroNegativo(ConsultaRegistroNegativoBM data) => _complianceDA.ConsultaRegistroNegativo(data);
        public ConsultaWorldCheckVM ConsultaWorldCheck(ConsultaWorldCheckBM data) => _complianceDA.ConsultaWorldCheck(data);
        public ConsultaOriginPepVM ConsultaOriginPep(ConsultaOriginPepBM data) => _complianceDA.ConsultaOriginPep(data);

        // Grabación
        public ResponseVM InsUpdIdecon(InsUpdIdeconBM data) => _complianceDA.InsUpdIdecon(data);
        public ResponseVM InsUpdRegistroNegativo(InsUpdRegistroNegativoBM data) => _complianceDA.InsUpdRegistroNegativo(data);
        public ResponseVM InsUpdWorldCheck(InsUpdWorldCheckBM data) => _complianceDA.InsUpdWorldCheck(data);
        public ResponseVM InsUpdQOPep(InsUpdQOPep data) => _complianceDA.InsUpdQOPep(data);
    }
}
