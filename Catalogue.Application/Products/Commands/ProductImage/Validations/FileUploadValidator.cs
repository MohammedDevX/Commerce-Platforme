using Catalogue.Application.Common.Options;
using Microsoft.Extensions.Options;

namespace Catalogue.Application.Products.Commands.ProductImage.Validations
{
    public sealed class FileUploadValidator
    {
        private readonly string[] _allowedExtensions;
        private readonly string[] _allowedTypes;
        private readonly long _maxSize;

        public FileUploadValidator(IOptions<ImageStorageRulesOptions> options)
        {
            var settings = options.Value;
            _allowedTypes = settings.AllowedTypes;
            _allowedExtensions = settings.AllowedExtensions;
            _maxSize = settings.MaxSize;
        }

        public void Validate(string fileName, string contentType, long size)
        {
            string fileExtension = Path.GetExtension(fileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(fileExtension))
                throw new ArgumentException($"File name extension '{fileExtension}' is not allowed. Allowed extensions: {string.Join(", ", _allowedExtensions)}");

            if (!_allowedTypes.Contains(contentType))
                throw new ArgumentException($"Content type '{contentType}' is not allowed. Allowed types: {string.Join(", ", _allowedTypes)}");

            if (size == 0)
                throw new ArgumentException("Image cannot be empty");

            if (size >= _maxSize)
                throw new ArgumentException($"Image size exceeds the maximum allowed size of {_maxSize} bytes");

            // Add more validation id need 
        }
    }
}

