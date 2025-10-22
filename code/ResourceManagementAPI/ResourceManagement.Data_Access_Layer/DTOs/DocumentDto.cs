namespace ResourceManagement.Data_Access_Layer.DTOs
{
    public class DocumentDto
    {
        public string DocumentType { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public byte[]? DocumentData { get; set; }
        public DateTime? UploadedDate { get; set; }
    }

    public class DocumentUploadDto
    {
        public string DocumentType { get; set; } = null!;
        public string FileName { get; set; } = null!;
        public string Base64Data { get; set; } = null!;
    }
}