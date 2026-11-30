using System;

namespace WSPlataforma.Entities.AgencyModel.ViewModel
{
    public class GenericResponseVM
    {
        public Int32 StatusCode { get; set; } //Estado de respuesta de petición
        public string Message { get; set; } //Lista de mensajes de exito | error
        public Object GenericResponse { get; set; }  //Respuesta genérica, puede ser una tabla, string, etc.

        public Int32 TotalRowNumber { get; set; } //Si es una búsqueda con paginado, devolvemos el número total de registros 
        public int flagRelaunch { get; set; } = 0;

    }
}
