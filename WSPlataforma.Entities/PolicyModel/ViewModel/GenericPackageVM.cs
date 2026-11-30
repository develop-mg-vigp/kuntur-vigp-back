using System;
using System.Collections.Generic;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class GenericPackageVM //Paquete de respuesta genérica usado para operaciones POST de inserción, actualización y eliminación
    {
        /*
         * Si obtenemos StatusCode==0, entonces estamos en un caso de operación exitosa, leemos  "SuccessMessageList",
         * sino si obtenemos StatusCode==1, entonces leemos "ErrorMessageList",
         * sino si obtenemos StatusCode==2, entonces estamos en un caso de operación exitosa pero con errores que no evitan que la operación continue, leemos ambos "successMessageList" y "errorMessageList"
         * sino si obtenemos StatusCode==3, entonces estamos en un caso de error no controlado, por lo tanto leemos "ErrorMessageList" pero no lo mostramos
         */
        public Int32 StatusCode { get; set; } //Estado de respuesta de petición: 0-exitoso, 1-fallido, 2-exitoso pero con fallas

        public List<string> MessageList { get; set; } //Lista de mensajes de exito | error, esto será eliminado y reemplazado por "successMessageList" y "errorMessageList"
        public List<string> SuccessMessageList { get; set; }
        public List<string> ErrorMessageList { get; set; }
        public Object GenericResponse { get; set; }  //Respuesta genérica, puede ser una tabla, string, etc.
        public string idproc { get; set; }
        public List<CotizadorDetalleVM> cotizadorDetalleList { get; set; } = new List<CotizadorDetalleVM>();
        public List<AmountPremiumList> amountPremiumListAnu { get; set; } = new List<AmountPremiumList>();
        public List<AmountPremiumList> amountPremiumListProp { get; set; } = new List<AmountPremiumList>();
        public List<AmountPremiumList> amountPremiumListAut { get; set; } = new List<AmountPremiumList>();
        public string total_asegurados { get; set; }
        public double tasa { get; set; }
        public double planilla { get; set; }
        public double prima { get; set; }
        public Int32 TotalRowNumber { get; set; } //Si es una búsqueda con paginado, devolvemos el número total de registros 

    }

    public class QuotationDetailVM //Paquete de respuesta genérica usado para operaciones POST de inserción, actualización y eliminación
    {
        /*
         * Si obtenemos StatusCode==0, entonces estamos en un caso de operación exitosa, leemos  "SuccessMessageList",
         * sino si obtenemos StatusCode==1, entonces leemos "ErrorMessageList",
         * sino si obtenemos StatusCode==2, entonces estamos en un caso de operación exitosa pero con errores que no evitan que la operación continue, leemos ambos "successMessageList" y "errorMessageList"
         * sino si obtenemos StatusCode==3, entonces estamos en un caso de error no controlado, por lo tanto leemos "ErrorMessageList" pero no lo mostramos
         */
        public Int32 StatusCode { get; set; } //Estado de respuesta de petición: 0-exitoso, 1-fallido, 2-exitoso pero con fallas

        public List<string> MessageList { get; set; } //Lista de mensajes de exito | error, esto será eliminado y reemplazado por "successMessageList" y "errorMessageList"
        public List<string> SuccessMessageList { get; set; }
        public List<string> ErrorMessageList { get; set; }
        public PolizaEmitCAB GenericResponse { get; set; } = new PolizaEmitCAB(); //Respuesta genérica, puede ser una tabla, string, etc.
        public string idproc { get; set; }
        public List<CotizadorDetalleVM> cotizadorDetalleList { get; set; } = new List<CotizadorDetalleVM>();
        public List<AmountPremiumList> amountPremiumListAnu { get; set; } = new List<AmountPremiumList>();
        public List<AmountPremiumList> amountPremiumListProp { get; set; } = new List<AmountPremiumList>();
        public List<AmountPremiumList> amountPremiumListAut { get; set; } = new List<AmountPremiumList>();
        public string total_asegurados { get; set; }
        public double tasa { get; set; }
        public double planilla { get; set; }
        public double prima { get; set; }
        public Int32 TotalRowNumber { get; set; } //Si es una búsqueda con paginado, devolvemos el número total de registros 

    }


}
