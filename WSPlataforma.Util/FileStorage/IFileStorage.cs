using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace WSPlataforma.Util.FileStorage
{
    public interface IFileStorage
    {
        /// <summary>
        ///  Obtiene archivos desde EL Storage
        /// </summary>
        Task<List<string>> GetFilePathListAsync(string folderPath);

        /// <summary>
        /// Validar si un archivo existe en el Stoage
        /// </summary>
        Task<bool> ValidatePathFileDirectoryAsync(string folderPath);

        /// <summary>
        /// Sube un archivo local al Storage
        /// </summary>
        Task<bool> UploadFileToStorageAsync(string localFilePath, string relativePath, bool overwrite = true);

        /// <summary>
        /// Descarga un archivo del Storage y lo guarda localmente
        /// </summary>
        Task<bool> DownloadFileFromStorageAsync(string fullPath, string localDestinationPath);

        /// <summary>
        /// Descarga un archivo del Storage y lo envia como streamContent
        /// </summary>
        Task<(Stream Content, string ContentType, string FileName)> GetFileStreamAsync(string filePath);

        /// <summary>
        /// Crear carpetas dentro del Storage
        /// </summary>
        Task<bool> CreateFolderAsync(string parentPath);

        /// <summary>
        /// Eliminar carpetas y/o archivos del Storage
        /// </summary>
        Task<bool> DeleteAsync(string pathToDelete);
    }
}
