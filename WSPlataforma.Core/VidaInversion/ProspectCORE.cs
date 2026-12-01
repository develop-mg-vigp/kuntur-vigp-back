using System.Collections.Generic;
using System.Threading.Tasks;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.IntermediaryModel.ViewModel;
using WSPlataforma.Entities.ProspectModel.BindingModel;
using WSPlataforma.Entities.ProspectModel.ViewModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Reglas de negocio de prospectos VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/ProspectCORE.cs (allí también solo delega en el DA).
    /// </summary>
    public class ProspectCORE
    {
        private readonly ProspectDA _prospectDA;

        public ProspectCORE(ProspectDA prospectDA)
        {
            _prospectDA = prospectDA;
        }

        // Bandeja
        public List<ListProspectVM> GetAllProspect(ProspectClientBM data) => _prospectDA.GetProspects(data);
        public ListProspectVM GetProspectById(ProspectClientBM data) => _prospectDA.GetProspectById(data);
        public ListProspectVM SearchProspectQuotation(ProspectClientBM data) => _prospectDA.SearchProspectQuotation(data);

        // Jerarquía comercial
        public List<IntermediaryVM> GetAsesorVIGP(ProspectClientBM data) => _prospectDA.GetAsesorVIGP(data);
        public List<IntermediaryVM> GetSupervisorVIGP(ProspectClientBM data) => _prospectDA.GetSupervisorVIGP(data);
        public List<IntermediaryVM> GetJefeVIGP(ProspectClientBM data) => _prospectDA.GetJefeVIGP(data);

        // Alta y consulta
        public Task<ResponseVM> InsertProspect(List<ProspectClientBM> data) => _prospectDA.InsertProspect(data);
        public ConsultProspectVM ConsultProspect(ConsultProspectBM data) => _prospectDA.ConsultProspect(data);
        public ConsultDataComplementaryVM ConsultDataComplementary(ConsultDataComplementaryBM data) => _prospectDA.ConsultDataComplementary(data);
        public ResponseVM ValidateClientProspect(ProspectClientBM data) => _prospectDA.ValidateClientProspect(data);
        public ResponseVM ApproveNegativeRecord(ApproveRegNegBM data) => _prospectDA.ApproveNegativeRecord(data);

        // Dirección, feriados e intermediarios
        public ResponseVM SaveDirection(ProspectClientAddressBM data) => _prospectDA.SaveDirectionClient(data);
        public List<string> GetHolidaysBetweenCurrentMonth() => _prospectDA.GetHolidaysBetweenCurrentMonth();
        public IntermedsVM GetIntermeds(IntermedsBM data) => _prospectDA.GetIntermeds(data);
        public ResponseVM ReasignarIntermediario(ReasignBM data) => _prospectDA.ReasignarIntermediario(data);
    }
}
