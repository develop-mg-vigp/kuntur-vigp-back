using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class GenericResponseVM
    {
        public Int32 StatusCode { get; set; }
        public string Message { get; set; }
        public Object GenericResponse { get; set; }  //Respuesta genérica, puede ser una tabla, string, etc.

        public Int32 TotalRowNumber { get; set; } //Si es una búsqueda con paginado, devolvemos el número total de registros 
    }
}
