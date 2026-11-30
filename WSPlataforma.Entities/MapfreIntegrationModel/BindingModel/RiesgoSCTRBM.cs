namespace WSPlataforma.Entities.MapfreIntegrationModel.BindingModel
{
    public class RiesgoSCTRBM
    {
        public dynamic numRiesgoPension { get; set; } // WS declarar
        public string nomCategoriaPension { get; set; } // WS declarar
        public string nomCentroRiesgoPension { get; set; }
        public double tasaPension { get; set; } // WS declarar
        public int numAsegPension { get; set; }
        public int impPlanillaPension { get; set; }
        //public int codCategoriaPension { get; set; }//

        public int numRiesgoSalud { get; set; }
        public string nomCategoriaSalud { get; set; } // WS declarar
        public string nomCentroRiesgoSalud { get; set; } // WS declarar
        public double tasaSalud { get; set; } // WS declarar
        public int numAsegSalud { get; set; }
        public int impPlanillaSalud { get; set; }
        //public int codCategoriaSalud { get; set; }//
    }
}
