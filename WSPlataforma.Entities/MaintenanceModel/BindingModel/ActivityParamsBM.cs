using System.Collections.Generic;
using WSPlataforma.Entities.MaintenanceModel.ViewModel;

namespace WSPlataforma.Entities.MaintenanceModel.BindingModel
{
    public class ActivityParamsBM
    {
        public dynamic NMOVEMENT { get; set; }
        public dynamic NBRANCH { get; set; }
        public dynamic NPRODUCT { get; set; }
        public dynamic MINING { get; set; }
        public dynamic DEFFECDATE { get; set; }
        public dynamic SCOMMENT { get; set; }
        public dynamic SCOD_ACTIVITY { get; set; }
        public dynamic INICIO_VIGENCIA { get; set; }
        public dynamic COMENTARIO { get; set; }
        public dynamic ESTADO { get; set; }
        public dynamic FECHA_MODIF { get; set; }
        public dynamic USUARIO { get; set; }
        public dynamic PERFIL { get; set; }
        public List<ActivityVM> LIST_ACTIVITY { get; set; }
        public dynamic DFIN_VIGENCIA { get; set; }
        public int NPERFIL { get; set; }
        public int NTYPE_TRANSAC { get; set; }
    }

}
