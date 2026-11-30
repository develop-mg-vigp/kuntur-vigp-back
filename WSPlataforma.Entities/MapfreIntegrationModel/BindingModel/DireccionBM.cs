using System;

namespace WSPlataforma.Entities.MapfreIntegrationModel.BindingModel
{
    public class DireccionBM
    {
        public string codPais { get; set; }
        public Nullable<int> codDepartamento { get; set; }
        public Nullable<int> codProvincia { get; set; }
        public Nullable<int> codDistrito { get; set; }
        public Nullable<int> tipDomicilio { get; set; }
        public string nomDomicilio { get; set; }
        public Nullable<int> tipNumero { get; set; }
        public string descNumero { get; set; }
        public Nullable<int> tipInterior { get; set; }
        public string nroInterior { get; set; }
        public Nullable<int> tipZona { get; set; }
        public string nomZona { get; set; }
        public string refDireccion { get; set; }
        public string codigoPostal { get; set; }
    }
}
