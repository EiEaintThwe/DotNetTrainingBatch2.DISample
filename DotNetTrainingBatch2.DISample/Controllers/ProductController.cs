using DotNetTrainingBatch2.DISample.Database.AppDbContextModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DotNetTrainingBatch2.DISample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _configuration;

       
        public ProductController(AppDbContext db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var product = _db.TblProducts.ToList();
            return Ok(product);
        }

        [HttpGet("GetConnectionString")]
        public IActionResult GetConnectionString()
        {
            return Ok(_configuration.GetConnectionString("DbConnection"));
        }
    }
}
