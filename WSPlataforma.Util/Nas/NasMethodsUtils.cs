
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.Util.FileStorage;

namespace WSPlataforma.Util.Nas
{
    public class NasFileSystemService : IFileStorage
    {
        private readonly NasApiCaller _apiCaller = new NasApiCaller();
        private readonly string _basePathNAS = ELog.obtainConfig("pathMainNAS");

        /// <summary>
        ///  Obtiene archivos desde el NAS
        /// </summary>

        public async Task<List<string>> GetFilePathListAsync(string folderPath)
        {
            List<string> filePathList = new List<string>();
            string normalized = "";
            try
            {

                normalized = this.NormalizeNasPath(folderPath);

                string responseBody = await _apiCaller.GetAsync($"files/{normalized}").ConfigureAwait(false);

                var result = JsonHelper.Deserialize<ApiResponse<List<NasFileInfo>>>(responseBody);

                if (result?.Items != null)
                {
                    filePathList = result.Items
                        .Where(f => !f.IsDirectory)
                        .OrderBy(f => f.Modified)
                        .Select(f => f.FullPath)
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                var log = new
                {
                    Error = ex.Message,
                    folderPath,
                    normalized,
                    StackTrace = ex.StackTrace,
                    InnerException = ex.InnerException?.Message
                };
                LogControl.save("GetFilePathList", $"Error: {JsonHelper.Serialize(log)}", "3");
            }
            return filePathList;
        }

        /// <summary>
        /// Validar si un archivo existe en el NAS
        /// </summary>
        public async Task<bool> ValidatePathFileDirectoryAsync(string folderPath)
        {
            bool exists = false;
            try
            {
                string normalizedPath = NormalizeNasPath(folderPath);

                exists = await _apiCaller.GetValidateAsync($"exists/{normalizedPath}").ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                LogControl.save("ValidatePathFileDirectoryAsync", $"Error API NAS: {ex.Message}", "3");
                exists = false;
            }

            return exists;
        }

        /// <summary>
        /// Sube un archivo local al NAS a través de la API.
        /// </summary>
        public async Task<bool> UploadFileToNasAsync(string localFilePath, string nasRelativePath, bool overwrite = true)
        {
            try
            {
                if (!File.Exists(localFilePath)) return false;

                string response = await _apiCaller.UploadAsync(localFilePath, nasRelativePath, overwrite);

                return response.Contains("\"success\":true");
            }
            catch (Exception ex)
            {
                LogControl.save("UploadFileToNas", $"Fallo subida {localFilePath}: {ex.Message}", "3");
                return false;
            }
        }

        /// <summary>
        /// Descarga un archivo del NAS y lo guarda localmente.
        /// </summary>
        public async Task<bool> DownloadFileFromNasAsync(string nasFullPath, string localDestinationPath)
        {
            try
            {
                byte[] fileData = await _apiCaller.DownloadBytesAsync($"download/{nasFullPath.Replace('\\', '/')}");

                if (fileData != null && fileData.Length > 0)
                {
                    using (FileStream sourceStream = new FileStream(localDestinationPath,
                        FileMode.Create, FileAccess.Write, FileShare.None,
                        bufferSize: 4096, useAsync: true))
                    {
                        await sourceStream.WriteAsync(fileData, 0, fileData.Length);
                    }
                    ; return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                LogControl.save("DownloadFile", ex.Message, "3");
                return false;
            }
        }

        /// <summary>
        /// Descarga un archivo del NAS y lo envia como streamContent.
        /// </summary>
        public async Task<(Stream Content, string ContentType, string FileName)> GetFileStreamAsync(string filePath)
        {
            try
            {
                // Normalizamos la ruta para la API (relativa y con slashes web)
                filePath = this.NormalizeNasPath(filePath);
                return await _apiCaller.DownloadStreamAsync($"download/{filePath}").ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                LogControl.save("GetFileStreamAsync", $"Error al obtener stream del NAS: {ex.Message}", "3");
                return (null, null, null);
            }
        }

        /// <summary>
        /// Busca archivos masivamente usando el motor de búsqueda de la API.
        /// </summary>
        public async Task<List<NasFileInfo>> SearchInNasAsync(string term, string startPath, bool recursive = true)
        {
            try
            {
                var searchData = new
                {
                    searchTerm = term,
                    searchPath = startPath.Replace(_basePathNAS, "").TrimStart('\\', '/'),
                    recursive = recursive,
                    maxResults = 100
                };

                string json = JsonHelper.Serialize(searchData);
                string response = await _apiCaller.PostJsonAsync("search", json);

                var result = JsonHelper.Deserialize<dynamic>(response);
                return JsonHelper.Deserialize<List<NasFileInfo>>(result.results.ToString());
            }
            catch (Exception ex)
            {
                LogControl.save("SearchNas", ex.Message, "3");
                return new List<NasFileInfo>();
            }
        }

        /// <summary>
        /// Crear carpetas dentro del NAS
        /// </summary>
        public async Task<bool> CreateFolderAsync(string parentPath)
        {
            try
            {
                parentPath = this.NormalizeNasPath(parentPath);

                string response = await _apiCaller.PostFolderAsync($"folder/{parentPath}").ConfigureAwait(false);

                return response.Contains("\"success\":true");
            }
            catch (Exception ex)
            {
                LogControl.save("CreateFolderAsync", $"Error al crear carpeta: {ex.Message}", "3");
                return false;
            }
        }

        /// <summary>
        /// Eliminar carpetas y/o archivos del NAS
        /// </summary>
        public async Task<bool> DeleteAsync(string pathToDelete)
        {
            try
            {
                pathToDelete = this.NormalizeNasPath(pathToDelete);

                string response = await _apiCaller.DeleteAsync(pathToDelete).ConfigureAwait(false);

                return response.Contains("\"success\":true");
            }
            catch (Exception ex)
            {
                LogControl.save("DeletePathAsync", $"Error al eliminar: {ex.Message}", "3");
                return false;
            }
        }

        public Task<bool> UploadFileToStorageAsync(string localFilePath, string relativePath, bool overwrite = true)
        {

            return UploadFileToNasAsync(localFilePath, relativePath, overwrite);

        }

        public Task<bool> DownloadFileFromStorageAsync(string fullPath, string localDestinationPath)
        {

            return DownloadFileFromNasAsync(fullPath, localDestinationPath);
        }

        internal string NormalizeNasPath(string networkPath)
        {

            string normalized = networkPath.Replace('/', '\\');

            bool isUnc = normalized.StartsWith(@"\\");

            while (normalized.Contains(@"\\"))
            {
                normalized = normalized.Replace(@"\\", @"\");
            }

            if (isUnc)
            {
                normalized = @"\\" + normalized.TrimStart('\\');
            }

            return normalized;
        }


    }
    public class NasFileInfo
    {
        public string Name { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;
        public bool IsDirectory { get; set; }
        public long Size { get; set; }
        public DateTime Created { get; set; }
        public DateTime Modified { get; set; }
        public DateTime Accessed { get; set; }
        public string Attributes { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public DateTime LastModified { get; set; }

    }
    public class ApiResponse<T>
    {
        public string Path { get; set; }
        public int Total { get; set; }
        public T Items { get; set; }
    }

}
