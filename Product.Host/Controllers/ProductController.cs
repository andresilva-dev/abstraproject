using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product.Domain;
using Product.Manager.DTOs;
using Product.Manager.Interface;

namespace Product.Host.Controllers
{
    [ApiController]
    [Route("api/products")]
    [Authorize(Roles = nameof(UserRole.User))]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(CancellationToken cancellationToken)
        {
            var products = await _productService.GetAllAsync(cancellationToken);
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken cancellationToken)
        {
            var product = await _productService.GetByIdAsync(id, cancellationToken);
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            await _productService.DeleteAsync(id, cancellationToken);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductResponse>> Update(int id, [FromBody] ProductRequest productRequest, CancellationToken cancellationToken)
        {
            var product = await _productService.UpdateAsync(id, productRequest, cancellationToken);
            return Ok(product);
        }

        [HttpPost]
        public async Task<ActionResult<int>> Add([FromBody] ProductRequest productRequest, CancellationToken cancellationToken)
        {
            var id = await _productService.AddAsync(productRequest, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id }, new { id });
        }
    }
}

