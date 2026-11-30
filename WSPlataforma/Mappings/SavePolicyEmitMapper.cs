
using WSPlataforma.Entities.PolicyModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;

namespace WSPlataforma.Mappings
{
    public class SavePolicyEmitMapper
    {
        private SavePolicyEmit _source;
        public SavePolicyEmitMapper(SavePolicyEmit source)
        {
            this._source = source;

        }

        public ProcesaTramaBM Map()
        {
            var mapperResult = new ProcesaTramaBM();
            mapperResult.coltimre = this._source.P_SCOLTIMRE;
            mapperResult.fechafin_aseg = this._source.P_DEXPIRDAT_ASE;
            mapperResult.fechafin_poliza = this._source.P_DEXPIRDAT;
            mapperResult.fechaini_aseg = this._source.P_DSTARTDATE_ASE;
            mapperResult.fechaini_poliza = this._source.P_DSTARTDATE;
            mapperResult.idfrecuencia_pago = this._source.P_NPAYFREQ.ToString();
            mapperResult.idpayment = (int)this._source.P_NIDPAYMENT;
            mapperResult.idproc = this._source.P_NID_PROC;
            mapperResult.namount = (double)this._source.P_NAMOUNT;
            mapperResult.namo_afec = (double)this._source.P_NAMO_AFEC;
            mapperResult.mov_anul = "0";
            mapperResult.nbranch = this._source.P_NBRANCH.ToString();
            mapperResult.nde = (double)this._source.P_NDE;
            mapperResult.niva = (double)this._source.P_NIVA;
            mapperResult.nproducto = this._source.P_NPRODUCT.ToString();
            mapperResult.nrocotizacion = this._source.P_NID_COTIZACION.ToString();
            mapperResult.policy = this._source.P_NPOLICY;
            mapperResult.p_sflag_fac_ant = this._source.P_SFLAG_FAC_ANT.ToString();
            mapperResult.typeTransact = "14";
            mapperResult.usercode = this._source.P_NUSERCODE.ToString();
            return mapperResult;
        }
    }
}