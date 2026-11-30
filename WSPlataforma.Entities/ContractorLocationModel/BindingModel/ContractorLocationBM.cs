using System;

namespace WSPlataforma.Entities.BindingModel
{
    public class ContractorLocationBM
    {
        public string Action { get; set; } // 1 agregar, 2 modificar
        public Int32 Id { get; set; }
        public string TypeId { get; set; }
        public string Description { get; set; }
        public string EconomicActivityId { get; set; }
        public string StateId { get; set; }
        public string ContractorId { get; set; }

        public string Address { get; set; }
        public string DistrictId { get; set; }
        public string ProvinceId { get; set; }
        public string DepartmentId { get; set; }

        public int UserCode { get; set; }
    }
}
