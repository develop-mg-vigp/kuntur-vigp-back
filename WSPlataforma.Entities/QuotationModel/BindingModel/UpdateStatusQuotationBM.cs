using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class UpdateStatusQuotationBM
    {
        public string NroCotizacion { get; set; }
        public DateTime FechaAprobacion { get; set; }
        public string UsuarioAprobador { get; set; }
        public string Estado { get; set; }
        public string Comentario { get; set; }


        public decimal PrimaNeta { get; set; }
        public decimal TasaNeta { get; set; }

        public List<TasaNetaItem> TasasPorCategoriaList { get; set; }
        public List<PrimaNetaItem> PrimaPorCategoriaList { get; set; }
        public string TipoProceso { get; set; }
        public string FechaRetroactividad { get; set; }
        public List<RemuneracionMaximaItem> RemMaxPorCategoriaList { get; set; }
        public decimal RemMaxExcedente { get; set; }
        public int EdadMaxExcedente { get; set; }
        public string TipoTasa { get; set; }
        public double? Comision { get; set; }
        public List<TasaNetaHastaTopeItem> TasasPorCategoriaListHastaTope { get; set; }
        public List<TasaNetaExcesoTopeItem> TasasPorCategoriaListExcesoTope { get; set; }
        public List<PrimaNetaHastaTopeItem> PrimaPorCategoriaListHastaTope { get; set; }
        public List<PrimaNetaExcesoTopeItem> PrimaPorCategoriaListExcesoTope { get; set; }
        public List<RemuneracionHastaTopeItem> RemPorCategoriaListHastaTope { get; set; }
        public List<RemuneracionexcesoTopeItem> RemPorCategoriaListExcesoTope { get; set; }

        //GCAA 17112023        
        public string opcion { get; set; }

        // INICIO GCAA 17112023 - OPCION 1
        #region OPCION 1
        public List<RecargosRangoEdadItem> recargosRangoEdad { get; set; }
        public List<RecargosRangoEdadHastaTopeRemuneracioneItem> recargosRangoEdadHastaTopeRemuneraciones { get; set; }
        public List<RecargosRangoEdadExcesoTopeRemuneracioneItem> recargosRangoEdadExcesoTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasRangoEdadItem> tasasPlanillasPrimasRangoEdad { get; set; }
        public List<TasasPlanillasPrimasRangoEdadHastaTopeRemuneracioneItem> tasasPlanillasPrimasRangoEdadHastaTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasRangoEdadExcesoTopeRemuneracioneItem> tasasPlanillasPrimasRangoEdadExcesoTopeRemuneraciones { get; set; }
        #endregion

        #region OPCION 2
        public List<RecargosCategoriaTrabajadorItem> recargosCategoriaTrabajador { get; set; }
        public List<RecargosCategoriaEdadHastaTopeRemuneracioneItem> recargosCategoriaEdadHastaTopeRemuneraciones { get; set; }
        public List<RecargosCategoriaEdadExcesoTopeRemuneracioneItem> recargosCategoriaEdadExcesoTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasCategoriaTrabajadorItem> tasasPlanillasPrimasCategoriaTrabajador { get; set; }
        public List<TasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneracioneItem> tasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneracioneItem> tasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneraciones { get; set; }

        #endregion

        #region OPCION 3
        public List<RecargosRangoEdadCategoriaTrabajadorItem> recargosRangoEdadCategoriaTrabajador { get; set; }
        public List<RecargosRangosEdadCodigoCategoriaHastaTopeRemuneracioneItem> recargosRangosEdadCodigoCategoriaHastaTopeRemuneraciones { get; set; }
        public List<RecargosRangosEdadCodigoCategoriaExcesoTopeRemuneracioneItem> recargosRangosEdadCodigoCategoriaExcesoTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasRangoEdadCodigoCategoriaItem> tasasPlanillasPrimasRangoEdadCodigoCategoria { get; set; }
        public List<TasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneracioneItem> tasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneraciones { get; set; }
        public List<TasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneracioneItem> tasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneraciones { get; set; }

        #endregion

        // FIN GCAA 17112023


    }

    public class TasaNetaItem
    {
        public string CodigoCategoria { get; set; }
        public decimal TasaNeta { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }

    }
    public class PrimaNetaItem
    {
        public string CodigoCategoria { get; set; }
        public decimal PrimaNeta { get; set; }
    }
    public class RemuneracionMaximaItem
    {
        public string CodigoCategoria { get; set; }
        public decimal RemuneracionMaxima { get; set; }
    }

    /*Solicitado devmente*/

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

    public class RecargosRangoEdadItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double Valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }

    }
    public class RecargosRangoEdadHastaTopeRemuneracioneItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }
    public class RecargosRangoEdadExcesoTopeRemuneracioneItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }
    public class TasasPlanillasPrimasRangoEdadItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }
    public class TasasPlanillasPrimasRangoEdadHastaTopeRemuneracioneItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }
    public class TasasPlanillasPrimasRangoEdadExcesoTopeRemuneracioneItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }
    #endregion

    #region OPCION 2
    public class RecargosCategoriaTrabajadorItem
    {
        public string codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class RecargosCategoriaEdadHastaTopeRemuneracioneItem
    {
        public string codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class RecargosCategoriaEdadExcesoTopeRemuneracioneItem
    {
        public string codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasCategoriaTrabajadorItem
    {
        public string codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasCategoriaTrabajadorHastaTopeRemuneracioneItem
    {
        public string codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasCategoriaTrabajadorExcesoTopeRemuneracioneItem
    {
        public string codigoCategoria { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    #endregion

    #region OPCION 3


    public class RecargosRangosEdadCodigoCategoriaHastaTopeRemuneracioneItem
    {
        public int codigoCategoria { get; set; }
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public int valor { get; set; }
    }
    public class RecargosRangoEdadCategoriaTrabajadorItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public string codigoCategoria { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }



    public class RecargosRangosEdadCodigoCategoriaExcesoTopeRemuneracioneItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public string codigoCategoria { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasRangoEdadCodigoCategoriaItem
    {
        public int codigoCategoria { get; set; }
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }


    public class TasasPlanillasPrimasCodigoCategoriaHastaTopeRemuneracioneItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public string codigoCategoria { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }

    public class TasasPlanillasPrimasCodigoCategoriaExcesoTopeRemuneracioneItem
    {
        public string rango_edad { get; set; }
        public string descripcion { get; set; }
        public string codigoCategoria { get; set; }
        public double valor { get; set; }
        public List<CoberturasTasasComercialeItem> coberturasTasasComerciales { get; set; }
    }



    #endregion

    public class CoberturasTasasComercialeItem
    {
        public int idCobertura { get; set; }
        public double tasaComercial { get; set; }
    }


    // FIN GCAA 17112023


    /*Solicitado devmente * */
    public class CoberturaItemRequest
    {
        public int CodigoPlan { get; set; }
        public string NombrePlan { get; set; }
        public int NroOrden { get; set; }
        public int CodigoCobertura { get; set; }
        public string NombreCobertura { get; set; }
        public decimal? SumaAsegurada { get; set; }
        public decimal? TopeSumaAsegurada { get; set; }
        public decimal? TopeMinimoEdad { get; set; }
        public decimal? TopeMaximoEdad { get; set; }
        public decimal? TopeMaximoEdadPermanencia { get; set; }
    }

    public class coverUpdateRequest
    {
        public int ncotizacion { get; set; }
        public int ncobertura { get; set; }
        public double ntasa { get; set; }
        public int ncategoria { get; set; }
        public int nmain { get; set; }
        public string sdescripcion { get; set; }
        public string sorigen { get; set; }
        public string srango { get; set; }
        public string nopcion { get; set; }
        public string nplan { get; set; }
        public string json { get; set; }
    }

}