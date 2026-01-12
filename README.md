# Back_LoadInfo_WCF_Project_File

SOAP (.NET)
 ├── Entity Framework Core → MySQL (lectura)
 └── MongoDB.Driver        → Mongo (lectura)



## Estructura de carpetas

FileInfoSoapService
│
├── FileInfoSoapService.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
│
├── Contracts/                     # CONTRATO SOAP (qué expone el servicio)
│   ├── IFileReportService.cs      # Interface SOAP (ServiceContract)
│   │
│   └── Models/
│       └── FileReportDto.cs       # DTO consolidado (MySQL + Mongo)
│
├── Data/                          # ACCESO A DATOS
│   │
│   ├── MySql/                     # Cliente–Servidor (almacenamiento)
│   │   ├── FilesDbContext.cs      # DbContext EF Core (solo lectura)
│   │   └── FileDocumentEntity.cs  # Mapea tabla file_documents
│   │
│   └── Mongo/                     # Tuberías–Filtros (procesamiento)
│       ├── ProcessedFileMetadataDocument.cs
│       │                            # Documento Mongo del pipeline
│       └── ProcessedFileMetadataRepository.cs
│                                    # Repositorio Mongo (lectura)
│
├── Services/                      # LÓGICA DE NEGOCIO SOAP
│   └── FileReportService.cs       # Implementa IFileReportService
│                                    # Consolida MySQL + Mongo
│
├── Infrastructure/ (opcional)     # TRANSVERSALES (si los agregas)
│   ├── Security/
│   │   └── TokenValidator.cs      # Validación JWT (si SOAP valida token)
│   │
│   └── Mapping/
│       └── FileReportMapper.cs    # Mapea Entity + Mongo → DTO
│
├── Docker/
│   └── Dockerfile                 # Docker del servicio SOAP
│
└── README.md    
