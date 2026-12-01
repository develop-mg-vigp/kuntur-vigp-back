namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs).
     * Score calculado (servicio externo CalculateScoreVIGP) y calificación del score (SCORINGPKG).
     * Es contrato del front: no renombrar propiedades (GetScoringQualificationVm usa minúsculas).
     */

    public class ScoringData
    {
        public double nScore { get; set; }
        public string sQualification { get; set; }
    }

    /// <summary>Respuesta de Scoring (GET). Es también el formato que devuelve el servicio externo.</summary>
    public class InsertScoringVm
    {
        public ScoringData Data { get; set; }
        public bool IsSuccess { get; set; } = true;
        public int Code { get; set; }
        public string Message { get; set; }
    }

    public class GetScoringQualificationVm
    {
        public string data { get; set; }
        public bool isSuccess { get; set; } = true;
        public int code { get; set; }
        public string message { get; set; }
    }

    public class GetScoringQualificationBM
    {
        public int P_NID_COTIZACION { get; set; }
        public string P_NTYPE_CLIENT { get; set; }
        public decimal P_NSCORE { get; set; }
    }
}
