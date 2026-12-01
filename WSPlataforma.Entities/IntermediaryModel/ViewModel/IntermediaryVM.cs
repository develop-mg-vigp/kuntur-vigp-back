using System;

namespace WSPlataforma.Entities.IntermediaryModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/IntermediaryModel/ViewModel/IntermediaryVM.cs).
     * Respuesta de la jerarquía comercial (GetAsesorVIGP, GetSupervisorVIGP, GetJefe).
     */
    public class IntermediaryVM
    {
        public Int64 NINTERMED { get; set; }

        public Int64 Id { get; set; }
        public string Name { get; set; }
    }
}
