using Catalogue.Application.Common.Options;
using Microsoft.Extensions.Options;

namespace Catalogue.Application.Products.Commands.ProductImage.Validations
{
    public sealed class FileUploadValidator
    {
        private readonly string[] _allowedExtensions;
        private readonly long _maxSize;

        public FileUploadValidator(IOptions<ImageStorageRulesOptions> options)
        {
            var settings = options.Value;
            _allowedExtensions = settings.AllowedExtensions;
            _maxSize = settings.MaxSize;
        }

        public void Validate(string fileKey, string contentType, long size)
        {
            if (!_allowedExtensions.Contains(contentType))
                throw new ArgumentException($"Content type '{contentType}' is not allowed. Allowed types: {string.Join(", ", _allowedExtensions)}");

            if (size == 0)
                throw new ArgumentException("Image cannot be empty");

            if (size >= _maxSize)
                throw new ArgumentException($"Image size exceeds the maximum allowed size of {_maxSize} bytes");

            // Add more validation id need 
        }
    }
}

