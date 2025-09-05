using DotNetTrainingBatch2.DISample.BL;
using DotNetTrainingBatch2.DISample.Database.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DotNetTrainingBatch2.DISample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductV2Controller : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductV2Controller(ProductService productService)
        {
            this._productService = productService;
        }

        [HttpGet("{pageNo}/{pageSize}")]
        public IActionResult GetProducts(int pageNo, int pageSize)
        {
            var result = _productService.GetProducts(pageNo, pageSize);
            return Ok(result);

        }

        [HttpGet("list/{pageNo}/{pageSize}")]
        public async Task<IActionResult> GetProductsAsync(int pageNo, int pageSize)
        {
            var result =await _productService.GetProductsAsync(pageNo, pageSize);
            return Ok(result);

        }

        [HttpPost]
        public async Task<IActionResult> CreateProductAsync(TblProduct product)
        {
            if(product is null)
            {
                return BadRequest("Product cannot be null.");
            }
            var result = await _productService.AddProductAsync(product);
            return Ok(result);

        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateProductAsync(int id,TblProduct product)
        {
            if (id == 0)
            {
                return BadRequest("Invalid product Id.");
            }
            product.ProductId = id;
            var result = await _productService.UpdateProductAsync(product);
            return Ok(result);

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProductAsync(int id, TblProduct product)
        {
            if (id == 0)
            {
                return BadRequest("Invalid product Id.");
            }
            product.ProductId = id;
            var result = await _productService.DeleteProductAsync(id);
            return Ok(result);

        }
    }
}
