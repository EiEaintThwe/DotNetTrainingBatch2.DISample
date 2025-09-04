using DotNetTrainingBatch2.DISample.BL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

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
    }
}
