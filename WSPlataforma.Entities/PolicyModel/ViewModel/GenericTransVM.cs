using System;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class GenericTransVM
    {
        public object C_TABLE { get; set; }  //Respuesta genérica, puede ser una tabla, string, etc.

        public Int64 P_NTOTALROWS { get; set; } //Si es una búsqueda con paginado, devolvemos el número total de registros 
    }
}
