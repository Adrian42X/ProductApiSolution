using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        //Gets all products
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] PagedRequest request)
        {
            var products = await _productService.GetPagedAsync(request);
            return Ok(products);
        }

        //Gets a product by ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            return Ok(product);
        }

        //Creates a new product
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto)
        {
            var createdBy = User.Identity?.Name ?? "system";
            var product = await _productService.CreateAsync(dto, createdBy);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        //Updates an existing product
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            var modifiedBy = User.Identity?.Name ?? "system";
            var product = await _productService.UpdateAsync(id, dto, modifiedBy);
            return Ok(product);
        }

        ///Delte product
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productService.DeleteAsync(id);
            return NoContent();
        }

        //Gets all items belonging to a product
        [HttpGet("{id:int}/items")]
        public async Task<IActionResult> GetItems(int id, [FromServices] IItemService itemService)
        {
            var items = await itemService.GetByProductIdAsync(id);
            return Ok(items);
        }
    }
}
