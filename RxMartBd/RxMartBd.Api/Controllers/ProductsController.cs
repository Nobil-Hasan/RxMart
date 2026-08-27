using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxMartBd.Core.Entities;
using RxMartBd.Core.Interfaces;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IMapper _mapper;
        private readonly IProductService _productService;

        public ProductsController(
            IGenericRepository<Product> productRepo,
            IMapper mapper,
            IProductService productService)
        {
            _productRepo = productRepo;
            _mapper = mapper;
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var productDtos = await _productService.GetAllProductsAsync();
            return Ok(productDtos);
        }

        [HttpGet("latest")]
        public async Task<IActionResult> GetLatestProducts()
        {
            var allProducts = await _productRepo.ListAllAsync();
            var latestProducts = allProducts.OrderByDescending(p => p.Id).Take(8).ToList();
            var productDtos = _mapper.Map<IReadOnlyList<ProductDto>>(latestProducts);
            return Ok(productDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProduct(int id)
        {
            var productDto = await _productService.GetProductByIdAsync(id);

            if (productDto == null)
            {
                return NotFound(new { Message = "Product not found." });
            }

            return Ok(productDto);
        }

        // --- CLEANED: No more heavy object wrapping! Just passing the raw array to Angular ---
        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] string q)
        {
            // 1. Call the highly optimized database query via the service layer
            var searchResults = await _productService.SearchProductsAsync(q);

            // 2. Pass the raw array directly to the frontend for filtering!
            return Ok(searchResults);
        }

        [HttpGet("{id}/similar")]
        public async Task<IActionResult> GetSimilarProducts(int id, [FromQuery] int categoryId)
        {
            var similarProducts = await _productService.GetSimilarProductsAsync(id, categoryId);
            return Ok(similarProducts);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateProduct([FromBody] ProductCreateDto createDto)
        {
            var product = _mapper.Map<Product>(createDto);
            var createdProduct = await _productRepo.AddAsync(product);
            var productDto = _mapper.Map<ProductDto>(createdProduct);

            return CreatedAtAction(nameof(GetProduct), new { id = productDto.Id }, productDto);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductUpdateDto updateDto)
        {
            var existingProduct = await _productRepo.GetByIdAsync(id);
            if (existingProduct == null)
            {
                return NotFound(new { Message = "Product not found." });
            }

            _mapper.Map(updateDto, existingProduct);
            await _productRepo.UpdateAsync(existingProduct);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound(new { Message = "Product not found." });
            }

            await _productRepo.DeleteAsync(product);
            return NoContent();
        }
    }
}