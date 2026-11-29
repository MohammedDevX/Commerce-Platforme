using Catalogue.Application.Common.Options;
using Microsoft.Extensions.Options;

namespace Catalogue.Application.Products.Commands.ProductImage.Validations
{
    public sealed class FileUploadValidator
    {
        private readonly string[] _allowedExtensions;
        private readonly string[] _allowedTypes;
        private readonly long _maxSize;
        private readonly List<FileDefinition> _fileDefinitions;

        public FileUploadValidator(IOptions<ImageStorageRulesOptions> options)
        {
            var settings = options.Value;
            _allowedTypes = settings.AllowedTypes;
            _allowedExtensions = settings.AllowedExtensions;
            _maxSize = settings.MaxSize;

            // List of FileDefinition class that represents the magique signature bites for each file type
            _fileDefinitions = new List<FileDefinition>()
            {
                new FileDefinition() {
                    FileType = _allowedExtensions[0], // .jpeg
                    ValidSignatures = [0xFF, 0xD8, 0xFF]
                },
                new FileDefinition() {
                    FileType = _allowedExtensions[1], // .webp
                    ValidSignatures = [(byte)'R', (byte)'I', (byte)'F', (byte)'F', (byte)'W',
                    (byte)'W', (byte)'E', (byte)'B', (byte)'P']
                }
            };
        }

        public void Validate(string fileName, string contentType, long size, ReadOnlySpan<byte> headerContent)
        {
            string fileExtension = Path.GetExtension(fileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(fileExtension))
                throw new ArgumentException($"File name extension '{fileExtension}' is not allowed. Allowed extensions: {string.Join(", ", _allowedExtensions)}");

            if (!_allowedTypes.Contains(contentType))
                throw new ArgumentException($"Content type '{contentType}' is not allowed. Allowed types: {string.Join(", ", _allowedTypes)}");

            if (fileExtension == _allowedExtensions[0] && _fileDefinitions[0].FileType == _allowedExtensions[0])
            {
                if (headerContent.SequenceEqual(_fileDefinitions[0].ValidSignatures))
                    throw new ArgumentException("The file signature bites is not valid");
            } else if (fileExtension == _allowedExtensions[1] && _fileDefinitions[1].FileType == _allowedExtensions[1])
            {
                if (!headerContent.SequenceEqual(_fileDefinitions[1].ValidSignatures))
                    throw new ArgumentException("The file signature bites is not valid");
            }

            if (size == 0)
                throw new ArgumentException("Image cannot be empty");

            if (size >= _maxSize)
                throw new ArgumentException($"Image size exceeds the maximum allowed size of {_maxSize} bytes");

            // Add more validation id need 
        }
    }
}

