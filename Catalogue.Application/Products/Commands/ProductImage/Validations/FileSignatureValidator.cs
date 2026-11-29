using Catalogue.Application.Common.Options;
using Microsoft.Extensions.Options;
using System.Runtime.InteropServices;

namespace Catalogue.Application.Products.Commands.ProductImage.Validations
{
    public class FileSignatureValidator
    {
        private readonly string[] _allowedExtensions;
        private readonly List<FileDefinition> _fileDefinitions;

        public FileSignatureValidator(IOptions<ImageStorageRulesOptions> options)
        {
            var settings = options.Value;
            _allowedExtensions = settings.AllowedExtensions;

            // List of FileDefinition class that represents the magique signature bites for each file type
            _fileDefinitions = new List<FileDefinition>()
            {
                new FileDefinition() {
                    FileType = _allowedExtensions[0], // .jpeg
                    ValidSignatures = [0xFF, 0xD8, 0xFF]
                },
                new FileDefinition() {
                    FileType = _allowedExtensions[1], // .webp
                    ValidSignatures = [(byte)'R', (byte)'I', (byte)'F', (byte)'F',
                    (byte)'W', (byte)'E', (byte)'B', (byte)'P']
                }
            };
        }

        public void ValidateSignature(string fileName, ReadOnlyMemory<byte> headerContent)
        {
            string fileExtension = Path.GetExtension(fileName).ToLowerInvariant();

            if (fileExtension == _allowedExtensions[0] && _fileDefinitions[0].FileType == _allowedExtensions[0])
            {
                var targetContent = headerContent.Slice(0, 3);
                if (!targetContent.Span.SequenceEqual(_fileDefinitions[0].ValidSignatures))
                    throw new ArgumentException("The file signature bites is not valid");
            }
            else if (fileExtension == _allowedExtensions[1] && _fileDefinitions[1].FileType == _allowedExtensions[1])
            {
                var riffPart = headerContent[..4];
                var webpPart = headerContent.Slice(8, 4);
                var firstPart = _fileDefinitions[1].ValidSignatures.AsMemory(0, 4);
                var secondPart = _fileDefinitions[1].ValidSignatures.AsMemory(4, 4);

                if (firstPart.Span.SequenceEqual(firstPart.Span) && secondPart.Span.SequenceEqual(webpPart.Span))
                    return;
                throw new ArgumentException("The file signature bites is not valid");
            }
        }
    }
}
