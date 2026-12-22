namespace Catalogue.Application.Common.Abstractions.Storage
{
    public interface IFileStorageResolver
    {
        public IFileStorage Resolve(string providerKey);
    }
}
