using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class GenericResponseVM  //Paquete de respuesta genérica usado para operaciones POST de inserción, actualización y eliminación
    {
        public Int32 StatusCode { get; set; } //Estado de respuesta de petición: 0-exitoso, 1-fallido, 2-exitoso pero con fallas
        /*
         * Si obtenemos StatusCode==0, entonces leemos  "successMessageList",
         * sino si obtenemos StatusCode==1, entonces leemos "errorMessageList",
         * sino si obtenemos StatusCode==3, entonces leemos ambos "successMessageList" y "errorMessageList"
         */
        public List<string> MessageList { get; set; } //Lista de mensajes de exito | error, esto será eliminado y reemplazado por "successMessageList" y "errorMessageList"
        public List<string> SuccessMessageList { get; set; }
        public List<string> ErrorMessageList { get; set; } = new List<string>();
        public Object GenericResponse { get; set; }  //Respuesta genérica, puede ser una tabla, string, etc.
        public string Message { get; set; }

        public Int32 TotalRowNumber { get; set; } //Si es una búsqueda con paginado, devolvemos el número total de registros 
        public string MessageError { get; set; }
        public int ErrorCode { get; set; }
        public string[] archivos { get; set; }
        public int GenericFlag { get; set; }
        public string Transaction { get; set; }
        public string FechaExp { get; set; }

        public int Order { get; set; } // GCAA 26032024
        public int flagRelaunch { get; set; } = 0;
    }
}
