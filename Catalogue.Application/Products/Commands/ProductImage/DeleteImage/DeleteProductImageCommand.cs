namespace Catalogue.Application.Products.Commands.ProductImage.DeleteImage
{
    public sealed record DeleteProductImageCommand(Guid ProductId, Guid ImageId)
    {}
}
