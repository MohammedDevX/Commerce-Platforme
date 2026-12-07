namespace Catalogue.Application.Common.Abstractions.Storage
{
    public interface IFileStorage
    {
        public Task SaveAsync(ImageUpload imageUploadInfos, CancellationToken ct);
        public Task Delete(string fileKey, CancellationToken ct);
    }
}
