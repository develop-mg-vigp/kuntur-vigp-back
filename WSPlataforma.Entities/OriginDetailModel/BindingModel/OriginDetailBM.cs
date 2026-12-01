using System;

// Paridad: en el legado el namespace es WSPlataforma.Entities.OriginDetailModel (sin .BindingModel) aunque el archivo está en BindingModel.
namespace WSPlataforma.Entities.OriginDetailModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend (WSPlataforma.Entities/OriginDetailModel/BindingModel/OriginDetailBM.cs).
     * Detalle de origen de fondos de la cotización: cabecera (pensiones y cuentas) y detalle (% por origen).
     * Se usa como entrada y como salida (GetOriginDetailCab/Det). Es contrato del front: no renombrar propiedades.
     */
    public class OriginDetailBM
    {
        // CABECERA
        public int P_NID_COTIZACION { get; set; }
        public Nullable<Int32> P_NPRIVATE_PENSION_SYSTEM { get; set; }
        //public string P_NCUSPP { get; set; }
        public string P_NSAVING_FINANCIAL_INSTITUTION1 { get; set; }
        public string P_SACCOUNT_NUMBER1 { get; set; }
        public string P_NSAVING_FINANCIAL_INSTITUTION2 { get; set; }
        public string P_SACCOUNT_NUMBER2 { get; set; }
        public string P_NSAVING_FINANCIAL_INSTITUTION3 { get; set; }
        public string P_SACCOUNT_NUMBER3 { get; set; }
        public string P_NSAVING_FINANCIAL_INSTITUTION4 { get; set; }
        public string P_SACCOUNT_NUMBER4 { get; set; }
        public string P_SCOMMENT { get; set; }

        // DETALLE
        public Nullable<Double> P_NBUSINESS_INCOME { get; set; }
        public Nullable<Decimal> P_NREMUNERATIONS { get; set; }
        public Nullable<Decimal> P_NGRATIFICATIONS { get; set; }
        public Nullable<Decimal> P_NBUSINESS_DIVIDENS { get; set; }
        public Nullable<Decimal> P_NSALE_SECURITIES { get; set; }
        public Nullable<Decimal> P_NCANCELED_BANK_CERTIFICATES { get; set; }
        public Nullable<Decimal> P_NLOAN { get; set; }
        public Nullable<Decimal> P_NINCOME_PERSONAL_FEES { get; set; }
        public Nullable<Decimal> P_NCOMPENSATION_SERVICE_TIME { get; set; }
        public Nullable<Decimal> P_NLABOR_PROFITS { get; set; }
        public Nullable<Decimal> P_NSALES_ESTATES { get; set; }
        public Nullable<Decimal> P_NINHERITANCE { get; set; }
        public Nullable<Decimal> P_NCANCELLATION_TERM_DEPOSITS { get; set; }
        public Nullable<Decimal> P_NOTHERS { get; set; }
    }
}
