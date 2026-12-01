using System;
using System.Globalization;
using System.Threading.Tasks;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.SourceXClientModel.BindingModel;
using WSPlataforma.Entities.SourceXClientModel.ViewModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Servicios de cliente que usa VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (SourceXClient solo delega en el DA) y
    /// WSPlataforma/Controllers/ClientController.cs (ValidateLegalAge, cuya lógica estaba en el controlador).
    /// </summary>
    public class VigpClientCORE
    {
        private readonly VigpClientDA _clientDA;

        public VigpClientCORE(VigpClientDA clientDA)
        {
            _clientDA = clientDA;
        }

        public Task<SourceXClientVM> SourceXClient(SourceXClientBM data) => _clientDA.SourceXClient(data);

        /// <summary>
        /// Calcula la edad a hoy (hora del servidor) a partir de una fecha "dd/MM/yyyy" y si es mayor de edad (≥ 18).
        /// cod_error 1 si la fecha falta o no tiene ese formato. No usa base de datos.
        /// </summary>
        public ValidateLegalAgeVM ValidateLegalAge(string birthday)
        {
            if (string.IsNullOrWhiteSpace(birthday))
            {
                return new ValidateLegalAgeVM
                {
                    fechaIngresada = birthday,
                    mensaje = "La fecha de nacimiento es requerida.",
                    cod_error = 1
                };
            }

            bool esFechaValida = DateTime.TryParseExact(birthday, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime fechaNac);

            if (!esFechaValida)
            {
                return new ValidateLegalAgeVM
                {
                    fechaIngresada = birthday,
                    mensaje = "Formato de fecha inválido. Debe ser dd/MM/yyyy.",
                    cod_error = 1
                };
            }

            DateTime hoy = DateTime.Today;
            int edad = hoy.Year - fechaNac.Year;

            // Restamos 1 año si el cumpleaños todavía no ha ocurrido en el año actual
            if (fechaNac.Date > hoy.AddYears(-edad))
                edad--;

            bool esMayor = edad >= 18;

            return new ValidateLegalAgeVM
            {
                fechaIngresada = birthday,
                edadCalculada = edad,
                esMayorDeEdad = esMayor,
                mensaje = esMayor ? "La persona es mayor de edad." : "La persona es menor de edad.",
                cod_error = 0
            };
        }
    }
}
