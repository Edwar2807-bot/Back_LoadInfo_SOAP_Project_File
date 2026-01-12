using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Back_LoadInfo_WCF_Project_File.Data.MySql;

[Table("file_documents")]
public class FileDocumentEntity
{
    [Key]
    [Column("id")]
    public long Id { get; set; }

    [Column("uuid")]
    public string Uuid { get; set; } = default!;

    [Column("file_name")]
    public string FileName { get; set; } = default!;

    [Column("original_name")]
    public string OriginalName { get; set; } = default!;

    [Column("content_type")]
    public string ContentType { get; set; } = default!;

    [Column("file_size")]
    public long FileSize { get; set; }

    [Column("file_extension")]
    public string? FileExtension { get; set; }

    // ⚠️ SOAP NO debe exponer el binario
    [Column("file_data")]
    public byte[] FileData { get; set; } = default!;

    [Column("user_id")]
    public string UserId { get; set; } = default!;

    [Column("username")]
    public string Username { get; set; } = default!;

    [Column("user_email")]
    public string? UserEmail { get; set; }

    [Column("file_hash")]
    public string? FileHash { get; set; }

    [Column("hash_generated_at")]
    public DateTime? HashGeneratedAt { get; set; }

    // JSON MySQL
    [Column("additional_metadata", TypeName = "json")]
    public string? AdditionalMetadata { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }
}
