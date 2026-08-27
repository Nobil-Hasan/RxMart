using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxMartBd.Core.Entities;
using RxMartBd.Core.Interfaces;
using RxMartBd.Services.DTOs;

namespace RxMartBd.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly IGenericRepository<Category> _categoryRepo;
        private readonly IMapper _mapper;

        public CategoriesController(IGenericRepository<Category> categoryRepo, IMapper mapper)
        {
            _categoryRepo = categoryRepo;
            _mapper = mapper;
        }

        // GET: api/Categories (Public - Anyone can view the catalog)
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            // 1. Fetch ALL categories from the database into EF's tracked memory
            var allCategories = await _categoryRepo.ListAllAsync();

            // --- FIXED: We no longer strip out the subcategories. 
            // We map and return the entire flat list so Angular can easily filter them!
            // Note: EF's memory tracking will STILL populate the 'SubCategories' 
            // properties automatically for UI components that need the nested tree (like the Mega Menu).
            var categoryDtos = _mapper.Map<IReadOnlyList<CategoryDto>>(allCategories);

            return Ok(categoryDtos);
        }

        // GET: api/Categories/5 (Public)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound(new { Message = $"Category with ID {id} was not found." });
            }

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(categoryDto);
        }

        // --- NEW ENDPOINT: GET: api/Categories/slug/electronics (Public) ---
        [HttpGet("slug/{slug}")]
        public async Task<IActionResult> GetCategoryBySlug(string slug)
        {
            // We use ListAllAsync here to match your current pattern
            var allCategories = await _categoryRepo.ListAllAsync();

            var category = allCategories.FirstOrDefault(c =>
                string.Equals(c.Slug, slug, StringComparison.OrdinalIgnoreCase));

            if (category == null)
            {
                return NotFound(new { Message = $"Category with slug '{slug}' was not found." });
            }

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(categoryDto);
        }

        // POST: api/Categories (Secured - Requires a valid JWT token)
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryCreateDto createDto)
        {
            // Map the incoming DTO to your database entity
            var category = _mapper.Map<Category>(createDto);

            // Save it using the generic repository
            var createdCategory = await _categoryRepo.AddAsync(category);

            // Map it back to a safe DTO to return to the user
            var categoryDto = _mapper.Map<CategoryDto>(createdCategory);

            return CreatedAtAction(nameof(GetCategory), new { id = categoryDto.Id }, categoryDto);
        }

        // PUT: api/Categories/5 (Secured)
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateCategory(int id, [FromBody] CategoryUpdateDto updateDto)
        {
            var existingCategory = await _categoryRepo.GetByIdAsync(id);
            if (existingCategory == null)
            {
                return NotFound(new { Message = "Category not found." });
            }

            // AutoMapper magically applies the updates from the DTO to the existing entity
            _mapper.Map(updateDto, existingCategory);

            await _categoryRepo.UpdateAsync(existingCategory);

            return NoContent();
        }

        // DELETE: api/Categories/5 (Secured)
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _categoryRepo.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound(new { Message = "Category not found." });
            }

            await _categoryRepo.DeleteAsync(category);

            return NoContent();
        }
    }
}