namespace Catalogue.Application.Common.Abstractions.Storage
{
    public interface IReadable
    {
        public Task<string> GetAccessUrlAsync(string fileKey, CancellationToken ct);
    }
}
