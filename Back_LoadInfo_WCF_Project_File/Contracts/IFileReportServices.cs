using Back_LoadInfo_WCF_Project_File.Contracts.Models;
using System.ServiceModel;
using System.Collections.Generic;
using Back_LoadInfo_WCF_Project_File.Contracts.Models;
namespace Back_LoadInfo_WCF_Project_File.Contracts
{

    [ServiceContract(
        Namespace = "http://project.example.com/file-report/soap",
        Name = "FileReportService"
    )]
    public interface IFileReportService
    {
        /// <summary>
        /// Obtiene la información consolidada de un archivo,
        /// combinando datos almacenados (MySQL) y procesados (MongoDB).
        /// </summary>
        /// <param name="uuid">
        /// Identificador público del archivo (UUID expuesto por el sistema).
        /// </param>
        /// <returns>
        /// Reporte completo del archivo (sin contenido binario).
        /// </returns>
        [OperationContract]
        FileReportDto GetFileByUuid(string uuid);

        /// <summary>
        /// Lista los archivos asociados a un usuario.
        /// Incluye información básica del archivo y estado general.
        /// No retorna metadata pesada del pipeline.
        /// </summary>
        /// <param name="userId">
        /// Identificador del usuario (sub del JWT).
        /// </param>
        /// <returns>
        /// Lista de archivos del usuario.
        /// </returns>
        [OperationContract]
        List<FileReportDto> ListFilesByUser(string userId);
    }

}
