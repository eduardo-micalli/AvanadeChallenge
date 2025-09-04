using CandidateApi.Data;
using CandidateApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace CandidateApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly ILogger<ProductsController> _logger;
        public ProductsController(ApplicationDbContext db,
        ILogger<ProductsController> logger)
        {
            _db = db;
            _logger = logger;
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            _logger.LogInformation("Fetching all products");
            var items = await _db.Products.AsNoTracking().ToListAsync();
            return Ok(items);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] ProductCreateRequest req)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model for product creation:{@Errors}", ModelState);
            return ValidationProblem(ModelState);
            }
            var entity = new Product
            {
                Name = req.Name,
                Price = req.Price,
                Description = req.Description
            };
            _db.Products.Add(entity);
            await _db.SaveChangesAsync();
            _logger.LogInformation("Product {ProductId} created by {User}",
            entity.Id, User.Identity?.Name);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id },
            entity);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var p = await _db.Products.FindAsync(id);
            return p is null ? NotFound() : Ok(p);
        }
    }
}