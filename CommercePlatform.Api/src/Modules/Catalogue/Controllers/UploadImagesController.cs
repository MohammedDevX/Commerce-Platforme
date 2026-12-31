using Catalogue.Application.Products.Commands.ProductImage.AddImage;
using Catalogue.Application.Products.Commands.ProductImage.DeleteImage;
using Catalogue.Application.Products.Queries.ProductImage.GetProductImage;
using CommercePlatform.Api.src.Modules.Catalogue.Dtos.Requests.Uploads;
using Microsoft.AspNetCore.Mvc;

namespace CommercePlatform.Api.src.Modules.Catalogue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UploadImagesController : ControllerBase
    {
        private readonly AddProductImageHandler _uploadImageHandler;
        private readonly DeleteProductImageHandler _deleteImageHandler;
        private readonly GetProductImageByIdHandler _getProductImageHandler;

        public UploadImagesController(
            AddProductImageHandler uploadImageHandler,
            DeleteProductImageHandler deleteImageHandler,
            GetProductImageByIdHandler getProductImageHandler)
        {
            _uploadImageHandler = uploadImageHandler;
            _deleteImageHandler = deleteImageHandler;
            _getProductImageHandler = getProductImageHandler;
        }

        [HttpPost("{id}")]
        public async Task<ActionResult> UploadImage(
            Guid id,
            [FromForm] UploadImageRequestDto request,
            CancellationToken ct)
        {
            await using Stream content = request.File.OpenReadStream();
            var command = new AddProductImageCommand(
                id,
                content,
                request.File.FileName,
                request.File.ContentType,
                request.File.Length
            );

            var result = await _uploadImageHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                () => Ok(),
                err => err.Code switch
                {
                    "Product.NotFound" => NotFound(new { err.Code, err.Message }),
                    "Product.Images.MaxReached" => Conflict(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<string>> Get(Guid id, CancellationToken ct)
        {
            var request = new GetProductImageByIdRequest(id);
            var result = await _getProductImageHandler.HandleAsync(request, ct);

            return result.Match<ActionResult>(
                url => Ok(url),
                err => err.Code switch
                {
                    "ProductImage.NotFound" => NotFound(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id, [FromQuery] DeleteFileRequestDto dto, CancellationToken ct)
        {
            var command = new DeleteProductImageCommand(id, dto.ImageId);
            var result = await _deleteImageHandler.HandleAsync(command, ct);

            return result.Match<ActionResult>(
                () => NoContent(),
                err => err.Code switch
                {
                    "Product.NotFound" or "ProductImage.NotFound" => NotFound(new { err.Code, err.Message }),
                    "ProductImage.PrimaryCannotBeDeleted" => Conflict(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }
    }
}
