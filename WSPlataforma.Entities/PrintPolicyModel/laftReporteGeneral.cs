using System.Collections.Generic;

namespace WSPlataforma.Entities.PrintPolicyModel
{
    public class listaRespuesta
    {
        public string NIDALERTA_CABECERA { get; set; }
        public string NIDALERTA { get; set; }
        public string SNOMBRE_ALERTA { get; set; }
        public string NPERIODO_PROCESO { get; set; }
        public string NIDRESPUESTA { get; set; }
        public string SESTADO { get; set; }
        public string SCOMENTARIO { get; set; }
        public string NOMBRECOMPLETO { get; set; }
        public string SPERFIL { get; set; }
        public string SCARGO { get; set; }
        public string SNOMBRE_ESTADO { get; set; }
        public string NIDREGIMEN { get; set; }
    }

    public class listaEmpresa
    {
        public string NPERIODO_PROCESO { get; set; }
        public string SNUMERO_DOC { get; set; }
        public string SRAZON_SOCIAL { get; set; }
        public string SDESPRODUCTO { get; set; }
        public string NIDREGIMEN { get; set; }
    }


    public class ResponseLaft
    {
        public int cod_err { get; set; }
        public string mensaje { get; set; }
        public string base64FileContent { get; set; }
    }

    public class DataResultados
    {
        public string SNUM_DOCUMENTO_BUSQ { get; set; }
        public int NIDTIPOLISTA { get; set; }
        public string SDESPRODUCTO { get; set; }
        public string SREPORT_COINCIDENCE { get; set; }
        public string SORIGEN { get; set; }
        public string SCOMENTARIO { get; set; }
        public string SESTADO_REVISADO { get; set; }
        public string SNOM_COMPLETO_BUSQ { get; set; }
        public string SDOC_REFERENCIA { get; set; }
        public string STIPO_LISTA_REFERENCIA { get; set; }
        public int NIDREGIMEN { get; set; }
        public int RAMO { get; set; }
        public string DESRAMO { get; set; }
        public string STIPO_DOCUMENTO { get; set; }
        public string SDESTIPOLISTA { get; set; }
        public int NIDPROVEEDOR { get; set; }
        public string SDESPROVEEDOR { get; set; }
        public string SCOMENTARIO_REPORTE { get; set; }
        public string TIPOLISTA_RN { get; set; }
        public string COINCIDENCIA { get; set; }
    }

    public class DataAcciones
    {
        public string STIPO_DOCUMENTO { get; set; }
        public string SNUM_DOCUMENTO_BUSQ { get; set; }
        public string SDESPRODUCTO { get; set; }
        public string SNOM_COMPLETO_BUSQ { get; set; }
        public string SREPORT_COINCIDENCE { get; set; }
        public string NIDTIPOLISTA { get; set; }
        public string NIDPROVEEDOR { get; set; }
        public string SDESPROVEEDOR { get; set; }
        public string SDOC_REFERENCIA { get; set; }
        public string NIDREGIMEN { get; set; }
        public string SCOMENTARIO_REPORTE { get; set; }
        public string TIPO_ASEGURADO { get; set; }
        public string NCERTIF { get; set; }
        public double PRIMA_POLIZA { get; set; }
        public string MONEDA { get; set; }
        public string SNUM_POLIZA { get; set; }
        public string STIPO_LISTA_REFERENCIA { get; set; }
    }

    public class DataP4
    {
        public string STIPO_DOCUMENTO { get; set; }
        public string DESRAMO { get; set; }
        public string NPERIODO_PROCESO { get; set; }
        public string SNUM_DOCUMENTO_BUSQ { get; set; }
        public string SNOM_COMPLETO_BUSQ { get; set; }
        public string SREPORT_COINCIDENCE { get; set; }
        public string NIDTIPOLISTA { get; set; }
        public string RAMO { get; set; }
        public string NIDREGIMEN { get; set; }
        public string SDOC_REFERENCIA { get; set; }
        public string STIPO_LISTA_REFERENCIA { get; set; }
        public string SDESTIPOLISTA { get; set; }
        public string NIDPROVEEDOR { get; set; }
        public string SNUM_DOCUMENTO_EMPRESA { get; set; }
        public string SNOM_COMPLETO_EMPRESA { get; set; }
        public string NIDGRUPOSENAL { get; set; }
        public string NIDSUBGRUPOSEN { get; set; }
        public string STIPOIDEN_BUSQ { get; set; }
        public string SDESPROVEEDOR { get; set; }
        public string TD_SDESCRIP { get; set; }
    }

    public class JsonInformeGeneral
    {
        public DataC1 dataC1 { get; set; }
        public DataC2 dataC2 { get; set; }
        public List<DataTableC2RS> dataTableC2RS { get; set; }
        public List<DataTableC2RN_RS> dataTableC2RN_RS { get; set; }
        public List<DataTableC2RG> dataTableC2RG { get; set; }
        public List<DataTableC2RN_RG> dataTableC2RN_RG { get; set; }
        public List<DataTableC2_ListaInternacional> dataTableC2_ListaInternacional { get; set; }
        public DataC3 dataC3 { get; set; }
        public DataS1 dataS1 { get; set; }
        public DataS2 dataS2 { get; set; }
        public DataS3 dataS3 { get; set; }
        public DataColaborador dataColaborador { get; set; }
        public SeñalesP4_P5 señalesP4_P5 { get; set; }
        public List<DataTableUsufructuario> dataTableUsufructuario { get; set; }
        public List<DataTableRepresentantes> dataTableRepresentantes { get; set; }
        public List<DataTableArrendatarios> dataTableArrendatarios { get; set; }
        public List<DataTableAcc_Arrendatarios> dataTableAcc_Arrendatarios { get; set; }
        public List<DataTableProveedores> dataTableProveedores { get; set; }
        public List<DataTableRepAccionista> dataTableRepAccionista { get; set; }
    }

    public class DataC1
    {
        public string año { get; set; }
        public string mesIni { get; set; }
        public string mesFin { get; set; }
        public string trimestre { get; set; }
        public string respuestaAlerta_1 { get; set; }
        public string respuestaAlerta_2 { get; set; }
        public string CantEmpresas { get; set; }
        public string nperiodo_proceso { get; set; }
    }

    public class DataC2
    {
        public string periodo { get; set; }
        public string arrayRSCant { get; set; }
        public string arrayRN1ER_RS { get; set; }
        public string arrayRN2DO_RS { get; set; }
        public string arrayAccionRS { get; set; }
        public string arrayRGCant { get; set; }
        public string arrayRN1ER_RG { get; set; }
        public string arrayRN2DO_RG { get; set; }
        public string arrayAccionCant { get; set; }
        public string listaInternacional { get; set; }
        public string RespuestalistaInternacional { get; set; }
    }

    public class DataTableC2RS
    {
        public string Nro { get; set; }
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Condicion { get; set; }
        public string Ramo { get; set; }
        public string Fuente { get; set; }
        public string Comentario { get; set; }
    }

    public class DataTableC2RN_RS
    {
        public string Nro { get; set; }
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Producto { get; set; }
        public string NroPoliza { get; set; }
        public string NroCertificado { get; set; }
        public string Moneda { get; set; }
        public string Prima { get; set; }
        public string Fuente { get; set; }
        public string ComentarioRN { get; set; }
        public string Informacion { get; set; }
    }

    public class DataTableC2RG
    {
        public string Nro { get; set; }
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Condicion { get; set; }
        public string Ramo { get; set; }
        public string Fuente { get; set; }
        public string Comentario { get; set; }
    }

    public class DataTableC2RN_RG
    {
        public string Nro { get; set; }
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Producto { get; set; }
        public string ComentarioRN { get; set; }
        public string Informacion { get; set; }
    }

    public class DataTableC2_ListaInternacional
    {
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Producto { get; set; }
    }

    public class DataC3
    {
        public string RespuestaGlobal { get; set; }
    }

    public class DataS1
    {
        public string periodo { get; set; }
    }

    public class DataS2
    {
        public string RespuestaAlerta { get; set; }
    }

    public class DataS3
    {
        public string periodo { get; set; }
    }

    public class DataColaborador
    {
        public string RespuestaGlobalColaborador { get; set; }
    }

    public class SeñalesP4_P5
    {
        public string ListaUsufructuariosConCant { get; set; }
        public string ListaRepresentantesAccionistasUsufructuariosCon { get; set; }
        public string ListaArrendatariosCon { get; set; }
        public string ListaRepresentantesAccionistasArrendatariosCon { get; set; }
        public string ListaProveedoresCriticosPro { get; set; }
        public string ListaRepresentantesAccionistasPro { get; set; }
        public string RespuestaGlobal_P5 { get; set; }
    }

    public class DataTableUsufructuario
    {
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }
        public string Cargo { get; set; }
        public string Fuente { get; set; }
        public string Comentario { get; set; }
    }

    public class DataTableRepresentantes
    {
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }
        public string Cargo { get; set; }
        public string Fuente { get; set; }
        public string Comentario { get; set; }
    }

    public class DataTableArrendatarios
    {
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }
        public string Cargo { get; set; }
        public string Fuente { get; set; }
        public string Comentario { get; set; }
    }

    public class DataTableAcc_Arrendatarios
    {
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }
        public string Cargo { get; set; }
        public string Fuente { get; set; }
        public string Comentario { get; set; }
    }

    public class DataTableProveedores
    {
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }
        public string Cargo { get; set; }
        public string Fuente { get; set; }
        public string Comentario { get; set; }
    }

    public class DataTableRepAccionista
    {
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Nombre { get; set; }
        public string Empresa { get; set; }
        public string Cargo { get; set; }
        public string Fuente { get; set; }
        public string Comentario { get; set; }
    }
}
