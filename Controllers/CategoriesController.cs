using BackendApier.Data;
using BackendApier.Models;
using BackendApier.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BackendApier.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /api/categories
        // GET: /api/categories?slug=some-slug
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories([FromQuery] string? slug)
        {
            List<Category> categories;

            if (string.IsNullOrEmpty(slug))
            {
                categories = await _context.Categories
                    .Include(c => c.Products)
                    .ToListAsync();
            }
            else
            {
                categories = await _context.Categories
                    .Include(c => c.Products)
                    .Where(c => c.UrlSlug == slug)
                    .ToListAsync();
            }

            // Convert to DTOs
            var categoryDtos = categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Image = c.Image,
                UrlSlug = c.UrlSlug,
                Products = c.Products.Select(p => new ProductListItemDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Image = p.Image,
                    UrlSlug = p.UrlSlug
                }).ToList()
            }).ToList();

            return categoryDtos;
        }

        // GET: /api/categories/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null)
                return NotFound();

            // Convert to DTO
            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Image = category.Image,
                UrlSlug = category.UrlSlug,
                Products = category.Products.Select(p => new ProductListItemDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Image = p.Image,
                    UrlSlug = p.UrlSlug
                }).ToList()
            };

            return categoryDto;
        }

        // POST: /api/categories
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> PostCategory(CategoryCreateDto categoryDto)
        {
            var category = new Category
            {
                Name = categoryDto.Name,
                Image = categoryDto.Image,
                UrlSlug = categoryDto.UrlSlug
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Convert to DTO for response
            var responseDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Image = category.Image,
                UrlSlug = category.UrlSlug,
                Products = new List<ProductListItemDto>()
            };

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, responseDto);
        }

        // DELETE: /api/categories/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
                return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
