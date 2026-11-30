using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Collections.Generic;
using WSPlataforma.DA;
using WSPlataforma.Entities.ReportModel.BindingModel;
using WSPlataforma.Entities.ReportModel.ViewModel;

namespace WSPlataforma.Core
{
    public class ReportCORE
    {
        ReportDA reportDA = new ReportDA();
        BillReportDA billReportDA = new BillReportDA();

        public List<ChannelTypeVM> GetChannelTypeAllList()
        {
            return reportDA.GetChannelTypeAllList();
        }

        public List<DocumentTypeQRVM> DocumentTypeQuotationReport()
        {
            return reportDA.DocumentTypeQuotationReport();
        }

        public List<RequestAllTypeVM> GetRequestAllList()
        {
            return reportDA.GetRequestAllList();
        }

        public List<UsersReportPRVM> ObtenerUsersList(string productId, string branch)
        {
            return reportDA.ObtenerUsersList(productId, branch);
        }

        public List<ProcedureStatus> GetProcedureStatusList()
        {
            return reportDA.GetProcedureStatusList();
        }

        public Dictionary<string, object> ObtenerReporteDeTramites(ProcedureReportFiltersBM data)
        {
            return reportDA.ObtenerReporteDeTramites(data);
        }

        public string ObtenerPlantillaReporteTramite(ProcedureReportFiltersBM data)
        {
            return reportDA.ObtenerPlantillaReporteTramite(data);
        }


        public Dictionary<string, object> ObtenerReporteDeCotizaciones(QuotationReportFiltersBM data)
        {
            return reportDA.ObtenerReporteDeCotizaciones(data);
        }

        public string ObtenerPlantillaReporteCotizacion(QuotationReportFiltersBM data)
        {
            return reportDA.ObtenerPlantillaCotizacion(data);
        }

        public List<PayStateVM> ObtenerEstadosDePago()
        {
            return billReportDA.ObtenerEstadosDePago();
        }

        public List<BillStateVM> ObtenerEstadosFactura()
        {
            return billReportDA.ObtenerEstadosFactura();
        }

        public Dictionary<string, object> ObtenerReporteDeFecturas(BillReportFiltersBM data)
        {
            return billReportDA.ObtenerReporteDeFecturas(data);
        }

        public string ObtenerPlantillaReporteFactura(BillReportFiltersBM data)
        {
            return billReportDA.ObtenerPlantilla(data);
        }
    }
}
