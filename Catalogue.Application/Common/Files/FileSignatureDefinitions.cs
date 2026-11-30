using Catalogue.Application.Common.Options;
using Microsoft.Extensions.Options;

namespace Catalogue.Application.Common.Files
{
    public sealed class FileSignatureDefinitions
    {
        public IReadOnlyList<FileSignatureDefinition> All { get; private set; }
        private readonly string[] _allowedExtensions;

        public FileSignatureDefinitions(IOptions<ImageStorageRulesOptions> options)
        {
            var settings = options.Value;
            _allowedExtensions = settings.AllowedExtensions;

            All = [
                new(_allowedExtensions[0], [0xFF, 0xD8, 0xFF]), // .jpeg
                new(_allowedExtensions[1],  [(byte)'R', (byte)'I', (byte)'F', (byte)'F', // .webp
                    (byte)'W', (byte)'E', (byte)'B', (byte)'P']),
                new(_allowedExtensions[2], [0xFF, 0xD8, 0xFF]) // .jpg
            ];
        }
    }
}
