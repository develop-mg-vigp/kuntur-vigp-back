using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.PerfilamientoModel.BindingModel;
using WSPlataforma.Entities.PerfilamientoModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.SharedModel.ViewModel;
using WSPlataforma.Entities.WorksModel.BindingModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Scoring, perfilamiento y datos PEP de la cotización VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (allí solo delega en el DA; el controlador
    /// del legado tampoco tenía lógica para estas acciones, salvo InsPerfilamiento, que se trae aquí).
    /// </summary>
    public class VigpScoringCORE
    {
        private readonly VigpScoringDA _scoringDA;
        private readonly VigpGenerateQuotationDA _generateDA;

        public VigpScoringCORE(VigpScoringDA scoringDA, VigpGenerateQuotationDA generateDA)
        {
            _scoringDA = scoringDA;
            _generateDA = generateDA;
        }

        // Scoring y perfilamiento
        public Task<InsertScoringVm> InsertQuoteScoring(int quoteId, int typeClient) => _scoringDA.InsertCalculatedScoring(quoteId, typeClient);
        public GetScoringQualificationVm GetScoringQualification(GetScoringQualificationBM data) => _scoringDA.GetScoringQualification(data);
        public PerfilamientoVM RequestScoring(PerfilamientoBM data) => _scoringDA.RequestScoring(data);

        /// <summary>
        /// Graba las respuestas del perfilamiento y recalcula el scoring (en una transacción).
        /// Recibe el texto del campo "respuestas_perfilamiento" del multipart (PerfilamientoBM en JSON).
        /// </summary>
        /// <remarks>
        /// Origen: QuotationController.InsPerfilamiento del legado (la lógica estaba en el controlador).
        /// SPs (PKG_PD_PROCCES_QUOTATION_VIGP): DELETE_PERFILAMIENTO_ANSWERS (si P_UPDATE_PERFILAMIENTO),
        /// INS_PERFILAMIENTO_ANSWER (por respuesta), UPD_SCORING_PERFILAMIENTO.
        /// <para>
        /// La grabación reutiliza VigpGenerateQuotationDA.InsPerfilamiento (ya portado para GenerateQuotation, misma
        /// transacción y SPs que QuotationDA.InsPerfilamiento del legado) para no duplicar la transacción.
        /// </para>
        /// <para>
        /// Paridad: sin respuestas (P_PERFILAMIENTO_ITEMS vacío) no graba nada y responde P_COD_ERR 0. Cualquier
        /// excepción (campo ausente, JSON inválido, lista nula) responde P_COD_ERR 1 con ex.ToString() en P_SMESSAGE.
        /// Ojo: vigp-front (quotation-data-pep) envía "P_UPDETE_PERFILAMIENTO" (con typo), así que
        /// P_UPDATE_PERFILAMIENTO llega false y no se borran las respuestas previas; igual que en el legado.
        /// </para>
        /// </remarks>
        public PerfilamientoVM InsPerfilamiento(string respuestasPerfilamiento)
        {
            var response = new PerfilamientoVM();

            try
            {
                // Como JsonConvert.DeserializeObject(null) del legado: si el campo no vino, se lanza (y se responde error).
                if (respuestasPerfilamiento == null)
                {
                    throw new ArgumentNullException("value");
                }

                var perfilamiento_list = JsonHelper.Deserialize<PerfilamientoBM>(respuestasPerfilamiento);
                if (perfilamiento_list.P_PERFILAMIENTO_ITEMS.Count > 0)
                {
                    response = _generateDA.InsPerfilamiento(perfilamiento_list);
                }
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("InsPerfilamiento", ex.ToString(), "3");
            }

            return response;
        }

        // Declaración PEP
        public ResponseVIGPVM InsUpdDatosPEPVIGP(DatosPEPVIGPBM data) => _scoringDA.InsUpdDatosPEPVIGP(data);
        public SelDatosPepVM SelDatosPEPVIGP(SelDatosPepBM data) => _scoringDA.SelDatosPEPVIGP(data);
        public List<RelationPepVM> GetRelationsPep(RelationPepBM request) => _scoringDA.GetRelationsPep(request);

        // Familiares, parientes y trabajos del PEP
        public List<FamOfPepVM> GetDatosPepFam(SelDatosPepFamBM data) => _scoringDA.GetDatosPepFam(data);
        public ErrorCodeWorks PostFamily(List<FamilyPep> dataArray) => _scoringDA.PostFamily(dataArray);
        public List<RelativesOfPepVM> GetDatosPepRelatives(SelDatosPepRelativesBM data) => _scoringDA.GetDatosPepRelatives(data);
        public ErrorCodeWorks PostRelative(List<RelativePep> dataArray) => _scoringDA.PostRelative(dataArray);
        public List<WorkVM> GetDatosWork(SelDatosPepBM data) => _scoringDA.GetDatosWork(data);
        public ErrorCodeWorks PostWorks(List<Work> dataArray) => _scoringDA.PostWorks(dataArray);
    }
}
