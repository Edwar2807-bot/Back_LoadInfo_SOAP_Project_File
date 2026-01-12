using System.Runtime.Serialization;

namespace Back_LoadInfo_WCF_Project_File.Contracts.Models
{
    [DataContract]
    public class FileReportDto
    {
        // MySQL
        [DataMember(Order = 1)] public string Uuid { get; set; } = default!;
        [DataMember(Order = 2)] public string FileName { get; set; } = default!;
        [DataMember(Order = 3)] public string OriginalName { get; set; } = default!;
        [DataMember(Order = 4)] public string ContentType { get; set; } = default!;
        [DataMember(Order = 5)] public long FileSize { get; set; }
        [DataMember(Order = 6)] public string Username { get; set; } = default!;
        [DataMember(Order = 7)] public string? UserEmail { get; set; }
        [DataMember(Order = 8)] public string? UserMetadataJson { get; set; }
        [DataMember(Order = 9)] public DateTime CreatedAt { get; set; }

        // Pipeline (Mongo)
        [DataMember(Order = 10)] public bool? DecryptValidationOk { get; set; }
        [DataMember(Order = 11)] public string? EncryptionAlgorithm { get; set; }
        [DataMember(Order = 12)] public string? Sha256Original { get; set; }
        [DataMember(Order = 13)] public string? Sha256Decrypted { get; set; }
        [DataMember(Order = 14)] public DateTime? ProcessedAt { get; set; }
    }

}
