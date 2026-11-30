namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class LoadMasivePoliza
    {
        public LoadMasivePoliza()
        {

        }
        public LoadMasivePoliza(string[] line_array)
        {
            this.RAMO = line_array[0];
            this.OFICINA = line_array[1];
            this.CANAL_VENTA = line_array[2];
            this.TIPO_NEGOCIO = line_array[3];
            this.FACTURACION = line_array[4];
            this.REASEGURO = line_array[5];
            this.RENOVACION = line_array[6];
            this.MONEDA = line_array[7];
            this.MODULO = line_array[8];
            this.TASA = line_array[9];
            this.PRODUCTO = line_array[10];
            this.POLIZA = line_array[11];
            this.NACIONALIDAD = line_array[12];
            this.TIPO_DOC = line_array[13];
            this.NUM_DOC = line_array[14];
            this.NOMBRE_CLIENTE = line_array[15];
            this.RAZON_SOCIAL = line_array[16];
            this.FECHA_APROBACION = line_array[17];
            this.ESPECIALIDAD = line_array[18];
            this.FECHA_INGRESO = line_array[19];
            this.CODIGO_POSTAL = line_array[20];
            this.INICIO_VIGENCIA = line_array[21];
            this.FIN_VIGENCIA = line_array[22];
            this.FECHA_EMISION = line_array[23];
            this.FRECUENCIA_PAGO = line_array[24];
            this.TIPO_COMISION = line_array[25];
            this.COD_SBS_INTER = line_array[26];
            this.PORCENTAJE_COMISION = line_array[27];
            this.PARTICIPACION_INTER = line_array[28];
            this.FECHA_REGISTRO = line_array[29];
            this.EMAIL_CONTRATANTE = line_array[30];
            this.EMAIL_CONTRATANTE_1 = line_array[31];
            this.TIPO_DOC_INT = line_array[32];
            this.NUM_DOC_INT = line_array[33];
            this.APE_PATERNO_INT = line_array[34];
            this.APE_MATERNO_INT = line_array[35];
            this.NOMBRES_INT = line_array[36];
            this.FECHA_NAC_INT = line_array[37];
            this.DIRECCION_INT = line_array[38];
            this.CODIGO_POSTAL_INT = line_array[39];
            this.EMAIL_INT = line_array[40];
            this.RAZON_SOCIAL_INT = line_array[41];
            this.TIPO_INTERMEDIARIO_INT = line_array[42];
        }

        public string RAMO { get; set; }
        public string OFICINA { get; set; }
        public string CANAL_VENTA { get; set; }
        public string TIPO_NEGOCIO { get; set; }
        public string FACTURACION { get; set; }
        public string REASEGURO { get; set; }
        public string RENOVACION { get; set; }
        public string MONEDA { get; set; }
        public string MODULO { get; set; }
        public string TASA { get; set; }
        public string PRODUCTO { get; set; }
        public string POLIZA { get; set; }
        public string NACIONALIDAD { get; set; }
        public string TIPO_DOC { get; set; }
        public string NUM_DOC { get; set; }
        public string NOMBRE_CLIENTE { get; set; }
        public string RAZON_SOCIAL { get; set; }
        public string FECHA_APROBACION { get; set; }
        public string ESPECIALIDAD { get; set; }
        public string FECHA_INGRESO { get; set; }
        public string CODIGO_POSTAL { get; set; }
        public string INICIO_VIGENCIA { get; set; }
        public string FIN_VIGENCIA { get; set; }
        public string FECHA_EMISION { get; set; }
        public string FRECUENCIA_PAGO { get; set; }
        public string TIPO_COMISION { get; set; }
        public string COD_SBS_INTER { get; set; }
        public string PORCENTAJE_COMISION { get; set; }
        public string PARTICIPACION_INTER { get; set; }
        public string FECHA_REGISTRO { get; set; }
        public string EMAIL_CONTRATANTE { get; set; }
        public string EMAIL_CONTRATANTE_1 { get; set; }
        public string TIPO_DOC_INT { get; set; }
        public string NUM_DOC_INT { get; set; }
        public string APE_PATERNO_INT { get; set; }
        public string APE_MATERNO_INT { get; set; }
        public string NOMBRES_INT { get; set; }
        public string FECHA_NAC_INT { get; set; }
        public string DIRECCION_INT { get; set; }
        public string CODIGO_POSTAL_INT { get; set; }
        public string EMAIL_INT { get; set; }
        public string RAZON_SOCIAL_INT { get; set; }
        public string TIPO_INTERMEDIARIO_INT { get; set; }

    }
}
