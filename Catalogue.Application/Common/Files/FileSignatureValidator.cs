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

        public void ValidateSignature(string fileName, ReadOnlyMemory<byte> headerContent)
        {
            string fileExtension = Path.GetExtension(fileName).ToLowerInvariant();

            if (
                fileExtension == _allowedExtensions[0] && 
                _fileSignatureDefinitions.All[0].Extension == _allowedExtensions[0])
            {
                var targetContent = headerContent.Slice(0, 3);
                if (!targetContent.Span.SequenceEqual(_fileSignatureDefinitions.All[0].Signature.AsSpan()))
                    throw new ArgumentException("The file signature bites is not valid");
            }
            else if (
                fileExtension == _allowedExtensions[1] && 
                _fileSignatureDefinitions.All[1].Extension == _allowedExtensions[1])
            {
                var riffPart = headerContent[..4];
                var webpPart = headerContent.Slice(8, 4);
                var firstPart = _fileSignatureDefinitions.All[1].Signature.AsSpan(..4);
                var secondPart = _fileSignatureDefinitions.All[1].Signature.AsSpan(4, 4);

                if (firstPart.SequenceEqual(riffPart.Span) && secondPart.SequenceEqual(webpPart.Span))
                    return;
                throw new ArgumentException("The file signature bites is not valid");
            } else if (
                fileExtension == _allowedExtensions[2] &&
                _fileSignatureDefinitions.All[2].Extension == _allowedExtensions[2])
            {
                var targetContent = headerContent.Slice(0, 3);
                if (!targetContent.Span.SequenceEqual(_fileSignatureDefinitions.All[2].Signature.AsSpan()))
                    throw new ArgumentException("The file signature bites is not valid");
            }
        }
    }
}

