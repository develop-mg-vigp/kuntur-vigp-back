using System.Threading.Tasks;
using WSPlataforma.DA;
using WSPlataforma.Entities.MapfreIntegrationModel.BindingModel;
using WSPlataforma.Entities.MapfreIntegrationModel.ViewModel;

namespace WSPlataforma.Core
{
    public class MapfreIntegrationCORE
    {
        private MapfreIntegrationDA mapdreDA = new MapfreIntegrationDA();

        public async Task<EquivalenteVM> EquivalenciaMapfre(EquivalenteBM data)
        {
            return await mapdreDA.EquivalenciaMapfre(data);
        }
    }
}
