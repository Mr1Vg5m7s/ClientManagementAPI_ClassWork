using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ClientManagementAPI.Interfaces;
using ClientManagementAPI.DTO.ProductDTO;

namespace ClientManagementAPI.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _productService.DeleteAsync(id);

            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            var product = await _productService.CreateAsync(dto);

            if (product == null)
            {
                return BadRequest("Product could not be created");
            }

            return CreatedAtAction(nameof(GetById),new { id = product.Id },product);
        }
        as
    }
}
