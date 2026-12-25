using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Catalogue.Infrastructure.Persistence.Storage
{
    public class FileStorageResolver(
        IServiceProvider _serviceProvider,
        IOptions<DefaultStorageStrategyOption> _options
        ) : IFileStorageResolver
    {
        // We delegate the resolution of service locator to this resolver class intead of resolve it in 
        // handler
        public IFileStorage Resolve()
        {
            string providerKey = _options.Value.Strategy;

            return _serviceProvider.GetRequiredKeyedService<IFileStorage>(providerKey)
            ?? throw new NotSupportedException($"Provider invalid : {providerKey}");
        }
    }
}
