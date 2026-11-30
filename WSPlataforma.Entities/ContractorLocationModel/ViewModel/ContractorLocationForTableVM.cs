using System;

namespace WSPlataforma.Entities.ViewModel
{
    public class ContractorLocationForTableVM
    {
        public Int32 Id { get; set; }
        public string Type { get; set; }
        public string Description { get; set; }
        public string IdActivity { get; set; }
        public string IdTechnical { get; set; }
        public string Activity { get; set; }
        public string EconomicActivity { get; set; }
        public string Delimiter { get; set; }
        public string State { get; set; }
        public string Departament { get; set; }
        public string Province { get; set; }
        public string Municipality { get; set; }
        /// <summary>
        /// Nombre de distrito
        /// </summary>
        public string DistrictName { get; set; }
        /// <summary>
        /// Nombre de provincia
        /// </summary>
        public string ProvinceName { get; set; }
        /// <summary>
        /// Nombre de departamento
        /// </summary>
        public string DepartmentName { get; set; }
        /// <summary>
        /// Dirección
        /// </summary>
        public string Address { get; set; }
    }
}
