namespace Catalogue.Application.Common.Generators
{
    internal class FileKeyGenerator 
    {
        public static string Generate(Guid productId, string fileName)
        {
            string uploadedFileExtension = Path.GetExtension(fileName);
            string fileKey = Path.Combine($@"product/{productId}/{Guid.NewGuid()}{uploadedFileExtension}");
            return fileKey;
        }
    }
}
