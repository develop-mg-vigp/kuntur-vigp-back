using System.Collections.Generic;

namespace WSPlataforma.Entities.EmailModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/EmailModel/EmailModels.cs).
     * Contrato de la API de correo (EmailServiceUrl): los nombres van en minúscula a propósito.
     */
    public class EmailHeader
    {
        public string from { get; set; }
        public List<string> to { get; set; }
        public List<string> replyTo { get; set; }
        public List<string> cc { get; set; }
        public List<string> bcc { get; set; }
        public string subject { get; set; }
    }

    public class EmailBody
    {
        public string htmlBody { get; set; }
        public string plainText { get; set; }
    }

    public class EmailAttachment
    {
        public string filename { get; set; }
        public string content { get; set; }
        public string mimeType { get; set; }
    }

    public class EmailRequest
    {
        public EmailHeader header { get; set; }
        public EmailBody body { get; set; }
        public List<EmailAttachment> attachments { get; set; }
        public bool isToExternalReceiver { get; set; }
    }
}
