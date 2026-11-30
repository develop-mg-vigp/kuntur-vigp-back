namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class LoadMasiveAsegurados
    {
        public LoadMasiveAsegurados()
        {

        }
        public LoadMasiveAsegurados(string[] line_array)
        {
            Ramo = line_array[0];
            Producto = line_array[1];
            Poliza = line_array[2];
            Nacionalidad = line_array[3];
            TipoDocumento = line_array[4];
            NumeroDocumento = line_array[5];
            ApePaterno = line_array[6];
            ApeMaterno = line_array[7];
            Nombres = line_array[8];
            FechaNacimiento = line_array[9];
            Sexo = line_array[10];
            InicioVigencia = line_array[11];
            FinVigencia = line_array[12];
            EstadoCivil = line_array[13];
            Correo = line_array[14];
            Direccion = line_array[15];
            CodigoPostal = line_array[16];
            TipoTelefono = line_array[17];
            Telefono = line_array[18];
            Modulo = line_array[19];
            Salario = line_array[20];
            Prima = line_array[21];
            Transaccion = line_array[22];
            TipoTrabajador = line_array[23];
        }

        public string Ramo { get; set; }
        public string Producto { get; set; }
        public string Poliza { get; set; }
        public string Nacionalidad { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string ApePaterno { get; set; }
        public string ApeMaterno { get; set; }
        public string Nombres { get; set; }
        public string FechaNacimiento { get; set; }
        public string Sexo { get; set; }
        public string InicioVigencia { get; set; }
        public string FinVigencia { get; set; }
        public string EstadoCivil { get; set; }
        public string Correo { get; set; }
        public string Direccion { get; set; }
        public string CodigoPostal { get; set; }
        public string TipoTelefono { get; set; }
        public string Telefono { get; set; }
        public string Modulo { get; set; }
        public string Salario { get; set; }
        public string Prima { get; set; }
        public string Transaccion { get; set; }
        public string TipoTrabajador { get; set; }
    }
}
