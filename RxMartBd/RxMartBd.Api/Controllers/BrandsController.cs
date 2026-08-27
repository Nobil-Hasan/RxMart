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
    public class BrandsController : ControllerBase
    {
        private readonly IGenericRepository<Brand> _brandRepo;
        private readonly IMapper _mapper;

        public BrandsController(IGenericRepository<Brand> brandRepo, IMapper mapper)
        {
            _brandRepo = brandRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetBrands()
        {
            var brands = await _brandRepo.ListAllAsync();
            return Ok(_mapper.Map<IReadOnlyList<BrandDto>>(brands));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrand(int id)
        {
            var brand = await _brandRepo.GetByIdAsync(id);
            if (brand == null) return NotFound();
            return Ok(_mapper.Map<BrandDto>(brand));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateBrand([FromBody] BrandCreateDto createDto)
        {
            var brand = _mapper.Map<Brand>(createDto);
            var createdBrand = await _brandRepo.AddAsync(brand);
            var brandDto = _mapper.Map<BrandDto>(createdBrand);
            return CreatedAtAction(nameof(GetBrand), new { id = brandDto.Id }, brandDto);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateBrand(int id, [FromBody] BrandUpdateDto updateDto)
        {
            var brand = await _brandRepo.GetByIdAsync(id);
            if (brand == null) return NotFound();
            _mapper.Map(updateDto, brand);
            await _brandRepo.UpdateAsync(brand);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteBrand(int id)
        {
            var brand = await _brandRepo.GetByIdAsync(id);
            if (brand == null) return NotFound();
            await _brandRepo.DeleteAsync(brand);
            return NoContent();
        }
    }
}