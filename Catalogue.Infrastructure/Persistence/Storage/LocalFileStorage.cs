using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Infrastructure.Options;
using Microsoft.Extensions.Options;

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

        public Task DeleteAsync(string fileName)
        {
            return Task.CompletedTask;
            // Delete image from local
            throw new NotImplementedException();
        }
    }
}
