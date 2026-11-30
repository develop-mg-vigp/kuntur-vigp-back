using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using WSPlataforma.Entities.CobranzasModel;
using WSPlataforma.Entities.PolicyModel.BindingModel;
using WSPlataforma.Entities.PrintPolicyModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel;

namespace WSPlataforma.Util.PrintPolicyUtility
{
    public class PrintPolicyService
    {

        private ResponsePrintVM CreateDocument(string pathNameFileTemplateTemp, string pathNameFileTemplate, string pathTempPDF, string pathNameFilePDF,
                                    dynamic NCOD_CONDICIONADO, dynamic STRANSAC, GenericObservableCollection data)
        {
            //bool flag = true;

            var response = new ResponsePrintVM();
            try
            {
                if (File.Exists(pathNameFileTemplateTemp))
                {
                    try
                    {
                        File.Delete(pathNameFileTemplateTemp);
                    }
                    catch (Exception ex)
                    {
                        LogControl.save("CreateDocument", ex.ToString(), "3");
                    }
                }

                File.Copy(pathNameFileTemplate, pathNameFileTemplateTemp);

                //PrintEnum.Condicionado ncod_condicionado = PrintGenerateUtil.validateDocumetType(NCOD_CONDICIONADO);
                using (var factory = NGS.Templater.Configuration.Factory.Open(pathNameFileTemplateTemp))
                {
                    if (new int[] { (int)PrintEnum.Condicionado.SOLICITUD, (int)PrintEnum.Condicionado.SOLICITUD_LEY,
                                    (int)PrintEnum.Condicionado.SOLICITUD_COMPLETO, (int)PrintEnum.Condicionado.SOLICITUD_ESPECIAL,
                                    (int)PrintEnum.Condicionado.COVID_SOLICITUD, (int)PrintEnum.Condicionado.COVID_SOLICITUD_N,
                                    (int)PrintEnum.Condicionado.SOLICITUD_SCTR, (int)PrintEnum.Condicionado.SOLICITUD_SCTR_SIN_SUELDO,
                                    /*(int)PrintEnum.Condicionado.SOLICITUD_VG, (int)PrintEnum.Condicionado.SOLICITUD_CERTIFICADO_AP,*/
                                    (int)PrintEnum.Condicionado.SOLICITUD_AP, (int)PrintEnum.Condicionado.SOLICITUD_VILP }.Contains((int)NCOD_CONDICIONADO))
                    {
                        if (new int[] { (int)PrintEnum.Condicionado.SOLICITUD_LEY }.Contains((int)NCOD_CONDICIONADO))
                        {
                            factory.Templater.Resize(new[] { "has_covers" }, 0);
                        }
                        else
                        {
                            factory.Templater.Replace("has_covers", null);
                        }

                        if (new int[] { (int)PrintEnum.Condicionado.SOLICITUD_AP }.Contains((int)NCOD_CONDICIONADO))
                        {
                            if (data.requestCollection[0].NTYPE_POLICY == 1)
                            {
                                factory.Templater.Resize(new[] { "has_grupal" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_grupal", null);
                            }

                            if (data.requestCollection[0].NTYPE_POLICY == 2)
                            {
                                factory.Templater.Resize(new[] { "has_individual" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_individual", null);
                            }

                            if (data.requestCollection[0].TYPDOC_TIT == 1)
                            {
                                factory.Templater.Resize(new[] { "has_juridico" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_juridico", null);
                            }

                            if (data.requestCollection[0].TYPDOC_TIT == 2)
                            {
                                factory.Templater.Resize(new[] { "has_natural" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_natural", null);
                            }
                        }
                        #region comentado
                        //if (new int[] { (int)PrintEnum.Condicionado.SOLICITUD_VG, (int)PrintEnum.Condicionado.SOLICITUD_CERTIFICADO_AP }.Contains((int)NCOD_CONDICIONADO))
                        //{
                        //    if (string.IsNullOrEmpty(data.requestCollection[0].certificateVM.SCLIENAME_BEN1))
                        //    {
                        //        factory.Templater.Resize(new[] { "has_benefit_ase" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_benefit_ase", null);
                        //    }

                        //    if (data.requestCollection[0].benefitList.Count == 0)
                        //    {
                        //        data.requestCollection[0].STEXT_BENEFITS = "NO APLICA";
                        //        factory.Templater.Resize(new[] { "has_benefit" }, 0);
                        //    }
                        //    else
                        //    {
                        //        data.requestCollection[0].STEXT_BENEFITS = string.Empty;
                        //        factory.Templater.Replace("has_benefit", null);
                        //    }

                        //    if (string.IsNullOrEmpty(data.requestCollection[0].certificateVM.SNAME_COMER))
                        //    {
                        //        factory.Templater.Resize(new[] { "has_comer" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_comer", null);
                        //    }

                        //    if (string.IsNullOrEmpty(data.requestCollection[0].certificateVM.SNAME_BROKER))
                        //    {
                        //        factory.Templater.Resize(new[] { "has_corre" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_corre", null);
                        //    }

                        //    if (string.IsNullOrEmpty(data.requestCollection[0].certificateVM.NCOMMI_PROMO))
                        //    {
                        //        factory.Templater.Resize(new[] { "has_promo" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_promo", null);
                        //    }

                        //    if (string.IsNullOrEmpty(data.requestCollection[0].certificateVM.SNAME_COMER) &&
                        //        string.IsNullOrEmpty(data.requestCollection[0].certificateVM.SNAME_BROKER) &&
                        //        string.IsNullOrEmpty(data.requestCollection[0].certificateVM.NCOMMI_PROMO))
                        //    {
                        //        factory.Templater.Resize(new[] { "has_comision" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_comision", null);
                        //    }

                        //    if (data.requestCollection[0].NTYPE_POLICY == 1)
                        //    {
                        //        factory.Templater.Resize(new[] { "has_grupal" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_grupal", null);
                        //    }

                        //    if (data.requestCollection[0].NTYPE_POLICY == 2)
                        //    {
                        //        factory.Templater.Resize(new[] { "has_individual" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_individual", null);
                        //    }

                        //    if (data.requestCollection[0].TYPDOC_TIT == 1)
                        //    {
                        //        factory.Templater.Resize(new[] { "has_juridico" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_juridico", null);
                        //    }

                        //    if (data.requestCollection[0].TYPDOC_TIT == 2)
                        //    {
                        //        factory.Templater.Resize(new[] { "has_natural" }, 0);
                        //    }
                        //    else
                        //    {
                        //        factory.Templater.Replace("has_natural", null);
                        //    }
                        //}
                        #endregion



                        factory.Process(data.requestCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES, (int)PrintEnum.Condicionado.COVID_CON_PARTICULAR,
                                         (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_SCTR, (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_AP,
                                         (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VG, (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VILP }.Contains((int)NCOD_CONDICIONADO))
                    {
                        //Solo AP
                        if (new int[] { (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_AP, (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VG,
                                        (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VILP }.Contains((int)NCOD_CONDICIONADO))
                        {
                            if (data.particularConditionsCollection[0].coverList7.Count == 0)
                            {
                                data.particularConditionsCollection[0].SLIMITE_AGREG = "NO APLICA";
                                factory.Templater.Resize(new[] { "has_limit" }, 0);
                            }
                            else
                            {
                                data.particularConditionsCollection[0].SLIMITE_AGREG = string.Empty;
                                factory.Templater.Replace("has_limit", null);
                            }

                            if (data.particularConditionsCollection[0].benefitList.Count == 0)
                            {
                                factory.Templater.Resize(new[] { "has_benefit" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_benefit", null);
                            }

                            if (data.particularConditionsCollection[0].NTYPE_POLICY == 1)
                            {
                                factory.Templater.Resize(new[] { "has_grupal" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_grupal", null);
                            }

                            if (data.particularConditionsCollection[0].NTYPE_POLICY == 2)
                            {
                                factory.Templater.Resize(new[] { "has_individual" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_individual", null);
                            }

                            if (data.particularConditionsCollection[0].TYPDOC_TIT == 1)
                            {
                                factory.Templater.Resize(new[] { "has_juridico" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_juridico", null);
                            }

                            if (data.particularConditionsCollection[0].TYPDOC_TIT == 2)
                            {
                                factory.Templater.Resize(new[] { "has_natural" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_natural", null);
                            }

                            if (data.particularConditionsCollection[0].benefitList.Count == 0)
                            {
                                data.particularConditionsCollection[0].STEXT_BENEFITS = "NO APLICA";
                            }
                            else
                            {
                                data.particularConditionsCollection[0].STEXT_BENEFITS = string.Empty;
                            }
                        }

                        if (new int[] { (int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VG }.Contains((int)NCOD_CONDICIONADO))
                        {
                            if (string.IsNullOrEmpty(data.particularConditionsCollection[0].SNAME_COMER))
                            {
                                factory.Templater.Resize(new[] { "HAS_COMER" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("HAS_COMER", null);
                            }

                            if (string.IsNullOrEmpty(data.particularConditionsCollection[0].SNAME_BROKER))
                            {
                                factory.Templater.Resize(new[] { "HAS_CORRE" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("HAS_CORRE", null);
                            }

                            if (string.IsNullOrEmpty(data.particularConditionsCollection[0].NCOMMI_PROMO))
                            {
                                factory.Templater.Resize(new[] { "HAS_PROMO" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("HAS_PROMO", null);
                            }

                            if (string.IsNullOrEmpty(data.particularConditionsCollection[0].SNAME_COMER) &&
                                string.IsNullOrEmpty(data.particularConditionsCollection[0].SNAME_BROKER) &&
                                string.IsNullOrEmpty(data.particularConditionsCollection[0].NCOMMI_PROMO))
                            {
                                factory.Templater.Resize(new[] { "HAS_COMISION" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("HAS_COMISION", null);
                            }

                            if (data.particularConditionsCollection[0].NTYPE_POLICY == 1)
                            {
                                factory.Templater.Resize(new[] { "has_grupal" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_grupal", null);
                            }

                            if (data.particularConditionsCollection[0].NTYPE_POLICY == 2)
                            {
                                factory.Templater.Resize(new[] { "has_individual" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_individual", null);
                            }

                            if (data.particularConditionsCollection[0].TYPDOC_TIT == 1)
                            {
                                factory.Templater.Resize(new[] { "has_juridico" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_juridico", null);
                            }

                            if (data.particularConditionsCollection[0].TYPDOC_TIT == 2)
                            {
                                factory.Templater.Resize(new[] { "has_natural" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_natural", null);
                            }
                        }

                        factory.Process(data.particularConditionsCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.CONDICIONES_GENERALES, (int)PrintEnum.Condicionado.COVID_CON_GENERAL,
                                         (int)PrintEnum.Condicionado.CONDICIONES_GENERALES_SCTR, (int)PrintEnum.Condicionado.CONDICIONES_GENERALES_AP,
                                         (int)PrintEnum.Condicionado.CONDICIONES_GENERALES_VG, (int)PrintEnum.Condicionado.CONDICIONES_GENERALES_VILP }.Contains((int)NCOD_CONDICIONADO))
                    {
                        if (new int[] { (int)PrintEnum.Condicionado.CONDICIONES_GENERALES_AP, (int)PrintEnum.Condicionado.CONDICIONES_GENERALES_VG }.Contains((int)NCOD_CONDICIONADO))
                        {
                            if (data.generalConditionsCollection[0].NTYPE_POLICY == 1)
                            {
                                factory.Templater.Resize(new[] { "has_grupal" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_grupal", null);
                            }

                            if (data.generalConditionsCollection[0].NTYPE_POLICY == 2)
                            {
                                factory.Templater.Resize(new[] { "has_individual" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_individual", null);
                            }

                            if (data.generalConditionsCollection[0].TYPDOC_TIT == 1)
                            {
                                factory.Templater.Resize(new[] { "has_juridico" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_juridico", null);
                            }

                            if (data.generalConditionsCollection[0].TYPDOC_TIT == 2)
                            {
                                factory.Templater.Resize(new[] { "has_natural" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_natural", null);
                            }
                        }

                        factory.Process(data.generalConditionsCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.POLIZA_ELECTRONICA }.Contains((int)NCOD_CONDICIONADO))
                        factory.Process(data.electronicPolicyCollection);
                    else if (new int[] { (int)PrintEnum.Condicionado.CLAUSULAS_ADICIONALES, (int)PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_BASICO,
                                         (int)PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_COMPLETO, (int)PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_ESPECIAL,
                                         (int)PrintEnum.Condicionado.COVID_CON_ESPECIAL, (int)PrintEnum.Condicionado.CONDICIONES_ESPECIALES_AP,
                                         (int)PrintEnum.Condicionado.CONDICIONES_ESPECIALES_VG }.Contains((int)NCOD_CONDICIONADO))
                    {

                        foreach (var item in data.coverComplementAdCollection[0].CONDITION_COVER)
                        {
                            if (item.SFLAG == "0")
                            {
                                factory.Templater.Resize(new[] { item.SNAMEVARIABLE }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace(item.SNAMEVARIABLE, null);
                                factory.Templater.Replace(item.SNAMEVARIABLE + "_NMAXAGE", item.NMAXAGE);
                            }
                        }

                        if (new int[] { (int)PrintEnum.Condicionado.CONDICIONES_ESPECIALES_AP, (int)PrintEnum.Condicionado.CONDICIONES_ESPECIALES_VG }.Contains((int)NCOD_CONDICIONADO))
                        {
                            if (data.coverComplementAdCollection[0].NTYPE_POLICY == 1)
                            {
                                factory.Templater.Resize(new[] { "has_grupal" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_grupal", null);
                            }

                            if (data.coverComplementAdCollection[0].NTYPE_POLICY == 2)
                            {
                                factory.Templater.Resize(new[] { "has_individual" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_individual", null);
                            }

                            if (data.coverComplementAdCollection[0].TYPDOC_TIT == 1)
                            {
                                factory.Templater.Resize(new[] { "has_juridico" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_juridico", null);
                            }

                            if (data.coverComplementAdCollection[0].TYPDOC_TIT == 2)
                            {
                                factory.Templater.Resize(new[] { "has_natural" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_natural", null);
                            }


                            if (data.coverComplementAdCollection[0].coverList2.Where(x => Convert.ToInt32(x.NCOVER) == 1041 || Convert.ToInt32(x.NCOVER) == 1076).ToList().Count() == 0)
                            {
                                factory.Templater.Resize(new[] { "has_gastos" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_gastos", null);
                            }
                        }

                        factory.Process(data.coverComplementAdCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.RESUMEN, (int)PrintEnum.Condicionado.RESUMEN_BASICO,
                                         (int)PrintEnum.Condicionado.RESUMEN_COMPLETO, (int)PrintEnum.Condicionado.RESUMEN_ESPECIAL,
                                         (int)PrintEnum.Condicionado.COVID_RESUMEN, (int)PrintEnum.Condicionado.RESUMEN_SCTR,
                                         (int)PrintEnum.Condicionado.RESUMEN_AP, (int)PrintEnum.Condicionado.RESUMEN_VG,
                                         (int)PrintEnum.Condicionado.RESUMEN_VILP }.Contains((int)NCOD_CONDICIONADO))
                    {
                        foreach (var item in data.summaryCollection[0].CONDITION_COVER)
                        {
                            if (item.SFLAG == "0")
                            {
                                factory.Templater.Resize(new[] { item.SNAMEVARIABLE }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace(item.SNAMEVARIABLE, null);
                            }
                        }

                        if (new int[] { (int)PrintEnum.Condicionado.RESUMEN_AP, (int)PrintEnum.Condicionado.RESUMEN_VG }.Contains((int)NCOD_CONDICIONADO))
                        {
                            if (data.summaryCollection[0].NTYPE_POLICY == 1)
                            {
                                factory.Templater.Resize(new[] { "has_grupal" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_grupal", null);
                            }

                            if (data.summaryCollection[0].NTYPE_POLICY == 2)
                            {
                                factory.Templater.Resize(new[] { "has_individual" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_individual", null);
                            }

                            if (data.summaryCollection[0].TYPDOC_TIT == 1)
                            {
                                factory.Templater.Resize(new[] { "has_juridico" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_juridico", null);
                            }

                            if (data.summaryCollection[0].TYPDOC_TIT == 2)
                            {
                                factory.Templater.Resize(new[] { "has_natural" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_natural", null);
                            }
                        }

                        factory.Process(data.summaryCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.CONSTANCIA_ASEGURADO, (int)PrintEnum.Condicionado.CONSTANCIA_ASEGURADO_AP,
                                     (int)PrintEnum.Condicionado.CONSTANCIA_ASEGURADO_VG }.Contains((int)NCOD_CONDICIONADO))
                    {
                        factory.Process(data.insuredProofCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.CONSTANCIA_PROVISIONAL_VL, (int)PrintEnum.Condicionado.CONSTANCIA_PROVISIONAL_SCTR }.Contains((int)NCOD_CONDICIONADO))
                    {
                        factory.Process(data.provisionalRecordCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.CERTIFICADO, (int)PrintEnum.Condicionado.CERTIFICADO_BASICO,
                                         (int)PrintEnum.Condicionado.CERTIFICADO_COMPLETO, (int)PrintEnum.Condicionado.CERTIFICADO_ESPECIAL,
                                         (int)PrintEnum.Condicionado.COVID_CERTIFICADO, (int)PrintEnum.Condicionado.CERTIFICADO_SCTR,
                                         (int)PrintEnum.Condicionado.CERTIFICADO_AP, (int)PrintEnum.Condicionado.CERTIFICADO_VG,
                                        (int)PrintEnum.Condicionado.SOLICITUD_CERTIFICADO_AP, (int)PrintEnum.Condicionado.SOLICITUD_VG }.Contains((int)NCOD_CONDICIONADO))
                    {

                        if (new int[] { (int)PrintEnum.Condicionado.CERTIFICADO, (int)PrintEnum.Condicionado.CERTIFICADO_BASICO,
                                       (int)PrintEnum.Condicionado.CERTIFICADO_COMPLETO, (int)PrintEnum.Condicionado.CERTIFICADO_ESPECIAL }.Contains((int)NCOD_CONDICIONADO))
                        {
                            int countCoverActive = data.certificateCollection[0].CONDITION_COVER.Count(c => c.SFLAG == "1");
                            if (countCoverActive == 0)
                            {
                                factory.Templater.Resize(new[] { "has_covers" }, 0);
                                factory.Templater.Resize(new[] { "has_covers" + "_t1" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_covers", null);
                                factory.Templater.Replace("has_covers" + "_t1", null);
                            }
                            foreach (var item in data.certificateCollection[0].CONDITION_COVER)
                            {
                                if (item.SFLAG == "0")
                                {
                                    factory.Templater.Resize(new[] { item.SNAMEVARIABLE }, 0);
                                    factory.Templater.Resize(new[] { item.SNAMEVARIABLE + "_T1" }, 0);
                                }
                                else
                                {
                                    factory.Templater.Replace(item.SNAMEVARIABLE, null);
                                    factory.Templater.Replace(item.SNAMEVARIABLE + "_T1", null);
                                    factory.Templater.Replace(item.SNAMEVARIABLE + "_NMAXAGE", item.NMAXAGE);
                                }
                            }
                        }

                        //Solo AP
                        if (new int[] { (int)PrintEnum.Condicionado.CERTIFICADO_AP, (int)PrintEnum.Condicionado.CERTIFICADO_VG,
                            (int)PrintEnum.Condicionado.SOLICITUD_CERTIFICADO_AP, (int)PrintEnum.Condicionado.SOLICITUD_VG }.Contains((int)NCOD_CONDICIONADO))
                        {
                            if (data.certificateCollection[0].benefitList.Count == 0)
                            {
                                data.certificateCollection[0].STEXT_BENEFITS = "NO APLICA";
                                factory.Templater.Resize(new[] { "has_benefit" }, 0);
                            }
                            else
                            {
                                data.certificateCollection[0].STEXT_BENEFITS = string.Empty;
                                factory.Templater.Replace("has_benefit", null);
                            }

                            if (data.certificateCollection[0].NTYPE_POLICY == 1)
                            {
                                factory.Templater.Resize(new[] { "has_grupal" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_grupal", null);
                            }

                            if (data.certificateCollection[0].NTYPE_POLICY == 2)
                            {
                                factory.Templater.Resize(new[] { "has_individual" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_individual", null);
                            }

                            if (string.IsNullOrEmpty(data.certificateCollection[0].SCLIENAME_BEN1))
                            {
                                factory.Templater.Resize(new[] { "has_benefit_ase" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_benefit_ase", null);
                            }

                            if (string.IsNullOrEmpty(data.certificateCollection[0].SNAME_COMER))
                            {
                                factory.Templater.Resize(new[] { "has_comer" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_comer", null);
                            }

                            if (string.IsNullOrEmpty(data.certificateCollection[0].SNAME_BROKER))
                            {
                                factory.Templater.Resize(new[] { "has_corre" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_corre", null);
                            }

                            if (string.IsNullOrEmpty(data.certificateCollection[0].NCOMMI_PROMO))
                            {
                                factory.Templater.Resize(new[] { "has_promo" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_promo", null);
                            }

                            if (string.IsNullOrEmpty(data.certificateCollection[0].SNAME_COMER) &&
                                string.IsNullOrEmpty(data.certificateCollection[0].SNAME_BROKER) &&
                                string.IsNullOrEmpty(data.certificateCollection[0].NCOMMI_PROMO))
                            {
                                factory.Templater.Resize(new[] { "has_comision" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_comision", null);
                            }

                            if (data.certificateCollection[0].TYPDOC_TIT == 1)
                            {
                                factory.Templater.Resize(new[] { "has_juridico" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_juridico", null);
                            }

                            if (data.certificateCollection[0].TYPDOC_TIT == 2)
                            {
                                factory.Templater.Resize(new[] { "has_natural" }, 0);
                            }
                            else
                            {
                                factory.Templater.Replace("has_natural", null);
                            }
                        }

                        factory.Process(data.certificateCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.ENDORSEMENT, (int)PrintEnum.Condicionado.CONSTANCIA_INCLUSION_AP,
                                     (int)PrintEnum.Condicionado.CONSTANCIA_INCLUSION_VIAJES_AP, (int)PrintEnum.Condicionado.CONSTANCIA_DECLARACION_AP,
                                     (int)PrintEnum.Condicionado.CONSTANCIA_MODIFICACION_AP, (int)PrintEnum.Condicionado.CONSTANCIA_EXCLUSION_AP,
                                     (int)PrintEnum.Condicionado.CONSTANCIA_ANULACION_AP, (int)PrintEnum.Condicionado.CONSTANCIA_EXCLUSION_VG,
                                     (int)PrintEnum.Condicionado.CONSTANCIA_INCLUSION_VG, (int)PrintEnum.Condicionado.CONSTANCIA_DECLARACION_VG,
                                     (int)PrintEnum.Condicionado.CONSTANCIA_ANULACION_VG, (int)PrintEnum.Condicionado.CONSTANCIA_MODIFICACION_VG }.Contains((int)NCOD_CONDICIONADO))
                    {
                        //Solo AP
                        if (new int[] { (int)PrintEnum.Condicionado.CONSTANCIA_INCLUSION_AP, (int)PrintEnum.Condicionado.CONSTANCIA_INCLUSION_VIAJES_AP,
                                        (int)PrintEnum.Condicionado.CONSTANCIA_DECLARACION_AP }.Contains((int)NCOD_CONDICIONADO))
                        {
                            foreach (var item in data.endorsementCollection[0].particularConditionsVM.premiumListCo)
                            {
                                if (item.FLAG == "1")
                                {
                                    factory.Templater.Resize(new[] { "GP1" }, 0);
                                    factory.Templater.Resize(new[] { "GP2" }, 0);
                                    factory.Templater.Replace("IN", null);

                                }
                                else
                                {
                                    factory.Templater.Resize(new[] { "IN" }, 0);
                                    factory.Templater.Replace("GP1", null);
                                    factory.Templater.Replace("GP2", null);
                                }
                            }
                        }

                        if (data.endorsementCollection[0].NTYPE_POLICY == 1)
                        {
                            factory.Templater.Resize(new[] { "has_grupal" }, 0);
                        }
                        else
                        {
                            factory.Templater.Replace("has_grupal", null);
                        }

                        if (data.endorsementCollection[0].NTYPE_POLICY == 2)
                        {
                            factory.Templater.Resize(new[] { "has_individual" }, 0);
                        }
                        else
                        {
                            factory.Templater.Replace("has_individual", null);
                        }

                        factory.Process(data.endorsementCollection);
                    }

                    else if (new int[] { (int)PrintEnum.Condicionado.EECC }.Contains((int)NCOD_CONDICIONADO))
                        factory.Process(data.accountStatusCollection);
                    else if (new int[] { (int)PrintEnum.Condicionado.EXCLUSION_VL }.Contains((int)NCOD_CONDICIONADO))
                        factory.Process(data.requestCollection);
                    else if (new int[] { (int)PrintEnum.Condicionado.CONSTANCIA_ANULACION_AP }.Contains((int)NCOD_CONDICIONADO))
                    { //ACPER
                        if (data.cancellationCollection[0].FLAG == 1)
                        {
                            factory.Templater.Resize(new[] { "p1" }, 0);
                            factory.Templater.Replace("p2", null);
                        }
                        else
                        {
                            factory.Templater.Resize(new[] { "p2" }, 0);
                            factory.Templater.Replace("p1", null);
                        }
                        factory.Process(data.cancellationCollection);
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.COBERTURA_EXCEDENTE }.Contains((int)NCOD_CONDICIONADO))
                    {
                        if (!String.IsNullOrEmpty(Convert.ToString(data.coverComplementAdCollection[0].NAGEMAXPERM)))
                        {
                            factory.Process(data.coverComplementAdCollection);
                        }
                        //else
                        //{
                        //    return true;
                        //}

                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.ENDOSO }.Contains((int)NCOD_CONDICIONADO))
                    {
                        if (data.endorsementCollection[0].requestVM.insuredList.Count() > 0)
                        {
                            factory.Process(data.endorsementCollection);
                        }
                        //else
                        //{
                        //    return true;
                        //}
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.ENDOSO_POLIZA }.Contains((int)NCOD_CONDICIONADO))
                    {
                        if (data.endorsementCollection[0].requestVM.insuredList.Count() > 0)
                        {
                            factory.Process(data.endorsementCollection);
                        }
                        //else
                        //{
                        //    return true;
                        //}
                    }
                    else if (new int[] { (int)PrintEnum.Condicionado.ENDOSO_MODIFIC_REM }.Contains((int)NCOD_CONDICIONADO))
                    {
                        if (data.endorsementCollection[0].requestVM.insuredList.Count() > 0)
                        {
                            factory.Process(data.endorsementCollection);
                        }
                        //else
                        //{
                        //    return true;
                        //}
                    }
                }

                //PrintGenerateUtil.removeAdvertising(pathNameFileTemplateTemp);

                //PrintGenerateUtil.convertWordToPdf(pathTempPDF, pathNameFileTemplateTemp, pathNameFilePDF);


                PrintGenerateUtil.RemoveAdvertisingNuevo(pathNameFileTemplateTemp);

                PrintGenerateUtil.convertWordToPdf2VDP(pathTempPDF, pathNameFileTemplateTemp, pathNameFilePDF);


                try
                {
                    File.Delete(pathNameFileTemplateTemp);
                }
                catch (Exception ex)
                {
                    LogControl.save("CreateDocument", ex.ToString(), "3");
                }

                response.NCODE = 0;
                response.SMESSAGE = "Se realizó de forma correcta el PDF";
            }
            catch (Exception ex)
            {
                response.NCODE = 1;
                response.SMESSAGE = "- CONDICIONADO: " + NCOD_CONDICIONADO + " - ERROR: " + ex.Message;
                LogControl.save("CreateDocument", $"- CONDICIONADO: {NCOD_CONDICIONADO} - ERROR: \n{ex.ToString()}", "3");
            }

            return response;
        }
        public ResponseAccountStatusVM generateDocument(ParamsGenerateAccountStatus param, PrintPathsVM path, GenericView genericView)
        {
            ResponseAccountStatusVM response = new ResponseAccountStatusVM();
            response.message = "Creado exitosamente";
            response.responseCode = 0;
            try
            {
                //validate which temporary directory isn't created, otherwise make sure it will there
                if (!Directory.Exists(path.SRUTA_TEMP))
                    Directory.CreateDirectory(path.SRUTA_TEMP);

                response.responseCode = 0;

                string formatDate = DateTime.Now.Day + "" + DateTime.Now.Month + "" + DateTime.Now.Year + "_" + DateTime.Now.Hour + "" + DateTime.Now.Minute + "" + DateTime.Now.Second;
                string pathNameFileTemplate = path.SRUTA_TEMPLATE + path.SNAME_TEMPLATE + ".docx";

                string pathTempPDF = "";
                string pathNameFileTemplateTemp = "";
                string pathNameFilePDF = "";

                //PrintEnum.Condicionado ncod_condicionado = PrintGenerateUtil.validateDocumetType(param.documentCode);

                if (new int[] { (int)PrintEnum.Condicionado.EECC }.Contains(param.documentCode))
                {
                    pathNameFileTemplateTemp = path.SRUTA_TEMP + path.SNAME_TEMPLATE + "_" + genericView.baseAccountStatusVM.DOCUMENTO + ".docx";
                    pathTempPDF = path.SRUTA_DESTINO + genericView.baseAccountStatusVM.DOCUMENTO + "\\";
                }

                pathNameFilePDF = pathTempPDF + path.SNAME_TEMPLATE + ".pdf";

                GenericObservableCollection genericObservableCollection = new GenericObservableCollection();
                if (new int[] { (int)PrintEnum.Condicionado.EECC }.Contains(param.documentCode))
                {
                    genericObservableCollection.accountStatusCollection = new ObservableCollection<BaseGenerateAccountStatusVM>();
                    genericObservableCollection.accountStatusCollection.Add(genericView.baseAccountStatusVM);
                }

                var responseDocument = CreateDocument(pathNameFileTemplateTemp, pathNameFileTemplate, pathTempPDF, pathNameFilePDF, param.documentCode, null, genericObservableCollection);

                response.responseCode = responseDocument.NCODE;
                response.message = responseDocument.SMESSAGE;
                response.path = response.responseCode == 0 ? pathNameFilePDF : null;

            }
            catch (Exception ex)
            {
                response.responseCode = 1;
                response.message = ex.Message;
                response.path = null;
                LogControl.save("generateDocument", $"{ex.ToString()}", "3");
                //throw ex;
            }

            return response;
        }

        public static InsuredReportResponse CreateDocumentInsured(List<PrintPathsVM> printPathsVM, InsuredReportObj data, ref InsuredReportResponse response)
        {

            WordToPdf pdf = new WordToPdf();
            string apiUrl = ELog.obtainConfig("GeneradorPDFATP");
            Guid code = Guid.NewGuid();
            try
            {
                foreach (var PrintPathsVM in printPathsVM)
                {
                    string namePDF = PrintPathsVM.SRUTA_DESTINO.Replace("[POLICY]", data.POLICY);
                    string tempDoc = PrintPathsVM.SRUTA_TEMP + "\\" + PrintPathsVM.SNAME_TEMPLATE + "_" + code + ".docx";
                    string pathNameFilePDF = PrintPathsVM.SRUTA_TEMP + namePDF;

                    if (File.Exists(PrintPathsVM.SRUTA_TEMP + namePDF))
                    {
                        try
                        {
                            File.Delete(PrintPathsVM.SRUTA_TEMP + namePDF);
                        }
                        catch (Exception ex)
                        {
                            LogControl.save("CreateDocument", ex.ToString(), "3");
                        }
                    }

                    File.Copy(PrintPathsVM.SRUTA_TEMPLATE, tempDoc);

                    using (var factory = NGS.Templater.Configuration.Factory.Open(tempDoc))
                    {

                        factory.Process(data);

                    }

                    PrintGenerateUtil.RemoveAdvertisingNuevo(tempDoc);

                    ResponsePrintVM printResponse = PrintGenerateUtil.Convert2PDF(apiUrl, PrintPathsVM.SRUTA_TEMP, tempDoc, pathNameFilePDF);

                    byte[] pdfBytes = File.ReadAllBytes(pathNameFilePDF);
                    string base64String = Convert.ToBase64String(pdfBytes);
                    response.BASE64_PDF = base64String;
                    try
                    {
                        File.Delete(tempDoc);
                        File.Delete(pathNameFilePDF);

                    }
                    catch (Exception ex)
                    {
                        LogControl.save("CreateDocument", ex.ToString(), "3");
                    }



                }
                response.NCODE = 0;
                response.MESSAGE = "Se realizó de forma correcta el PDF";
            }
            catch (Exception ex)
            {
                response.NCODE = 1;
                response.MESSAGE = "No se pudo generar el reporte de asegurados " + ex.Message;
                LogControl.save("InsuredReport", $"Error en el reporte de asegurados =>  \n{ex.ToString()}", "3");
            }

            return response;
        }

    }
}