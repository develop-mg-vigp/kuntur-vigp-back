using System;
namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class tramaIngresoBM
    {
        //INI MARC
        public int tipoDocumento { get; set; }
        //FIN MARC
        //public int? nroAsegurado { get; set; }
        public string nroDocumento { get; set; }
        public string nroApellidoPaterno { get; set; }
        public string nroApellidoMaterno { get; set; }
        public string nombres { get; set; }
        public Nullable<int> codSexo { get; set; }
        public Nullable<DateTime> fechaNacimiento { get; set; }
        public Nullable<int> codTipoTrabajador { get; set; }
        public Nullable<float> sueldoBruto { get; set; }
        public string sede { get; set; }
        public dynamic tipoMovimiento { get; set; }
        public string paisNacimiento { get; set; }
        /*public Nullable<float> sueldoMaximo { get; set; }
        public Nullable<int> edad { get; set; }*/
    }
}
