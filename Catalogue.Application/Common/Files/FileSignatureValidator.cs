using Catalogue.Application.Common.Options;
using Microsoft.Extensions.Options;

namespace Catalogue.Application.Common.Files
{
    public class FileSignatureValidator
    {
        private readonly string[] _allowedExtensions;
        private readonly FileSignatureDefinitions _fileSignatureDefinitions;

        public FileSignatureValidator(
            IOptions<ImageStorageRulesOptions> options,
            FileSignatureDefinitions fileSignatureDefinitions)
        {
            var settings = options.Value;
            _allowedExtensions = settings.AllowedExtensions;
            _fileSignatureDefinitions = fileSignatureDefinitions;
        }

        public void ValidateSignature(string fileName, ReadOnlyMemory<byte> header)
        {
            // Validate the extension 
            string fileExtension = Path.GetExtension(fileName).ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(fileExtension))
                throw new ArgumentException("The file extension is not valid");

            // Validate if the extension have validate signature definition
            if (!_fileSignatureDefinitions.TryGetSignatureDefinition(fileExtension, out var definition)
                || definition is null)
                throw new InvalidOperationException("The current extension do not have validate signature ");

            if (header.Length < definition.RequiredHaderLength)
                throw new ArgumentException("The header length is not valid");

            // Validate the header magic bytes signature with the current file definitions
            if (!definition.Match(header.Span))
                throw new ArgumentException("The header magic bytes not valid");
        }
    }
}

