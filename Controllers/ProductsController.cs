using BackendApier.Data;
using BackendApier.Models;
using BackendApier.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendApier.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/products
        // GET: /api/products?slug=some-slug
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts([FromQuery] string? slug)
        {
            List<Product> products;

            if (string.IsNullOrEmpty(slug))
            {
                products = await _context.Products
                    .Include(p => p.Categories)
                    .ToListAsync();
            }
            else
            {
                products = await _context.Products
                    .Include(p => p.Categories)
                    .Where(p => p.UrlSlug == slug)
                    .ToListAsync();
            }

            // Convert to DTOs
            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Image = p.Image,
                UrlSlug = p.UrlSlug,
                Categories = p.Categories.Select(c => new CategoryListItemDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    UrlSlug = c.UrlSlug
                }).ToList()
            }).ToList();

            return productDtos;
        }

        // GET: /api/products/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _context.Products
                .Include(p => p.Categories)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
                return NotFound();

            // Convert to DTO
            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Image = product.Image,
                UrlSlug = product.UrlSlug,
                Categories = product.Categories.Select(c => new CategoryListItemDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    UrlSlug = c.UrlSlug
                }).ToList()
            };

            return productDto;
        }

        // POST: /api/products
        [HttpPost]
        public async Task<ActionResult<ProductDto>> PostProduct(ProductCreateDto productDto)
        {
            // Create the product
            var product = new Product
            {
                Name = productDto.Name,
                Description = productDto.Description,
                Price = productDto.Price,
                Image = productDto.Image,
                UrlSlug = productDto.UrlSlug
            };

            // If categories were provided, find them and add to product
            if (productDto.Categories != null && productDto.Categories.Any())
            {
                var categories = await _context.Categories
                    .Where(c => productDto.Categories.Contains(c.Id))
                    .ToListAsync();

                product.Categories = categories;
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Load categories for response
            await _context.Entry(product).Collection(p => p.Categories).LoadAsync();

            // Convert to DTO for response
            var responseDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Image = product.Image,
                UrlSlug = product.UrlSlug,
                Categories = product.Categories.Select(c => new CategoryListItemDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    UrlSlug = c.UrlSlug
                }).ToList()
            };

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, responseDto);
        }

        // DELETE: /api/products/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
