using Back_LoadInfo_WCF_Project_File.Contracts;
using Back_LoadInfo_WCF_Project_File.Contracts.Models;
using Back_LoadInfo_WCF_Project_File.Data.Mongo;
using Back_LoadInfo_WCF_Project_File.Data.MySql;
using Microsoft.EntityFrameworkCore;
using System.ServiceModel;

namespace Back_LoadInfo_WCF_Project_File.Services;

public class FileReportService : IFileReportService
{
    private readonly FilesDbContext _db;
    private readonly ProcessedFileMetadataRepository _mongo;

    // 🔹 AQUÍ se inyectan
    public FileReportService(
        FilesDbContext db,
        ProcessedFileMetadataRepository mongo)
    {
        _db = db;
        _mongo = mongo;
    }

    public FileReportDto GetFileByUuid(string uuid)
    {
        var file = _db.FileDocuments
            .AsNoTracking()
            .FirstOrDefault(x => x.Uuid == uuid);

        if (file == null)
            throw new FaultException($"Archivo con uuid={uuid} no encontrado");

        var processed = _mongo.GetByFileTableId(file.Id);

        return new FileReportDto
        {
            Uuid = file.Uuid,
            FileName = file.FileName,
            OriginalName = file.OriginalName,
            ContentType = file.ContentType,
            FileSize = file.FileSize,
            Username = file.Username,
            UserEmail = file.UserEmail,
            UserMetadataJson = file.AdditionalMetadata,
            CreatedAt = file.CreatedAt,

            DecryptValidationOk = processed?.DecryptValidationOk,
            EncryptionAlgorithm = processed?.EncryptionAlgorithm,
            Sha256Original = processed?.Sha256Original,
            Sha256Decrypted = processed?.Sha256Decrypted,
            ProcessedAt = processed?.ProcessedAt
        };
    }

    public List<FileReportDto> ListFilesByUser(string userId)
    {
        return _db.FileDocuments
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new FileReportDto
            {
                Uuid = x.Uuid,
                FileName = x.FileName,
                OriginalName = x.OriginalName,
                ContentType = x.ContentType,
                FileSize = x.FileSize,
                Username = x.Username,
                CreatedAt = x.CreatedAt
            })
            .ToList();
    }
}
