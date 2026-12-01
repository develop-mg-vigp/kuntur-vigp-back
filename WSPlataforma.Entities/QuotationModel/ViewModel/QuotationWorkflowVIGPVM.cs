using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs, clases QuotationGetActionsVIGPVM,
     * QuotationValidateActionVIGPVM, UpdateSignatureTypeBM/VM y ListoParaEmitirBM/VM).
     * En el legado los BM de firma y "listo para emitir" viven en el namespace ViewModel; se conserva.
     * Es contrato del front: no renombrar propiedades.
     */

    /// <summary>Acciones disponibles de la cotización (PKG_PD_FSM_VIGP.SP_PD_GET_ACTIONS_VIGP).</summary>
    public class QuotationGetActionsVIGPVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public List<ActionsVIGP> C_TABLE { get; set; }

        public class ActionsVIGP
        {
            public string ACTION_CODE { get; set; }
            public string ACTION_LABEL { get; set; }
            public string HANDLER_NAME { get; set; }
            public Int32 TO_NSTATE { get; set; }
            public string TO_STATE_NAME { get; set; }
        }
    }

    /// <summary>Resultado de validar una acción (PKG_PD_FSM_VIGP.SP_PD_VALIDATE_ACTION_VIGP).</summary>
    public class QuotationValidateActionVIGPVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public Int32 P_TO_NSTATE { get; set; }
    }

    /// <summary>Tipo de firma de la cotización (UpdateSignatureType): 1 = manuscrita, 2 = electrónica.</summary>
    public class UpdateSignatureTypeBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public Int32 P_NSIGNATURE_TYPE { get; set; }
    }

    public class UpdateSignatureTypeVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_MESSAGE { get; set; }
    }

    /// <summary>Validación "listo para emitir" (ValidarListoParaEmitir).</summary>
    public class ListoParaEmitirBM
    {
        public int P_NID_COTIZACION { get; set; }
        /// <summary>No se envía al SP: el legado manda siempre NULL en p_nusercode.</summary>
        public int? P_NUSERCODE { get; set; }
    }

    public class ListoParaEmitirVM
    {
        public int P_NCODE { get; set; }
        /// <summary>true si el SP marcó la cotización como lista para emitir (estado 34).</summary>
        public bool RESULTADO { get; set; }
        public string P_SMESSAGE { get; set; }
    }
}
