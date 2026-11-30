using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.MapfreIntegrationModel.BindingModel
{
    public class ContratanteBM
    {
        public string tipDocum { get; set; }
        public string codDocum { get; set; }
        public string mcaFisico { get; set; }
        public string nombre { get; set; }
        public string apePaterno { get; set; }
        public string apeMaterno { get; set; }
        public string email { get; set; }
        public int tlfNumero { get; set; }
        public int tlfMovil { get; set; }
        public Nullable<int> tipCargo { get; set; }
        public string nomContacto { get; set; }
        public string fecNacimiento { get; set; }
        public Nullable<int> mcaSexo { get; set; }
        public Nullable<int> codProfesion { get; set; }
        public string tipActEconomica { get; set; }
        public string estadoCivil { get; set; }
        public string nacionalidad { get; set; }
        public List<DireccionBM> direccion { get; set; }
    }
}
