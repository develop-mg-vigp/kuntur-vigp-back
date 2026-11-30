using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Util;

namespace WSPlataforma.Model.Request
{
    public class UpdateStatusQuotationRequest
    {
        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "El número de cotización tiene que ser diferente de 0.")]
        public string NroCotizacion { get; set; }

        [JsonConverter(typeof(EmptyStringToNullDateConverter))]
        public DateTime? FechaAprobacion { get; set; }

        [Required]
        public string FechaAprobacionStr { get; set; }
        [Required]
        public string UsuarioAprobador { get; set; }
        [Required]
        public string Estado { get; set; }
        public string Comentario { get; set; }
        [Required]
        public decimal PrimaNeta { get; set; }
        [Required]
        public decimal TasaNeta { get; set; }

        //GCAA 17112023        
        public string opcion { get; set; }

        public List<TasaNetaItem> TasasPorCategoriaList { get; set; }
        public List<PrimaNetaItem> PrimaPorCategoriaList { get; set; }
        public List<CoberturaItemRequest> Coberturas { get; set; }
        [Required]
        public string TipoProceso { get; set; }
        public string FechaRetroactividad { get; set; }
        public List<RemuneracionMaximaItem> RemMaxPorCategoriaList { get; set; }
        public decimal RemMaxExcedente { get; set; }
        public int EdadMaxExcedente { get; set; }
        public string TipoTasa { get; set; }
        public string sort { get; set; }
        public double? Comision { get; set; }
        public List<TasaNetaHastaTopeItem> TasasPorCategoriaListHastaTope { get; set; }
        public List<TasaNetaExcesoTopeItem> TasasPorCategoriaListExcesoTope { get; set; }
        public List<PrimaNetaHastaTopeItem> PrimaPorCategoriaListHastaTope { get; set; }
        public List<PrimaNetaExcesoTopeItem> PrimaPorCategoriaListExcesoTope { get; set; }
        public List<RemuneracionHastaTopeItem> RemPorCategoriaListHastaTope { get; set; }
        public List<RemuneracionexcesoTopeItem> RemPorCategoriaListExcesoTope { get; set; }

        // INICIO GCAA 17112023 - OPCION 1
        #region OPCION 1
        public List<RecargosRangoEdad> recargosRangoEdad { get; set; }
        public List<RecargosRangoEdadHastaTopeRemuneracione> recargosRangoEdadHastaTopeRemuneraciones { get; set; }
        public List<RecargosRangoEdadExcesoTopeRemuneracione> recargosRangoEdadExcesoTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasRangoEdad> tasasPlanillasPrimasRangoEdad { get; set; }
        public List<TasasPlanillasPrimasRangoEdadHastaTopeRemuneracione> tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones> tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones { get; set; }

        #endregion

        #region OPCION 2        
        public List<RecargosCategoriaTrabajador> recargosCategoriaTrabajador { get; set; }
        public List<RecargosCategoriaEdadHastaTopeRemuneracione> recargosCategoriaEdadHastaTopeRemuneraciones { get; set; }
        public List<RecargosCategoriaEdadExcesoTopeRemuneracione> recargosCategoriaEdadExcesoTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasCategoriaTrabajador> tasasPlanillasPrimasCategoriaTrabajador { get; set; }
        public List<TasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneracione> tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneracione> tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones { get; set; }

        #endregion

        #region OPCION 3        
        public List<RecargosRangoEdadCategoriaTrabajador> recargosRangoEdadCategoriaTrabajador { get; set; }
        public List<RecargosRangosEdadCodigoCategoriaHastaTopeRemuneracione> recargosRangosEdadCodigoCategoriaHastaTopeRemuneraciones { get; set; }
        public List<RecargosRangosEdadCodigoCategoriaExcesoTopeRemuneracione> recargosRangosEdadCodigoCategoriaExcesoTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasRangoEdadCodigoCategoria> tasasPlanillasPrimasRangoEdadCodigoCategoria { get; set; }
        public List<TasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneracione> tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneracione> tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones { get; set; }

        #endregion

        // FIN GCAA 17112023

        public string userCode { get; set; }
        public string NidProc { get; set; }

    }

    #region OPCION 4
    public class TasaNetaHastaTopeItem
    {
        public string CodigoCategoria { get; set; }
        public decimal TasaNeta { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }
    public class TasaNetaExcesoTopeItem
    {
        public string CodigoCategoria { get; set; }
        public decimal TasaNeta { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }
    public class PrimaNetaHastaTopeItem
    {
        public string CodigoCategoria { get; set; }
        public decimal PrimaNeta { get; set; }
    }
    public class PrimaNetaExcesoTopeItem
    {
        public string CodigoCategoria { get; set; }
        public decimal PrimaNeta { get; set; }
    }
    public class RemuneracionHastaTopeItem
    {
        public string CodigoCategoria { get; set; }
        public decimal Remuneracion { get; set; }
    }
    public class RemuneracionexcesoTopeItem
    {
        public string CodigoCategoria { get; set; }
        public decimal Remuneracion { get; set; }
    }
    #endregion
    // INICIO GCAA 17112023
    #region OPCION 1
    public class TasasPlanillasPrimasRangoEdad
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasRangoEdadHastaTopeRemuneracione
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }


    public class TasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }





    public class RecargosRangoEdadHastaTopeRemuneracione
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }

    public class RecargosRangoEdadExcesoTopeRemuneracione
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }

    public class RecargosRangoEdad
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }



    #endregion

    #region OPCION 2
    public class TasasPlanillasPrimasCategoriaTrabajador
    {
        public int codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneracione
    {
        public int codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneracione
    {
        public int codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class RecargosCategoriaTrabajador
    {
        public int codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }

    public class RecargosCategoriaEdadHastaTopeRemuneracione
    {
        public int codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }

    public class RecargosCategoriaEdadExcesoTopeRemuneracione
    {
        public int codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }


    #endregion

    #region OPCION 3
    public class TasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneracione
    {
        public int codigoCategoria { get; set; }
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneracione
    {
        public int codigoCategoria { get; set; }
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasRangoEdadCodigoCategoria
    {
        public int codigoCategoria { get; set; }
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class RecargosRangosEdadCodigoCategoriaHastaTopeRemuneracione
    {
        public int codigoCategoria { get; set; }
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }

    public class RecargosRangosEdadCodigoCategoriaExcesoTopeRemuneracione
    {
        public int codigoCategoria { get; set; }
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }


    public class RecargosRangoEdadCategoriaTrabajador
    {
        public int codigoCategoria { get; set; }
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public dynamic valor { get; set; }
    }



    #endregion

    // FIN GCAA 17112023

    /*Solicitado devmente * */

    public class requestUpdate
    {
        public string id { get; set; }
        public bool success { get; set; }
    }

    public class ListaCoberturasContasasComerciale
    {
        public int CodigoCobertura { get; set; }
        public double TasaComercial { get; set; }
    }
}