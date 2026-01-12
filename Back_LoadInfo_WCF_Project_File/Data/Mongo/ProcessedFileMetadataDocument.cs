using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;


namespace Back_LoadInfo_WCF_Project_File.Data.Mongo
{ 
    public class ProcessedFileMetadataDocument
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("fileTableId")]
        public long FileTableId { get; set; }

        [BsonElement("fileName")]
        public string FileName { get; set; } = default!;

        [BsonElement("mimeType")]
        public string MimeType { get; set; } = default!;

        [BsonElement("originalSize")]
        public long OriginalSize { get; set; }

        [BsonElement("sha256Original")]
        public string Sha256Original { get; set; } = default!;

        [BsonElement("sha256Decrypted")]
        public string Sha256Decrypted { get; set; } = default!;

        [BsonElement("decryptValidationOk")]
        public bool DecryptValidationOk { get; set; }

        [BsonElement("encryptionAlgorithm")]
        public string EncryptionAlgorithm { get; set; } = default!;

        [BsonElement("ivBase64")]
        public string IvBase64 { get; set; } = default!;

        [BsonElement("encryptedAesKeyBase64")]
        public string EncryptedAesKeyBase64 { get; set; } = default!;

        [BsonElement("processedAt")]
        public DateTime ProcessedAt { get; set; }
    }

}
