using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs). Firma electrónica VIGP
     * (Api/QuotationManager/InsFirmaElectronicaVIGP) y su proveedor externo (TOC / davicloud).
     * Mismo namespace que el legado. No renombrar propiedades:
     *  - FirmaElectronicaVIGPBM / FirmaElectronicaVIGPVM son el contrato con vigp-front.
     *  - Los *VIGPBM en minúsculas son el JSON que espera el proveedor de firma (nombres exactos).
     *  - Los *VIGPVM en minúsculas son el JSON que responde el proveedor.
     */

    // ---------------------------------------------------------------- Contrato con el front

    /// <summary>Request de InsFirmaElectronicaVIGP (vigp-front: quotation-definitive, firmaElectronica).</summary>
    public class FirmaElectronicaVIGPBM
    {
        /// <summary>Número de cotización (el front lo envía como número; se acepta número o texto).</summary>
        public string P_NID_COT { get; set; }
        /// <summary>1 si la cotización se deriva al jefe (checkbox "derivar a jefe"); se pasa a SP_SEL_INTERMED_VIGP.</summary>
        public int P_IS_BOSS { get; set; }
    }

    /// <summary>Respuesta de InsFirmaElectronicaVIGP: P_NCODE 0 = enviado a firmar; 1 = error con el detalle en P_SMESSAGE.</summary>
    public class FirmaElectronicaVIGPVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    // ---------------------------------------------------------------- Datos internos (BD / NAS)

    /// <summary>Firmantes de la cotización (PKG_PD_PROCCES_QUOTATION_VIGP.SP_SEL_INTERMED_VIGP).</summary>
    public class DatosFirmanteVIGPVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public List<DatosFirmanteVIGP> C_TABLE { get; set; }
        public class DatosFirmanteVIGP
        {
            /// <summary>M = asesor, S = supervisor, C = contratante, A = asegurado.</summary>
            public string FIRMATIPO { get; set; }
            public string TIPODOCUMENTO { get; set; }
            public string NUMERODOCUMENTO { get; set; }
            public string NOMBRES { get; set; }
            public string APELLIDOS { get; set; }
            public string CORREO { get; set; }
            public string CELULAR { get; set; }
            public string DIRECCION { get; set; }
            public string SEXO { get; set; }
            public string NACIONALIDAD { get; set; }
            public string DEPARTAMENTO { get; set; }
            public string PROVINCIA { get; set; }
            public string DISTRITO { get; set; }
        }
    }

    /// <summary>Documento "file del cliente" leído del NAS para registrarlo en el proveedor de firma.</summary>
    public class FileConVIGPVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public FileConVIGP P_FILE { get; set; }
        public class FileConVIGP
        {
            public string DOCUMENTOTIPO { get; set; }
            public string DOCUMENTOCREADORFIRMACORREO { get; set; }
            public string DOCUMENTODESCRIPCION { get; set; }
            public string DOCUMENTONOMBRE { get; set; }
            public string DOCUMENTONUMCOTIZACION { get; set; }
            public string DOCUMENTOPRODUCTO { get; set; }
            public string DOCUMENTOCONTENT { get; set; }
        }
    }

    /// <summary>Request de PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_DOCUMENTO_TOC_VIGP (estado del documento en el proveedor).</summary>
    public class UpdateDocumentoTocBM
    {
        public int P_NID_COTIZACION { get; set; }
        public string P_NIDDOCUMENTO_TOC { get; set; }
        /// <summary>1 = registrado, 2 = en proceso de firma, 4 = error.</summary>
        public int? P_NSTATE_DOC_TOC { get; set; }
        /// <summary>
        /// 1: aumenta el contador de intentos de cambio de firma || 0: no aumenta.
        /// Ojo: el legado no lo envía al SP (manda P_NSTATE_DOC_TOC en su lugar); ver VigpSignatureDA.UpdateDocumentoTocStatus.
        /// </summary>
        public int P_NADD_INTENTO { get; set; }
    }

    // ---------------------------------------------------------------- Proveedor de firma: requests (FIRMA ELECTRÓNICA - VIGP - 08/07/2024)

    /// <summary>Body de registra_firmante.</summary>
    public class RegistroFirmanteVIGPBM
    {
        public string nacionalidad { get; set; }
        public string tipodocumento { get; set; }
        public string numerodocumento { get; set; }
        public string nombre { get; set; }
        public string apellidos { get; set; }
        public string correo { get; set; }
        public string celular { get; set; }
        public string direccion { get; set; }
        public string genero { get; set; }
        public string departamento { get; set; }
        public string provincia { get; set; }
        public string distrito { get; set; }
    }

    /// <summary>Body de registra_documento_comercializacion (documentocontent = PDF en base64).</summary>
    public class RegistroDocumentoVIGPBM
    {
        public string documentotipo { get; set; }
        public string documentocreadorfirmacorreo { get; set; }
        public string documentodescripcion { get; set; }
        public string documentonombre { get; set; }
        public string documentonumcotizacion { get; set; }
        public string documentoproducto { get; set; }
        public string documentocontent { get; set; }
    }

    /// <summary>Body de proceso_firma_comercializacion cuando hay asegurado (4 firmantes: M, S, A, C).</summary>
    public class IniciarProcesoFirmaVIGPBM
    {
        public string iddocumento { get; set; }
        public Firmantes firmantes { get; set; }
        public class Firmantes
        {
            public Firmante firmante1 { get; set; }
            public Firmante firmante2 { get; set; }
            public Firmante firmante3 { get; set; }
            public Firmante firmante4 { get; set; }
            public class Firmante
            {
                public string idfirmante { get; set; }
                public string tipofirma { get; set; }
                public string firmatipo { get; set; }
            }
        }
    }

    /// <summary>Body de proceso_firma_comercializacion sin asegurado (3 firmantes: M, S, C).</summary>
    public class IniciarProcesoFirmaAltVIGPBM
    {
        public string iddocumento { get; set; }
        public Firmantes firmantes { get; set; }
        public class Firmantes
        {
            public Firmante firmante1 { get; set; }
            public Firmante firmante2 { get; set; }
            public Firmante firmante3 { get; set; }
            public class Firmante
            {
                public string idfirmante { get; set; }
                public string tipofirma { get; set; }
                public string firmatipo { get; set; }
            }
        }
    }

    // ---------------------------------------------------------------- Proveedor de firma: respuestas

    public class VerificarConectividadVIGPVM
    {
        public Boolean error { get; set; }
        public string message { get; set; }
        public string timestamp { get; set; }
    }

    public class GenerarTokenVIGPVM
    {
        public Boolean error { get; set; }
        public string message { get; set; }
        public string timestamp { get; set; }
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public string token_type { get; set; }
        public string scope { get; set; }
    }

    public class RegistroFirmanteVIGPVM
    {
        public Boolean error { get; set; }
        public string message { get; set; }
        public string idfirmante { get; set; }
        public string timestamp { get; set; }
    }

    public class RegistroDocumentoVIGPVM
    {
        public Boolean error { get; set; }
        public string message { get; set; }
        public string iddocumento { get; set; }
        public string timestamp { get; set; }
    }

    public class IniciarProcesoFirmaVIGPVM
    {
        public Boolean error { get; set; }
        public string message { get; set; }
        public string iddocumento { get; set; }
        public string timestamp { get; set; }
    }
}
