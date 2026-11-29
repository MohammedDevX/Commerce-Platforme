namespace Catalogue.Application.Products.Commands.ProductImage.Validations
{
    public class FileDefinition
    {
        public string FileType { get; set; } = null!;
        public byte[] ValidSignatures { get; set; } = null!;
    }
}
