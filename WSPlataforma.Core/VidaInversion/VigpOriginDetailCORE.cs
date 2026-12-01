using System.Collections.Generic;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.OriginDetailModel;
using WSPlataforma.Entities.ProviderModel.BindingModel;
using WSPlataforma.Entities.ProviderModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Detalle de origen de fondos de la cotización VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (allí solo delega en el DA).
    /// </summary>
    public class VigpOriginDetailCORE
    {
        private readonly VigpOriginDetailDA _originDetailDA;

        public VigpOriginDetailCORE(VigpOriginDetailDA originDetailDA)
        {
            _originDetailDA = originDetailDA;
        }

        public GenericResponseVM InsUpdOriginDetailCab(OriginDetailBM data) => _originDetailDA.InsUpdOriginDetailCab(data);
        public List<OriginDetailBM> GetOriginDetailCab(OriginDetailBM data) => _originDetailDA.GetOriginDetailCab(data);
        public GenericResponseVM InsUpdOriginDetailDet(OriginDetailBM data) => _originDetailDA.InsUpdOriginDetailDet(data);
        public List<OriginDetailBM> GetOriginDetailDet(OriginDetailBM data) => _originDetailDA.GetOriginDetailDet(data);
        public GenericResponseVM DeleteOriginDetail(OriginDetailBM data) => _originDetailDA.DeleteOriginDetail(data);
        public ResponseProvider GetProviderListVIGP(ProviderBM data) => _originDetailDA.GetProviderListVIGP(data);
    }
}
