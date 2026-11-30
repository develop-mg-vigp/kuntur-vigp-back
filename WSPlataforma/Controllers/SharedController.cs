using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.StaticFiles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using WSPlataforma.Core;
using WSPlataforma.Entities.DemandProcessModel.ViewModel;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.SharedModel.ViewModel;
using WSPlataforma.Others.FiltersAttribute;
using WSPlataforma.Util;

namespace WSPlataforma.Controllers
{
    [ApiController]
    [Route("Api/SharedManager")]
    [EnableCorsDinamico]
    public class SharedController : ControllerBase
    {
        private SharedCORE sharedCore = new SharedCORE();

        /// <summary>
        /// Obtiene el correo electrónico configurado para el contratante (Facturación Electrónica).
        /// </summary>
        /// <returns>Retorna una cadena con el correo del contratante.</returns>
        [Route("GetMailFE")]
        [HttpGet]
        [SecurityValidationAttribute]
        public String GetMailFE()
        {
            return sharedCore.GetMailFE();
        }

        /// <summary>
        /// Obtiene y lista los tipos de documentos válidos para el Sistema Nacional de Tránsito (SNT).
        /// </summary>
        /// <returns>Retorna la lista de tipos de documentos SNT.</returns>
        [Route("GetDocumentTypeSntList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<DocumentTypeSntVM> GetDocumentTypeSntList()
        {
            return sharedCore.GetDocumentTypeSntList();
        }

        /// <summary>
        /// Obtiene la descripción detallada de una moneda específica.
        /// </summary>
        /// <param name="NCODIGINT">Código identificador de la moneda.</param>
        /// <returns>Retorna la descripción de la moneda consultada.</returns>
        [Route("GetCurrencyDescription")]
        [HttpGet]
        [SecurityValidationAttribute]
        public String GetCurrencyDescription([FromQuery] decimal NCODIGINT)
        {
            return sharedCore.GetCurrencyDescription(NCODIGINT);
        }

        /// <summary>
        /// Obtiene la descripción de un recargo específico.
        /// </summary>
        /// <param name="NCODREC">Código identificador del recargo.</param>
        /// <returns>Retorna la descripción del recargo consultado.</returns>
        [Route("GetRechargeDescription")]
        [HttpGet]
        [SecurityValidationAttribute]
        public String GetRechargeDescription([FromQuery] decimal NCODREC)
        {
            return sharedCore.GetRechargeDescription(NCODREC);
        }

        /// <summary>
        /// Obtiene el catálogo de los tipos de cobertura disponibles en el sistema.
        /// </summary>
        /// <returns>Retorna una lista con los tipos de cobertura.</returns>
        [Route("GetCoverTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<CoverTypeVM> GetCoverTypeList()
        {
            return sharedCore.GetCoverTypeList();
        }

        /// <summary>
        /// Obtiene el catálogo de los tipos de recargo disponibles.
        /// </summary>
        /// <returns>Retorna una lista con los tipos de recargo.</returns>
        [Route("GetRechargeTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<RechargeTypeVM> GetRechargeTypeList()
        {
            return sharedCore.GetRechargeTypeList();
        }

        /// <summary>
        /// Obtiene la lista general de siniestros registrados.
        /// </summary>
        /// <returns>Retorna una lista con la información de los siniestros.</returns>
        [Route("GetSinisterList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<SinisterVM> GetSinisterList()
        {
            return sharedCore.GetSinisterList();
        }

        /// <summary>
        /// Obtiene una lista de valores genéricos utilizados para catálogos menores.
        /// </summary>
        /// <returns>Retorna una lista de elementos genéricos.</returns>
        [Route("GetGenericList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<GenericVM> GetGenericList()
        {
            return sharedCore.GetGenericList();
        }

        /// <summary>
        /// Obtiene la lista de clasificaciones paramétricas del sistema.
        /// </summary>
        /// <returns>Retorna el listado de clasificaciones disponibles.</returns>
        [Route("GetClasificationList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ClasificationVM> GetClasificationList()
        {
            return sharedCore.GetClasificationList();
        }

        /// <summary>
        /// Obtiene el catálogo de las compañías aseguradoras y reaseguradoras.
        /// </summary>
        /// <returns>Retorna la lista de aseguradoras.</returns>
        [Route("GetReInsuranceList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ReInsuranceVM> GetReInsuranceList()
        {
            return sharedCore.GetReInsuranceList();
        }

        /// <summary>
        /// Obtiene la lista de perfiles o cuentas contables.
        /// </summary>
        /// <returns>Retorna la lista de registros contables.</returns>
        [Route("GetContabilityList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ContabilityVM> GetContabilityList()
        {
            return sharedCore.GetContabilityList();
        }

        /// <summary>
        /// Obtiene la lista de tablas y tasas de mortalidad.
        /// </summary>
        /// <returns>Retorna la lista de datos de mortalidad configurados.</returns>
        [Route("GetMortalityList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<MortalityVM> GetMortalityList()
        {
            return sharedCore.GetMortalityList();
        }

        /// <summary>
        /// Obtiene la lista de estados genéricos (Activo, Inactivo, Anulado, etc.) del sistema.
        /// </summary>
        /// <returns>Retorna el listado de estados.</returns>
        [Route("GetStateList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<StateVM> GetStateList()
        {
            return sharedCore.GetStateList();
        }

        /// <summary>
        /// Obtiene la lista general de ramos (líneas de negocio) configurados en la plataforma.
        /// </summary>
        /// <param name="branch">Código opcional del ramo para filtrar la búsqueda.</param>
        /// <returns>Retorna el catálogo de ramos habilitados.</returns>
        [Route("GetBranchList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<BranchVM> GetBranchList([FromQuery] string branch = null)
        {
            return sharedCore.GetBranchList(branch);
        }

        /// <summary>
        /// Obtiene la lista de ramos filtrada específicamente por el identificador del producto y de la EPS asociada.
        /// </summary>
        /// <param name="productId">Código o identificador del producto.</param>
        /// <param name="epsId">Código o identificador de la EPS.</param>
        /// <returns>Retorna los ramos que coinciden con los criterios dados.</returns>
        [Route("GetBranches")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<BranchVM> GetBranches([FromQuery] string productId, [FromQuery] string epsId)
        {
            return sharedCore.GetBranches(productId, epsId);
        }

        /// <summary>
        /// Obtiene la lista de productos disponibles que pertenecen a un ramo en particular.
        /// </summary>
        /// <param name="P_NBRANCH">Código del ramo (Branch) a consultar.</param>
        /// <returns>Retorna el catálogo de productos asociados al ramo.</returns>
        [Route("GetProductsListByBranch")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ProductVM> GetProductsListByBranch([FromQuery] string P_NBRANCH)
        {
            return sharedCore.GetProductsListByBranch(P_NBRANCH);
        }

        /// <summary>
        /// Obtiene el catálogo de los tipos de personas (Natural, Jurídica, etc.).
        /// </summary>
        /// <returns>Retorna la lista de tipos de personas.</returns>
        [Route("GetPersonTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<PersonTypeVM> GetPersonTypeList()
        {
            return sharedCore.GetPersonTypeList();
        }

        /// <summary>
        /// Obtiene el catálogo de los tipos de documentos de identidad (DNI, CE, Pasaporte, etc.) permitidos según el producto.
        /// </summary>
        /// <param name="codProducto">Código del producto para el cual aplican los tipos de documentos.</param>
        /// <returns>Retorna la lista de tipos de documento válidos.</returns>
        [Route("GetDocumentTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<DocumentTypeVM> GetDocumentTypeList([FromQuery] string codProducto)
        {
            return sharedCore.GetDocumentTypeList(codProducto);
        }

        /// <summary>
        /// Obtiene el catálogo maestro de los tipos de ocupaciones o trabajos.
        /// </summary>
        /// <returns>Retorna la lista de ocupaciones configuradas en el sistema.</returns>
        [Route("GetOccupationTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        //[EncryptApi]
        public List<OccupationTypeVM> GetOccupationTypeList()
        {
            return sharedCore.GetOccupationTypeList();
        }

        /// <summary>
        /// Obtiene los identificadores y descripciones de los perfiles especiales configurados.
        /// </summary>
        /// <returns>Retorna la lista de perfiles especiales disponibles.</returns>
        [Route("GetProfileEsp")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ProfileCampVM> GetProfileEsp()
        {
            return sharedCore.GetProfileEsp();
        }

        /// <summary>
        /// Obtiene el catálogo de distritos pertenecientes a una provincia específica.
        /// </summary>
        /// <param name="provinceId">Código identificador de la provincia.</param>
        /// <returns>Retorna la lista de distritos correspondientes.</returns>
        [Route("GetDistrictList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<DistrictVM> GetDistrictList([FromQuery] Int32 provinceId)
        {
            return sharedCore.GetDistrictList(provinceId);
        }

        /// <summary>
        /// Obtiene el catálogo de provincias pertenecientes a un departamento específico.
        /// </summary>
        /// <param name="departmentId">Código identificador del departamento.</param>
        /// <returns>Retorna la lista de provincias correspondientes.</returns>
        [Route("GetProvinceList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ProvinceVM> GetProvinceList([FromQuery] Int32 departmentId)
        {
            return sharedCore.GetProvinceList(departmentId);
        }

        /// <summary>
        /// Obtiene el catálogo maestro de todos los departamentos a nivel nacional.
        /// </summary>
        /// <returns>Retorna la lista de departamentos configurados.</returns>
        [Route("GetDepartmentList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<DepartmentVM> GetDepartmentList()
        {
            return sharedCore.GetDepartmentList();
        }

        /// <summary>
        /// Obtiene la lista de actividades técnicas asociadas a un producto (por defecto producto 2).
        /// </summary>
        /// <param name="codProducto">Código del producto a consultar.</param>
        /// <returns>Retorna el catálogo de actividades técnicas aplicables.</returns>
        [Route("GetTechnicalActivityList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<TechnicalActivityVM> GetTechnicalActivityList([FromQuery] int codProducto = 2)
        {
            return sharedCore.GetTechnicalActivityList(codProducto);
        }

        /// <summary>
        /// Obtiene la lista de actividades económicas filtradas según la actividad técnica previamente seleccionada.
        /// </summary>
        /// <param name="technicalActivityId">Código de la actividad técnica de referencia.</param>
        /// <returns>Retorna las actividades económicas relacionadas.</returns>
        [Route("GetEconomicActivityList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<EconomicActivityVM> GetEconomicActivityList([FromQuery] string technicalActivityId = "")
        {
            return sharedCore.GetEconomicActivityList(technicalActivityId ?? "");
        }

        /// <summary>
        /// Obtiene la lista general de ocupaciones profesionales y oficios.
        /// </summary>
        /// <returns>Retorna la lista estructurada de ocupaciones.</returns>
        [Route("GetOccupationsList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<TechnicalActivityVM> GetOccupationsList()
        {
            return sharedCore.GetOccupationsList();
        }

        /// <summary>
        /// Obtiene los tipos de facturas o comprobantes de pago aplicables según el producto y perfil.
        /// </summary>
        /// <param name="codproducto">Código del producto evaluado.</param>
        /// <param name="perfil">Identificador del perfil del usuario (opcional).</param>
        /// <returns>Retorna la lista de tipos de facturas disponibles.</returns>
        [Route("GetTypeFactura")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<TypeFacturaVM> GetTypeFactura([FromQuery] string codproducto, [FromQuery] int perfil = 0)
        {
            return sharedCore.GetTypeFactura(codproducto, perfil);
        }

        /// <summary>
        /// Sube un archivo al servidor y lo ubica en el directorio correspondiente según el parámetro rootName.
        /// </summary>
        /// <param name="fileName">Nombre con el que se guardará el archivo físicamente.</param>
        /// <param name="rootName">Identificador del directorio destino (ej. "agency", "otro").</param>
        /// <returns>Retorna un objeto indicando el éxito o fallo de la subida, junto con la ruta física final.</returns>
        [HttpPost]
        [Route("UploadFile")]
        [SecurityValidationAttribute]
        public async Task<GenericResponseVM> UploadFile([FromQuery] string fileName, [FromQuery] string rootName)
        {
            if (!Request.HasFormContentType || Request.Form.Files.Count == 0)
            {
                return new GenericResponseVM
                {
                    StatusCode = 1,
                    Message = "El requerimiento no contiene un contenido válido."
                };
            }

            string basePath = @"D:\Laboratorio\";
            string filePath = basePath;

            switch (rootName)
            {
                case "agency":
                    filePath = Path.Combine(basePath, "Agency");
                    if (!Directory.Exists(filePath))
                    {
                        Directory.CreateDirectory(filePath);
                    }
                    break;
                case "otro":
                    break;
                default:
                    return new GenericResponseVM
                    {
                        StatusCode = 1,
                        Message = "EL directorio no es válido"
                    };
            }

            try
            {
                var file = Request.Form.Files.FirstOrDefault();

                if (file != null && file.Length > 0)
                {
                    string fullPath = Path.Combine(filePath, fileName);

                    using (var fileStream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(fileStream);
                    }

                    return new GenericResponseVM
                    {
                        StatusCode = 0,
                        Message = "Archivo subido exitosamente.",
                        GenericResponse = fullPath
                    };
                }

                return new GenericResponseVM
                {
                    StatusCode = 1,
                    Message = "Archivo no puedo ser subido."
                };
            }
            catch (Exception e)
            {
                return new GenericResponseVM
                {
                    StatusCode = 1,
                    Message = e.Message
                };
            }
        }

        /// <summary>
        /// Obtiene la lista de rutas de archivos contenidos en un directorio específico del servidor o NAS.
        /// </summary>
        /// <param name="folderPath">Ruta absoluta del directorio a inspeccionar.</param>
        /// <returns>Retorna un arreglo de cadenas con las rutas de los archivos encontrados.</returns>
        [HttpGet]
        [Route("GetFilePaths")]
        [SecurityValidationAttribute]
        public string[] GetFilePaths([FromQuery] string folderPath)
        {
            try
            {
                using (var conn = NetworkConnectionManager.Instance.Connect(@"\\Prtsrvnasapp\PRD", ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS"), makePersistent: true))
                {
                    return Directory.GetFiles(folderPath, "*", SearchOption.TopDirectoryOnly);
                }
            }
            catch (System.IO.DirectoryNotFoundException dnfEx)
            {
                return new string[] { dnfEx.Message };
            }
        }

        /// <summary>
        /// Realiza la descarga segura de un archivo almacenado en el servidor o NAS de la plataforma.
        /// </summary>
        /// <param name="filePath">Ruta relativa del archivo a descargar.</param>
        /// <returns>Retorna el contenido del archivo en formato de respuesta HTTP para su descarga.</returns>
        [HttpGet]
        [Route("DownloadFile")]
        [SecurityValidationAttribute]
        public IActionResult DownloadFile([FromQuery] string filePath)
        {
            IDisposable conn = null;
            try
            {
                if (string.IsNullOrWhiteSpace(filePath)) return BadRequest("Ruta inválida");
                string basePath = ELog.obtainConfig("pathMainNAS");
                string normalizedBasePath = Path.GetFullPath(basePath);
                if (!normalizedBasePath.EndsWith(Path.DirectorySeparatorChar.ToString())) normalizedBasePath += Path.DirectorySeparatorChar;
                string safePath = Path.GetFullPath(Path.Combine(normalizedBasePath, filePath));

                string[] whiteListPaths = (ELog.obtainConfig("WhiteListPaths") ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => Path.GetFullPath(x.Trim())).Select(x => x.EndsWith(Path.DirectorySeparatorChar.ToString()) ? x : x + Path.DirectorySeparatorChar).ToArray();
                bool isUnderBasePath = safePath.StartsWith(normalizedBasePath, StringComparison.OrdinalIgnoreCase);
                bool isWhitelisted = whiteListPaths.Any(p => safePath.StartsWith(p, StringComparison.OrdinalIgnoreCase));
                if (!isUnderBasePath && !isWhitelisted) return StatusCode(StatusCodes.Status403Forbidden, "Acceso denegado");

                string extension = Path.GetExtension(safePath);
                HashSet<string> allowedExtensions = new HashSet<string>((ELog.obtainConfig("WhiteListExtensions") ?? string.Empty).Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()), StringComparer.OrdinalIgnoreCase);
                if (string.IsNullOrWhiteSpace(extension) || !allowedExtensions.Contains(extension)) return StatusCode(StatusCodes.Status403Forbidden, "Tipo de archivo no permitido");

                conn = NetworkConnectionManager.Instance.Connect(@"\\Prtsrvnasapp\PRD", ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS"), makePersistent: true);

                FileInfo fileInfo = new FileInfo(safePath);
                if (!fileInfo.Exists)
                {
                    conn?.Dispose();
                    return NotFound("Archivo no encontrado");
                }

                int downloadBufferSize = 81920;

                NasFileStream fileStream = new NasFileStream(
                    safePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read,
                    downloadBufferSize,
                    FileOptions.Asynchronous | FileOptions.SequentialScan,
                    conn);

                string mimeType = "application/octet-stream";
                if (extension.Equals(".zip", StringComparison.OrdinalIgnoreCase))
                {
                    mimeType = "application/zip";
                }
                else
                {
                    var provider = new FileExtensionContentTypeProvider();
                    if (provider.TryGetContentType(fileInfo.Name, out string contentType))
                    {
                        mimeType = contentType;
                    }
                }

                return File(fileStream, mimeType, fileInfo.Name, enableRangeProcessing: true);
            }
            catch (Exception ex)
            {
                conn?.Dispose();
                LogControl.save("DownloadFile", ex.ToString(), "3");
                return StatusCode(StatusCodes.Status500InternalServerError, "Error al descargar archivo");
            }
        }

        public class NasFileStream : FileStream
        {
            private readonly IDisposable _networkConnection;

            public NasFileStream(string path, FileMode mode, FileAccess access, FileShare share, int bufferSize, FileOptions options, IDisposable networkConnection)
                : base(path, mode, access, share, bufferSize, options)
            {
                _networkConnection = networkConnection;
            }

            protected override void Dispose(bool disposing)
            {
                base.Dispose(disposing);
                if (disposing)
                {
                    _networkConnection?.Dispose();
                }
            }
        }

        /// <summary>
        /// Obtiene el catálogo maestro de nacionalidades.
        /// </summary>
        /// <returns>Retorna la lista de nacionalidades configuradas.</returns>
        [Route("GetNationalityList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<NationalityVM> GetNationalityList()
        {
            return sharedCore.GetNationalityList();
        }

        /// <summary>
        /// Obtiene la lista de códigos de referencia globales utilizados por los catálogos de la plataforma.
        /// </summary>
        /// <returns>Retorna la lista de códigos de referencia.</returns>
        [Route("GetCodesList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<CodesListVM> GetCodesList()
        {
            return sharedCore.GetCodesList();
        }

        /// <summary>
        /// Obtiene el catálogo de géneros o sexos aplicables a las personas registradas.
        /// </summary>
        /// <returns>Retorna la lista de opciones de género.</returns>
        [Route("GetGenderList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<GenderVM> GetGenderList()
        {
            return sharedCore.GetGenderList();
        }

        /// <summary>
        /// Obtiene el catálogo de estados civiles permitidos en el sistema.
        /// </summary>
        /// <returns>Retorna la lista de estados civiles (soltero, casado, etc.).</returns>
        [Route("GetCivilStatusList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<CivilStatusVM> GetCivilStatusList()
        {
            return sharedCore.GetCivilStatusList();
        }

        /// <summary>
        /// Obtiene el catálogo de los tipos de profesiones configuradas en el sistema.
        /// </summary>
        /// <returns>Retorna la lista de profesiones.</returns>
        [Route("GetProfessionList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ProfessionVM> GetProfessionList()
        {
            return sharedCore.GetProfessionList();
        }

        /// <summary>
        /// Obtiene el catálogo de los tipos de teléfonos (Fijo, Móvil, Oficina, etc.).
        /// </summary>
        /// <returns>Retorna la lista de tipos de teléfonos.</returns>
        [Route("GetPhoneTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<PhoneTypeVM> GetPhoneTypeList()
        {
            return sharedCore.GetPhoneTypeList();
        }

        /// <summary>
        /// Obtiene el catálogo de códigos de área o ciudad para marcación telefónica.
        /// </summary>
        /// <returns>Retorna la lista de códigos de ciudad.</returns>
        [Route("GetCityCodeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<CityCodeVM> GetCityCodeList()
        {
            return sharedCore.GetCityCodeList();
        }

        /// <summary>
        /// Obtiene el catálogo de tipos de correos electrónicos (Personal, Trabajo, etc.).
        /// </summary>
        /// <returns>Retorna la lista de tipos de correo electrónico.</returns>
        [Route("GetEmailTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<EmailTypeVM> GetEmailTypeList()
        {
            return sharedCore.GetEmailTypeList();
        }

        /// <summary>
        /// Obtiene el catálogo de tipos de direcciones postales (Domicilio, Legal, etc.).
        /// </summary>
        /// <returns>Retorna la lista de tipos de dirección.</returns>
        [Route("GetDirectionTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<DirectionTypeVM> GetDirectionTypeList()
        {
            return sharedCore.GetDirectionTypeList();
        }

        /// <summary>
        /// Obtiene el catálogo de tipos de vías (Avenida, Calle, Jirón, etc.) para registrar direcciones.
        /// </summary>
        /// <returns>Retorna la lista de tipos de vías.</returns>
        [Route("GetRoadTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<RoadTypeVM> GetRoadTypeList()
        {
            return sharedCore.GetRoadTypeList();
        }

        /// <summary>
        /// Obtiene el catálogo de tipos de ambientes interiores (Dpto, Oficina, Piso, etc.) de una dirección.
        /// </summary>
        /// <returns>Retorna la lista de tipos de interiores.</returns>
        [Route("GetInteriorTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<InteriorTypeVM> GetInteriorTypeList()
        {
            return sharedCore.GetInteriorTypeList();
        }

        /// <summary>
        /// Obtiene la lista de tipos de bloqueos administrativos o financieros.
        /// </summary>
        /// <returns>Retorna el listado de tipos de bloqueos posibles.</returns>
        [Route("GetBlockTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<BlockTypeVM> GetBlockTypeList()
        {
            return sharedCore.GetBlockTypeList();
        }

        /// <summary>
        /// Obtiene los tipos de parámetros especializados de gestión CJHT.
        /// </summary>
        /// <returns>Retorna el listado de tipos CJHT.</returns>
        [Route("GetCJHTTypeList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<CJHTTypeVM> GetCJHTTypeList()
        {
            return sharedCore.GetCJHTTypeList();
        }

        /// <summary>
        /// Obtiene el catálogo internacional de países registrados en el sistema.
        /// </summary>
        /// <returns>Retorna la lista de países.</returns>
        [Route("GetCountryList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<CountryVM> GetCountryList()
        {
            return sharedCore.GetCountryList();
        }

        /// <summary>
        /// Obtiene los tipos de contacto basándose en la estructura enviada en la petición.
        /// </summary>
        /// <param name="data">Estructura con los parámetros de búsqueda del tipo de contacto.</param>
        /// <returns>Retorna los tipos de contacto que coinciden con los criterios.</returns>
        [Route("GetContactTypeList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<ContactTypeVM> GetContactTypeList([FromBody] ContactTypeBM data)
        {
            return sharedCore.GetContactTypeList(data);
        }

        /// <summary>
        /// Obtiene la lista de los tipos de moneda de pago permitidos en función del ramo y producto.
        /// </summary>
        /// <param name="nbranch">Código del ramo asociado.</param>
        /// <param name="nproduct">Código del producto asociado.</param>
        /// <returns>Retorna las monedas (ej. Soles, Dólares) configuradas.</returns>
        [Route("GetCurrencyList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<CurrencyVM> GetCurrencyList([FromQuery] int nbranch = 0, [FromQuery] int nproduct = 0)
        {
            return sharedCore.GetCurrencyList(nbranch, nproduct);
        }

        /// <summary>
        /// Obtiene el catálogo estándar de Clasificación Industrial Internacional Uniforme (CIIU).
        /// </summary>
        /// <returns>Retorna la lista de actividades CIIU.</returns>
        [Route("GetCiiuList")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<CiiuVM> GetCiiuList()
        {
            return sharedCore.GetCiiuList();
        }

        /// <summary>
        /// Ejecuta una validación de formato y estructura para un número telefónico ingresado.
        /// </summary>
        /// <param name="data">Estructura con la información del teléfono a validar.</param>
        /// <returns>Retorna la respuesta de la validación ejecutada.</returns>
        [Route("ValPhone")]
        [HttpPost]
        [SecurityValidationAttribute]
        public ResponseVM ValPhone([FromBody] PhoneBM data)
        {
            return sharedCore.ValPhone(data);
        }

        /// <summary>
        /// Ejecuta una validación de formato y existencia para un código de actividad CIIU.
        /// </summary>
        /// <param name="data">Estructura con la información del CIIU a validar.</param>
        /// <returns>Retorna la respuesta de la validación ejecutada.</returns>
        [Route("ValCiiu")]
        [HttpPost]
        [SecurityValidationAttribute]
        public ResponseVM ValCiiu([FromBody] CiiuBM data)
        {
            return sharedCore.ValCiiu(data);
        }

        /// <summary>
        /// Ejecuta una validación sintáctica y de dominio sobre una dirección de correo electrónico ingresada.
        /// </summary>
        /// <param name="data">Estructura con la información del correo a validar.</param>
        /// <returns>Retorna la respuesta de la validación ejecutada.</returns>
        [Route("ValEmail")]
        [HttpPost]
        [SecurityValidationAttribute]
        public ResponseVM ValEmail([FromBody] EmailBM data)
        {
            return sharedCore.ValEmail(data);
        }

        /// <summary>
        /// Ejecuta una validación de consistencia y formato para una dirección postal ingresada.
        /// </summary>
        /// <param name="data">Estructura con la información de la dirección a validar.</param>
        /// <returns>Retorna la respuesta de la validación ejecutada.</returns>
        [Route("ValStreet")]
        [HttpPost]
        [SecurityValidationAttribute]
        public ResponseVM ValStreet([FromBody] AddressBM data)
        {
            return sharedCore.ValStreet(data);
        }

        /// <summary>
        /// Ejecuta la validación de integridad de los datos de un contacto suministrado.
        /// </summary>
        /// <param name="data">Estructura con la información del contacto a validar.</param>
        /// <returns>Retorna la respuesta de la validación ejecutada.</returns>
        [Route("ValContact")]
        [HttpPost]
        [SecurityValidationAttribute]
        public ResponseVM ValContact([FromBody] ContactBM data)
        {
            return sharedCore.ValContact(data);
        }

        /// <summary>
        /// Obtiene una lista específica de productos cruzando validaciones de código de producto, EPS y Ramo.
        /// </summary>
        /// <param name="productId">Código o ID del producto buscado.</param>
        /// <param name="epsId">Identificador de la EPS vinculada.</param>
        /// <param name="branch">Ramo o línea de negocio de los productos.</param>
        /// <returns>Retorna los productos que cumplen las condiciones.</returns>
        [Route("GetProducts")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ProductVM> GetProducts([FromQuery] string productId, [FromQuery] string epsId = "", [FromQuery] string branch = "")
        {
            return sharedCore.GetProducts(productId, epsId, branch);
        }

        /// <summary>
        /// Obtiene el catálogo de los productos agrupados y filtrados por el ramo correspondiente.
        /// </summary>
        /// <param name="branch">Código del ramo a evaluar.</param>
        /// <returns>Retorna la lista de productos del ramo indicado.</returns>
        [Route("GetListProductsForBranch")]
        [HttpGet]
        [SecurityValidationAttribute]
        public List<ProductVM> GetListProductsForBranch([FromQuery] string branch = "")
        {
            return sharedCore.GetListProductsForBranch(branch);
        }

        /// <summary>
        /// Obtiene de manera dinámica el valor de una variable de configuración global o parámetro del sistema a partir de su clave.
        /// </summary>
        /// <param name="key">Nombre o llave de la configuración solicitada.</param>
        /// <returns>Retorna el valor en texto asociado a la variable.</returns>
        [Route("GetVariables")]
        [HttpGet]
        [SecurityValidationAttribute]
        public string GetVariables([FromQuery] string key)
        {
            string codKey = String.Empty;

            try
            {
                codKey = ELog.obtainConfig(key);
            }
            catch (Exception ex)
            {
                codKey = String.Empty;
                LogControl.save("GetVariables", ex.ToString(), "3");
            }

            return codKey;
        }

        /// <summary>
        /// Obtiene las distintas formas, pasarelas y métodos de pago habilitados para la cotización o transacción.
        /// </summary>
        /// <param name="model">Parámetros y filtros para determinar las formas de pago válidas.</param>
        /// <returns>Retorna la lista y configuración de las pasarelas de pago disponibles.</returns>
        [Route("getFormaPago")]
        [HttpPost]
        //[SecurityValidationAttribute]
        public async Task<PaymentVM> getFormaPago([FromBody] PaymentModel model)
        {
            return await sharedCore.getFormaPago(model);
        }

        /// <summary>
        /// Obtiene la información del perfil asociado a un usuario determinado validando el alcance de su producto.
        /// </summary>
        /// <param name="product">Código del producto.</param>
        /// <param name="usercode">Código de identificación del usuario.</param>
        /// <returns>Retorna el identificador o nombre del perfil del usuario.</returns>
        [Route("GetUserProfile")]
        [HttpGet]
        [SecurityValidationAttribute]
        public string GetUserProfile([FromQuery] int product, [FromQuery] int usercode)
        {
            return sharedCore.GetUserProfile(usercode, product);
        }

        /// <summary>
        /// Obtiene de forma asíncrona la lista de todos los departamentos registrados en la tabla maestra.
        /// </summary>
        /// <returns>Retorna la lista de departamentos.</returns>
        [Route("GetDepartamentos")]
        [HttpGet]
        [SecurityValidationAttribute]
        public async Task<List<DepartmentVM>> GetDepartamentos()
        {
            return await sharedCore.GetDepartamentos();
        }

        /// <summary>
        /// Obtiene la lista de actividades técnicas permitidas cruzando el producto y el segmento especificado.
        /// </summary>
        /// <param name="data">Estructura con los identificadores del producto, segmento y ramo.</param>
        /// <returns>Retorna el listado de las actividades técnicas disponibles.</returns>
        [Route("GetTechnicalTariffList")]
        [HttpPost]
        [SecurityValidationAttribute]
        public async Task<List<TechnicalActivityVM>> GetTechnicalActivityList([FromBody] TechnicalActivityBM data)
        {
            var activityList = sharedCore.GetTechnicalActivityList(data.codProducto);
            var segmento = await new QuotationCORE().getSegmentGraph(data.codSegmento, data.codRamo.ToString());

            return await Task.FromResult(activityList);
        }

        /// <summary>
        /// Obtiene la información técnica o de departamento asociada a un comercializador/broker según el ramo y producto comercializado.
        /// </summary>
        /// <param name="nbranch">Código del ramo evaluado.</param>
        /// <param name="nproduct">Código del producto evaluado.</param>
        /// <returns>Retorna la lista de departamentos asignados al broker.</returns>
        [Route("GetBrokerDepartamento")]
        [HttpPost]
        [SecurityValidationAttribute]
        public List<BrokDepVM> GetBrokerDepartamento([FromQuery] int nbranch, [FromQuery] int nproduct)
        {
            return sharedCore.getBrokerDep(nbranch, nproduct);
        }

        /// <summary>
        /// Realiza la inserción en tablas temporales de los datos de una nota de crédito a ser procesada en el flujo de pago.
        /// </summary>
        /// <returns>Retorna un código de error o éxito según la evaluación de la inserción.</returns>
        [Route("insertNCTemp")] //AVS - PRO - NC
        [HttpPost]
        //[SecurityValidationAttribute]
        public ErrorCode insertNCTemp()
        {
            var objetoStr = Request.Form["objeto"].ToString();
            var data = JsonHelper.Deserialize<EntidadesNCTEMP>(objetoStr);
            return sharedCore.insertNCTemp(data);
        }

        /// <summary>
        /// Lista la información disponible de las notas de crédito que posee a favor un contratante determinado.
        /// </summary>
        /// <param name="P_CONTRATANTE">Documento o código del contratante a evaluar.</param>
        /// <param name="P_REC_NC">Número de recibo asociado a la nota de crédito.</param>
        /// <param name="P_TIPO">Tipo o naturaleza de la nota de crédito.</param>
        /// <param name="P_TIPO_MONEDA">Código de la moneda en la que se emitieron las notas.</param>
        /// <param name="P_PRIMA">Monto de prima para contraste (uso interno).</param>
        /// <returns>Retorna el listado de notas de crédito aplicables.</returns>
        [Route("GetNotaCreditoList")] //AVS - PRO - NC
        [HttpGet]
        //[SecurityValidationAttribute]
        public List<NotaCreditoVM> GetNotaCreditoList([FromQuery] string P_CONTRATANTE, [FromQuery] string P_REC_NC, [FromQuery] int P_TIPO, [FromQuery] int P_TIPO_MONEDA, [FromQuery] double P_PRIMA)
        {
            var total = sharedCore.GetNotaCreditoList(P_CONTRATANTE, P_REC_NC, P_TIPO, P_TIPO_MONEDA);
            return total;
        }

        /// <summary>
        /// Registra y permite la ejecución de un pago mixto combinando el saldo de notas de crédito con un pago parcial a través de la pasarela VISA (Niubiz).
        /// </summary>
        /// <returns>Retorna el estado del registro de pago mixto.</returns>
        [Route("NCParcialVISA")] //AVS - PRO - NC
        [HttpPost]
        [SecurityValidationAttribute]
        public ErrorCode NCParcialVISA()
        {
            var ncStr = Request.Form["NC"].ToString();
            var data = JsonHelper.Deserialize<EntidadParcialVisa>(ncStr);
            return sharedCore.NCParcialVISA(data);
        }

        /// <summary>
        /// Registra y permite la ejecución de un pago mixto combinando el saldo de notas de crédito con un pago parcial a través de la pasarela de PAGOEFECTIVO.
        /// </summary>
        /// <returns>Retorna el estado del registro de pago mixto.</returns>
        [Route("NCParcialPF")] //AVS - PRO - NC
        [HttpPost]
        [SecurityValidationAttribute]
        public ErrorCode NCParcialPF()
        {
            var ncpfStr = Request.Form["NCPF"].ToString();
            var data = JsonHelper.Deserialize<EntidadParcialPF>(ncpfStr);
            return sharedCore.NCParcialPF(data);
        }
    }

    /// <summary>
    /// Atributo de filtro personalizado encargado de gestionar e inyectar dinámicamente las cabeceras CORS en las respuestas HTTP.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public class EnableCorsDinamicoAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var request = context.HttpContext.Request;
            var response = context.HttpContext.Response;

            if (request.Headers.TryGetValue("Origin", out var originValues))
            {
                var origin = originValues.ToString();
                if (!string.IsNullOrEmpty(origin))
                {
                    response.Headers["Access-Control-Allow-Origin"] = origin;
                    response.Headers["Access-Control-Allow-Methods"] = "*";
                    response.Headers["Access-Control-Allow-Headers"] = "*";
                    response.Headers["Access-Control-Allow-Credentials"] = "true";
                }
            }

            await next();
        }
    }
}