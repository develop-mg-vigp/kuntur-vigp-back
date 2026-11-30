using System;

namespace WSPlataforma.Entities.AgencyModel.BindingModel
{
    public class DataToSearchBM
    {
        public string SearchType { get; set; }  //tipo de búsqueda 1: por nombre y apellido | 2: por número de documento
        public string DocumentType { get; set; }    // tipo de documento
        public string DocumentNumber { get; set; } //número de documento
        public string PersonType { get; set; } //tipo de persona 1:natural | 2:jurídica
        //public string LegalName { get; set; } //razón social
        public string FirstName { get; set; } //nombres
        public string PaternalLastName { get; set; }    //apellido paterno
        public string MaternalLastName { get; set; }    //apellido materno
        public int LimitPerpage { get; set; }   //número de registros a devolver
        public int PageNumber { get; set; }     //número de página
        public DateTime AgencyStartDate { get; set; } //fecha inferior de agenciamiento
        public DateTime AgencyEndDate { get; set; } //fecha superior de agenciamiento
    }
}
