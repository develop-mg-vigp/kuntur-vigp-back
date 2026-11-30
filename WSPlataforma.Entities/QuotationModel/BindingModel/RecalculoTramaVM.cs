using System;
using System.Collections.Generic;
using WSPlataforma.Entities.Graphql;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class RecalculoTramaVM
    {
        public string codUsuario { get; set; }
        public string codProducto { get; set; }
        public string codProceso { get; set; }
        public string codProcesoOld { get; set; }
        public double premium { get; set; }
        public double igv { get; set; }
        public double premiumTotal { get; set; }
        public double asegPremium { get; set; }
        public double asegIgv { get; set; }
        public double asegPremiumTotal { get; set; }
        public double premiumAnu { get; set; }
        public string flag { get; set; }
        public string type_mov { get; set; }
        public bool? mina { get; set; }
        public Int64 CantidadTrabajadores { get; set; }
        public double montoPlanilla { get; set; }
        public string codAplicacion { get; set; }
        public string TipoFacturacion { get; set; }
        public string tipoCotizacion { get; set; }
        public string flagTrama { get; set; }
        public string flagTramaOrigen { get; set; }
        public int flagTasa { get; set; }
        public int flagPrima { get; set; }
        public double igvPD { get; set; }
        public DatosPoliza datosPoliza { get; set; }
        public DatosContractor datosContratante { get; set; }
        public DatosContractor datosAsegurado { get; set; }
        public DatosBeneficiary datosBeneficiario { get; set; }
        public List<DatosBeneficiary> beneficiariesListBD { get; set; }
        public List<DatosBenefactors> datosBeneficiarios { get; set; }
        public List<DatosDPS> datosDPS { get; set; }
        public List<coberturaPropuesta> lcoberturas { get; set; } = new List<coberturaPropuesta>();
        public List<QuotationDetBM> QuotationDet { get; set; }//cotizacion
        public List<QuotizacionComBM> QuotationCom { get; set; }//cotizacion
        public double premium_pro { get; set; }
        public double igv_pro { get; set; }
        public double premiumTotal_pro { get; set; }
        public double asegPremium_pro { get; set; }
        public double asegIgv_pro { get; set; }
        public double asegPremiumTotal_pro { get; set; }
    }

    public class DatosContractor
    {
        public string codContratante { get; set; } // sclient
        public string desContratante { get; set; } // Legal name
        public string desCodDocumento { get; set; } // Descripción de tipo de documento
        public string codDocumento { get; set; } // Tipo de documento
        public string documento { get; set; }
        public string nombre { get; set; } // En caso de ruc es razon social
        public string apePaterno { get; set; } // solo si es persona natural
        public string apeMaterno { get; set; } // solo si es persona natural
        public string fechaNacimiento { get; set; } // en caso de ruc es fecha de creacion sino fecha actual
        public string nacionalidad { get; set; } // en caso sea null es Perú  
        public string email { get; set; }
        public string sexo { get; set; }
        public string desTelefono { get; set; } // AGF 12052023 Beneficiarios VCF
        public string telefono { get; set; } // AGF 12052023 Beneficiarios VCF
        public string ascon { get; set; } // DAGC - VIDA INVERSIÓN
        public string sstreet { get; set; }
        public int department { get; set; }
        public int district { get; set; }
        public int province { get; set; }
    }
    // add desgravamnet

    public class DatosBeneficiary
    {
        public string codContratante { get; set; } // sclient
        public string desContratante { get; set; } // Legal name
        public string desCodDocumento { get; set; } // Descripción de tipo de documento
        public string codDocumento { get; set; } // Tipo de documento
        public string documento { get; set; }
        public string nombre { get; set; } // En caso de ruc es razon social
        public string apePaterno { get; set; } // solo si es persona natural
        public string apeMaterno { get; set; } // solo si es persona natural
        public string fechaNacimiento { get; set; } // en caso de ruc es fecha de creacion sino fecha actual
        public string nacionalidad { get; set; } // en caso sea null es Perú  
        public string email { get; set; }
        public string sexo { get; set; }
        public string desTelefono { get; set; } // AGF 12052023 Beneficiarios VCF
        public string telefono { get; set; } // AGF 12052023 Beneficiarios VCF
        public string rol { get; set; } // DAGC - VIDA INVERSIÓN
        public string ascon { get; set; } // DAGC - VIDA INVERSIÓN
        public string sstreet { get; set; }
        public int department { get; set; }
        public int district { get; set; }
        public int province { get; set; }
        public string desCodDocumentoBeneficiary { get; set; } // Descripción de tipo de documento
        public string codDocumentoBeneficiary { get; set; } // Tipo de documento
        public string porcentaParticipacion { get; set; }
        public string nrelation { get; set; }

    }
    public class DatosBenefactors
    {
        public string codDocumento { get; set; }
        public string documento { get; set; }
        public string nombre { get; set; }
        public string apePaterno { get; set; }
        public string apeMaterno { get; set; }
        public string fechaNacimiento { get; set; }
        public string nacionalidad { get; set; }
        public string relacion { get; set; }
        public string porcentaParticipacion { get; set; }
        public string telefono { get; set; }
        public string email { get; set; }
        public string sexo { get; set; }

    }

    public class coberturaPropuesta
    {
        public string codCobertura { get; set; }
        public double sumaPropuesta { get; set; } // acá envian lo propuesto
        public string descripcion { get; set; }
        public double suma_asegurada { get; set; }
        public double capital { get; set; }
        public double capital_max { get; set; }
        public double capital_min { get; set; }
        //public double capital_prop { get; set; }
        public double capital_aut { get; set; }
        public string cobertura_pri { get; set; }
        public string cobertura_adi { get; set; }
        public int ncover { get; set; }
        public CoverageValue entryAge { get; set; }
        public CoverageValue stayAge { get; set; }
        public int hours { get; set; }
        public double capitalCovered { get; set; }
        public double limit { get; set; }
        public int nfactor { get; set; }
        public int nerror { get; set; }
        public string smessage { get; set; }
        public List<ItemGeneric> items { get; set; }
        //AVS - RENTAS
        public string id_cover { get; set; }
        public string sdes_cover { get; set; }
        public double pension_base { get; set; }
        public double pension_max { get; set; }
        public double pension_min { get; set; }
        public double pension_prop { get; set; }
        public double porcen_base { get; set; }
        public double porcen_max { get; set; }
        public double porcen_min { get; set; }
        public double porcen_prop { get; set; }
        public int lackPeriod { get; set; }
        public double deductible { get; set; }
        public double copayment { get; set; }
        public double maxAccumulation { get; set; }
        public string comment { get; set; }
        public int hist { get; set; }
        //////////////////////////////////////////////
    }

    public class DatosPoliza
    {
        public string tipoDocumento { get; set; }
        public string numDocumento { get; set; }
        public string codTipoNegocio { get; set; }
        public string codTipoProducto { get; set; } // codigo de tipo de producto
        public string codTipoPerfil { get; set; } // tipo de perfil
        public string codTipoModalidad { get; set; } // codigo de tipo de modalidad
        public string codTipoPlan { get; set; } // codigo de tipo de plan
        public string codTipoRenovacion { get; set; } // codigo de tipo de plan
        public string codTipoFrecuenciaPago { get; set; } // codigo de tipo de plan
        public string InicioVigPoliza { get; set; } // codigo de tipo de 
        public string FinVigPoliza { get; set; } // codigo de tipo de plan
        public string InicioVigAsegurado { get; set; } // codigo de tipo de plan
        public string FinVigAsegurado { get; set; } // codigo de tipo de plan
        public string CodActividadRealizar { get; set; } // codigo de tipo de plan
        public string CodCiiu { get; set; } // codigo de tipo de plan
        public string codTipoFacturacion { get; set; } // codigo de tipo de plan
        public string codMon { get; set; } // codigo de tipo de plan
        public string desTipoPlan { get; set; }  // codigo de tipo de plan
        public string typeTransac { get; set; }
        public string type_employee { get; set; }
        public bool poliza_matriz { get; set; }
        public int branch { get; set; }
        public int nid_cotizacion { get; set; }
        public string trxCode { get; set; }
        public double commissionBroker { get; set; }
        //nuevos valores tarifario
        public int temporalidad { get; set; }
        public int codAlcance { get; set; }
        public int tipoUbigeo { get; set; }
        public string codUbigeo { get; set; }
        // valores desgravament
        public string codClienteEndosatario { get; set; }
        public Int64 nroCredito { get; set; } // Cambio tipo variable
        public int nroCuotas { get; set; }
        public string fechaOtorgamiento { get; set; }
        public double capitalCredito { get; set; }
        public string tipoRenovacionPoliza { get; set; }
        public string renewalType { get; set; }
        public string creditType { get; set; }
        public string occupation { get; set; }
        public string renewalFrequency { get; set; }
        public string economicActivity { get; set; }
        public string id_tarifario { get; set; }
        public string version_tarifario { get; set; }
        public string name_tarifario { get; set; }
        public string id_cotizacion { get; set; }
        public string proceso_anterior { get; set; }
        public bool? modoEditar { get; set; }
        public string edminingreso { get; set; }
        public string edmaxingreso { get; set; }
        public string edminpermanencia { get; set; }
        public string edmaxpermamencia { get; set; }
        public double sobrevivencia { get; set; }
        public string fechaProrrateo { get; set; }
        public double tasa_seguro { get; set; }
        public double tasa_ahorro { get; set; }
        public double cumulo_asegurado { get; set; }
        public double prima_minima_tar { get; set; }
        public string activity { get; set; }
        public string idTariff { get; set; }
        public string versionTariff { get; set; }

    }

    public class DatosDPS
    {
        public string question { get; set; }
        public string type { get; set; }
        public string value { get; set; }
        public string questionFather { get; set; }
        public AnswerDetailInput detail { get; set; }
        public List<DatosDPS> items { get; set; }
    }

    public class AnswerDetailInput
    {
        public string type { get; set; }
        public string value { get; set; }
    }
}