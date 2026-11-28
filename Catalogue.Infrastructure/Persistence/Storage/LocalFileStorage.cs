using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Exceptions;
using Catalogue.Infrastructure.Options;
using Microsoft.Extensions.Options;
using System;
using System.ComponentModel;

namespace Catalogue.Infrastructure.Persistence.Storage
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly ImageStorageOptions _imageStorageOptions;
        private readonly string _UploadedFolderPath = null!;

        public LocalFileStorage(IOptions<ImageStorageOptions> options)
        {
            _imageStorageOptions = options.Value;
            _UploadedFolderPath =  Path.Combine(
                Directory.GetCurrentDirectory(),
                _imageStorageOptions.RootPath
                );

            //Directory.CreateDirectory();
            Directory.CreateDirectory(_UploadedFolderPath!);
        }

        // The uploads folder should be outside of the executable directory, and inject the path in ENV

        public async Task SaveAsync(Stream content, string fileName, string fileKey, CancellationToken ct = default)
        {
            string uploadImagePath = Path.Combine(_UploadedFolderPath, fileKey);
            var fullPath = Path.GetDirectoryName(uploadImagePath);

            if (!string.IsNullOrWhiteSpace(fullPath))
                Directory.CreateDirectory(fullPath);

            await using FileStream dest = new(uploadImagePath, FileMode.Create, FileAccess.Write);
            await content.CopyToAsync(dest, ct);
        }

        public void DeleteAsync(string fileKey)
        {
            if (string.IsNullOrWhiteSpace(fileKey))
                throw new InvalidOperationException("File key is not valid");

            string rootFullPath = Path.GetFullPath(_UploadedFolderPath);
            string targetFullPath = Path.GetFullPath(Path.Combine(rootFullPath, fileKey));

            if (!targetFullPath.StartsWith(rootFullPath + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("File path not valid");

            if (File.Exists(targetFullPath))
                File.Delete(targetFullPath);
        }
    }
}
