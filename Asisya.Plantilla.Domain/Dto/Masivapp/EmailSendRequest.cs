namespace Asisya.Plantilla.Domain.Dto.Masivapp
{
    public class EmailSendRequest
    {
        public string Subject { get; set; }
        public string From { get; set; }
        public string? ReplyTo { get; set; }
        public List<string>? Bcc { get; set; }
        public List<string>? CC { get; set; }
        public List<Recipient> Recipients { get; set; }
        public Template Template { get; set; }
        public List<Parameter>? Parameters { get; set; }
        public List<Attachment>? Attachments { get; set; }
        public List<MetadataItem>? Metadata { get; set; }
    }
}
