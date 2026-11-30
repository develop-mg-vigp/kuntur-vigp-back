using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class StatusChangeBM //Petición para cambiar estado de cotización
    {
        public string QuotationNumber { get; set; } //Número de cotización

        public Int32 Status { get; set; }   //nuevo estado de cotización
        public Int32? Reason { get; set; }   //Motivo de cambio de estado
        public string Comment { get; set; }  //Comentario sobre el cambio de estado

        public string User { get; set; }  //Usuario
        public Int32? Product { get; set; }   //Producto de cotizacion
        public Int32? Nbranch { get; set; }   //Producto de cotizacion
        public string path { get; set; }

        public Int32? Gloss { get; set; }   //Motivo de cambio de estado
        public string GlossComment { get; set; }  //Comentario sobre el cambio de estado

        public AuthorizedRateBM[] saludAuthorizedRateList { get; set; } //lista de inserciones de tasa autorizada para realizar
        public AuthorizedRateBM[] pensionAuthorizedRateList { get; set; }   //lista de inserciones de tasa autorizada para realizar

        public BrokerBM[] brokerList { get; set; }

        public int Flag { get; set; }

        public string origen { get; set; }
        public string idProcess { get; set; }

        public int FlagCIP { get; set; }
        public string pagoElegido { get; set; }
        public string Comment2 { get; set; }
        public int RenovateStatus { get; set; }
        public string CodigoProceso { get; set; } //SCTR-1199
    }

}
