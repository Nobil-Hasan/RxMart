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
    public class VendorsController : ControllerBase
    {
        private readonly IGenericRepository<Vendor> _vendorRepo;
        private readonly IMapper _mapper;

        public VendorsController(IGenericRepository<Vendor> vendorRepo, IMapper mapper)
        {
            _vendorRepo = vendorRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetVendors()
        {
            var vendors = await _vendorRepo.ListAllAsync();
            return Ok(_mapper.Map<IReadOnlyList<VendorDto>>(vendors));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetVendor(int id)
        {
            var vendor = await _vendorRepo.GetByIdAsync(id);
            if (vendor == null) return NotFound();
            return Ok(_mapper.Map<VendorDto>(vendor));
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateVendor([FromBody] VendorCreateDto createDto)
        {
            var vendor = _mapper.Map<Vendor>(createDto);
            var createdVendor = await _vendorRepo.AddAsync(vendor);
            var vendorDto = _mapper.Map<VendorDto>(createdVendor);
            return CreatedAtAction(nameof(GetVendor), new { id = vendorDto.Id }, vendorDto);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateVendor(int id, [FromBody] VendorUpdateDto updateDto)
        {
            var vendor = await _vendorRepo.GetByIdAsync(id);
            if (vendor == null) return NotFound();
            _mapper.Map(updateDto, vendor);
            await _vendorRepo.UpdateAsync(vendor);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteVendor(int id)
        {
            var vendor = await _vendorRepo.GetByIdAsync(id);
            if (vendor == null) return NotFound();
            await _vendorRepo.DeleteAsync(vendor);
            return NoContent();
        }
    }
}