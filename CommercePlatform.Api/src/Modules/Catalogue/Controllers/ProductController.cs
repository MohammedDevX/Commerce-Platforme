using Catalogue.Application.Common.Models;
using Catalogue.Application.Products.Commands.Activate;
using Catalogue.Application.Products.Commands.Create;
using Catalogue.Application.Products.Commands.Desactivate;
using Catalogue.Application.Products.Commands.ProductImage.AddImage;
using Catalogue.Application.Products.Commands.ProductImage.SetPrimaryImage;
using Catalogue.Application.Products.Commands.Update;
using Catalogue.Application.Products.Queries.GetProductById;
using Catalogue.Application.Products.Queries.GetProducts;
using CommercePlatform.Api.src.Modules.Catalogue.Dtos.Requests.Products;
using Microsoft.AspNetCore.Mvc;

namespace CommercePlatform.Api.src.Modules.Catalogue.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly GetProductsHandler _getProductsHandler;
        private readonly SetPrimaryImageHandler _setPrimaryImageHandler;
        private readonly GetProductByIdHandler _getProductByIdHandler;
        private readonly CreateProductHandler _createProductHandler;
        private readonly UpdateProductHandler _updateProductHandler;
        private readonly DesactivateProductHandler _desactivateProductHandler;
        private readonly ActivateProductHandler _activateProductHandler;

        public ProductController(
            GetProductsHandler getProductsHandler,
            AddProductImageHandler uploadImageHandler,
            SetPrimaryImageHandler setPrimaryImageHandler,
            GetProductByIdHandler getProductByIdHandler,
            CreateProductHandler createProductHandler,
            UpdateProductHandler updateProductHandler,
            DesactivateProductHandler desactivateProductHandler,
            ActivateProductHandler activateProductHandler)
        {
            _getProductsHandler = getProductsHandler;
            _setPrimaryImageHandler = setPrimaryImageHandler;
            _getProductByIdHandler = getProductByIdHandler;
            _createProductHandler = createProductHandler;
            _updateProductHandler = updateProductHandler;
            _desactivateProductHandler = desactivateProductHandler;
            _activateProductHandler = activateProductHandler;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDetailsDto>> GetProductById(Guid id, CancellationToken ct)
        {
            var query = new GetProductByIdQuery(id);
            var result = await _getProductByIdHandler.Handle(query, ct);

            return result.Match<ActionResult>(
                product => Ok(product),
                err => NotFound(new { err.Code, err.Message }));
        }

        [HttpGet]
        public async Task<ActionResult<PageResult<ProductListItemDto>>> GetProducts(
            [FromQuery] GetProductsQuery query,
            CancellationToken ct)
        {
            var result = await _getProductsHandler.Handle(query, ct);

            return result.Match<ActionResult>(
                products => Ok(products),
                err => BadRequest(new { err.Code, err.Message }));
        }

        [HttpPost]
        public async Task<ActionResult<CreateProductResponseDto>> CreateProduct(CreateProductRequestDto dto, CancellationToken ct)
        {
            var command = new CreateProductCommand(dto.CompanyId, dto.Name, dto.Description, dto.BrandId);
            var result = await _createProductHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                product => CreatedAtAction(nameof(GetProductById), new { product.Id }, product),
                err => err.Code switch
                {
                    "Company.NotFound" => NotFound(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }

        [HttpPatch("{productId}/primary-image")]
        public async Task<ActionResult> SetPrimaryImage(Guid productId, SetPrimaryImageRequestDto dto, CancellationToken ct)
        {
            var command = new SetPrimaryImageCommand(productId, dto.ImageId);
            var result = await _setPrimaryImageHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                () => NoContent(),
                err => err.Code switch
                {
                    "Product.NotFound" or "ProductImage.NotFound" => NotFound(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(Guid id, UpdateProductRequestDto dto, CancellationToken ct)
        {
            var command = new UpdateProductCommand(id, dto.CompanyId, dto.Name, dto.Description, dto.BrandId);
            var result = await _updateProductHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                () => NoContent(),
                err => err.Code switch
                {
                    "Product.NotFound" or "Company.NotFound" => NotFound(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }

        [HttpPatch("{id}/deactivate")]
        public async Task<ActionResult> DesactivateProduct(Guid id, CancellationToken ct)
        {
            var command = new DesactivateProductCommand(id);
            var result = await _desactivateProductHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                () => NoContent(),
                err => err.Code switch
                {
                    "Product.NotFound" => NotFound(new { err.Code, err.Message }),
                    "Product.AlreadyInactive" => Conflict(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }

        [HttpPatch("{id}/activate")]
        public async Task<ActionResult> ActivateProduct(Guid id, CancellationToken ct)
        {
            var command = new ActivateProductCommand(id);
            var result = await _activateProductHandler.Handle(command, ct);

            return result.Match<ActionResult>(
                () => NoContent(),
                err => err.Code switch
                {
                    "Product.NotFound" => NotFound(new { err.Code, err.Message }),
                    "Product.AlreadyActivated" => Conflict(new { err.Code, err.Message }),
                    _ => BadRequest(new { err.Code, err.Message })
                });
        }
    }
}
