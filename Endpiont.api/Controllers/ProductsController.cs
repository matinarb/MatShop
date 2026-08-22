using Endpiont.api.Common;
using Endpiont.api.Requests;
using MatShop.Application.DTO.FileManager;
using MatShop.Application.DTO.Products;
using MatShop.Application.Services.FileManager;
using MatShop.Application.Services.Products;
using MatShop.Application.Utilities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Endpiont.api.Controllers;

[Route("api/[controller]")]
public class ProductsController : BaseController
{
    private readonly IProductService _productService;
    private readonly IFileManager _fileManager;

    public ProductsController(
        IProductService productService,
        IFileManager fileManager)
    {
        _productService = productService;
        _fileManager = fileManager;
    }

    [HttpGet]
    public async Task<ActionResult<OperationResult<BasePagination<ProductDto>>>> GetProducts(
        [FromQuery] int pageId,
        [FromQuery] string? search,
        [FromQuery] Guid? cid)
    {

        var pagination = await _productService.GetProductsByFilter(
            new ProductPaginationParam
            {
                PageId = pageId,
                SearchQuery = search ?? "",
                Take = 10,
                CategoryId = cid
            });

        return ToActionResult(pagination);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OperationResult<ProductDto>>> GetProductById([FromRoute] Guid id)
    {
        var product = await _productService.GetProductById(id);

        return ToActionResult(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperationResult<ProductDto>>> CreateProduct(
        [FromBody] CreateProductDto dto)
    {
        var created = await _productService.CreateProduct(dto);

        if (created.Status == OperationResultStatus.Success && created.Data != null)
        {
            return ToCreatedActionResult(created, nameof(GetProductById), new { id = created.Data.Id });
        }

        return ToActionResult(created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperationResult>> EditProduct(
        [FromRoute] Guid id,
        [FromBody] UpdateProductDto dto)
    {
        var result = await _productService.UpdateProduct(id, dto);


        return ToActionResult(result);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperationResult>> DeleteProduct([FromRoute] Guid id)
    {
        var result = await _productService.DeleteProduct(id);

        return ToActionResult(result);
    }

    [HttpPost("{id:guid}/image")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperationResult>> AddImage(
        [FromRoute] Guid id,
        [FromForm] AddProductImageRequest r)
    {
        if (r.File is null || r.File.Length == 0)
            return BadRequest(OperationResult.BadRequest());

        await using var stream = r.File.OpenReadStream();

        if (!ImageValidation.Validate(stream))
            return BadRequest(OperationResult.BadRequest());

        stream.Position = 0;

        var imageName = await _fileManager.SaveFile(
            new FileDto
            {
                ContentType = r.File.ContentType,
                FileName = r.File.FileName,
                Length = r.File.Length,
                Stream = stream
            },
            Directories.ProductImg);

        var result = await _productService.AddImage(
            new AddProductImageDto
            {
                ImageName = imageName,
                ProductId = id
            });

        return ToActionResult(result);
    }

    [HttpDelete("image/{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperationResult>> RemoveImage([FromRoute] Guid id)
    {
        var result = await _productService.RemoveImage(id);
        

        return ToActionResult(result);
    }

    [HttpPost("special")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperationResult>> AddSpecial([FromBody] AddSpecialDto dto)
    {
        var result = await _productService.AddSpecial(dto);

        return ToActionResult(result);
    }

    [HttpPut("special/{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperationResult>> UpdateSpecial([FromRoute] Guid id, [FromBody] UpdateSpecialDto dto)
    {
        var result = await _productService.UpdateSpecial(id, dto);
        return ToActionResult(result);
    }

    [HttpDelete("special/{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OperationResult>> DeleteSpecial([FromRoute] Guid id)
    {
        var result = await _productService.DeleteSpecial(id);
        return ToActionResult(result);
    }
}

