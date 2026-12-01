namespace WSPlataforma.Entities.VidaInversionModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: en el legado (ClientController.ValidateLegalAge) la respuesta era un objeto anónimo.
     * Se tipa con los mismos nombres y orden. edadCalculada y esMayorDeEdad solo vienen cuando la fecha es válida
     * (son null y se omiten en el JSON en los casos de error, igual que en el legado).
     */
    public class ValidateLegalAgeVM
    {
        public string fechaIngresada { get; set; }
        public int? edadCalculada { get; set; }
        public bool? esMayorDeEdad { get; set; }
        public string mensaje { get; set; }
        public int cod_error { get; set; }
    }
}
