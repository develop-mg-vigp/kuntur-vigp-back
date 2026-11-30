using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace WSPlataforma.Util
{
    internal static class FileInspectionHelper
    {
        public static byte[] ReadHeader(FileSecurityFile file, int length)
        {
            return WithSeekableStream(file, stream =>
            {
                var buffer = new byte[length];
                var read = stream.Read(buffer, 0, buffer.Length);

                if (read <= 0)
                {
                    return new byte[0];
                }

                if (read == buffer.Length)
                {
                    return buffer;
                }

                return buffer.Take(read).ToArray();
            });
        }

        public static IList<string> ReadZipEntryNames(FileSecurityFile file)
        {
            return WithSeekableStream(file, stream =>
            {
                using (var archive = new ZipArchive(stream, ZipArchiveMode.Read, true))
                {
                    return archive.Entries.Select(x => x.FullName).ToList();
                }
            });
        }

        public static T WithSeekableStream<T>(FileSecurityFile file, Func<Stream, T> action)
        {
            if (file == null || file.PostedFile == null)
            {
                throw new FileValidationException("Archivo invalido.");
            }

            using (var stream = file.PostedFile.OpenReadStream())
            {
                if (stream == null || !stream.CanSeek)
                {
                    throw new FileValidationException("No se pudo inspeccionar el archivo.");
                }

                try
                {
                    stream.Position = 0;
                    return action(stream);
                }
                catch (InvalidDataException ex)
                {
                    throw new FileValidationException("El contenido del archivo no es valido.", ex);
                }
            }
        }
    }
}