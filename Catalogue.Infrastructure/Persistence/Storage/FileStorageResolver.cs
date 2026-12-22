using Catalogue.Application.Common.Abstractions.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace Catalogue.Infrastructure.Persistence.Storage
{
    public class FileStorageResolver(IServiceProvider _serviceProvider) : IFileStorageResolver
    {
        // We delegate the resolution of service locator to this resolver class intead of resolve it in 
        // handler
        public IFileStorage Resolve(string providerKey) =>
            _serviceProvider.GetRequiredKeyedService<IFileStorage>(providerKey)
            ?? throw new NotSupportedException($"Provider invalid : {providerKey}");
    }
}
