using Catalogue.Application.Common.Abstractions.Storage;

namespace Catalogue.Infrastructure.Persistence.Storage
{
    public class MinioFileStorage() : IFileStorage
    {
        public Task SaveAsync(Stream content, string fileName, string fileKey, CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public void Delete(string fileKey)
        {
            throw new NotImplementedException();
        }
    }
}
