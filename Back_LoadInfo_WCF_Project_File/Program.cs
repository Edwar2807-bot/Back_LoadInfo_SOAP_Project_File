using Back_LoadInfo_WCF_Project_File.Contracts;
using Back_LoadInfo_WCF_Project_File.Data.Mongo;
using Back_LoadInfo_WCF_Project_File.Data.MySql;
using Back_LoadInfo_WCF_Project_File.Services;
using Microsoft.EntityFrameworkCore;
using MongoDB.Driver;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// 1. CONFIGURACIÓN DE BASES DE DATOS
// ======================================================

// ---------- MySQL (Entity Framework Core) ----------
builder.Services.AddDbContext<FilesDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("MySql");

    options.UseMySql(
        connectionString,
        Microsoft.EntityFrameworkCore.ServerVersion.AutoDetect(connectionString)
    );
});

// ---------- MongoDB ----------
builder.Services.AddSingleton<IMongoClient>(_ =>
    new MongoClient(builder.Configuration["Mongo:ConnectionString"])
);

builder.Services.AddSingleton<IMongoDatabase>(sp =>
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(builder.Configuration["Mongo:Database"]);
});

builder.Services.AddSingleton<ProcessedFileMetadataRepository>();

// ======================================================
// 2. REGISTRO DE SERVICIOS SOAP
// ======================================================

// Servicio SOAP (Scoped porque usa DbContext)
builder.Services.AddScoped<IFileReportService, FileReportService>();

// Necesario para SOAP
builder.Services.AddRouting();

// ======================================================
// 3. BUILD DE LA APP
// ======================================================

var app = builder.Build();

// ======================================================
// 4. PIPELINE HTTP
// ======================================================

app.UseRouting();

// ======================================================
// 5. ENDPOINT SOAP
// ======================================================

app.UseEndpoints(endpoints =>
{
    endpoints.UseSoapEndpoint<IFileReportService>(
        "/soap/FileReportService.asmx",
        new SoapEncoderOptions(),
        SoapSerializer.DataContractSerializer
    );
});



// ======================================================
// 6. RUN
// ======================================================

app.Run();

