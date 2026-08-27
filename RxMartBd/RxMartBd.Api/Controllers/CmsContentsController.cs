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
    public class CmsContentsController : ControllerBase
    {
        private readonly IGenericRepository<CmsContent> _cmsRepo;
        private readonly IMapper _mapper;

        public CmsContentsController(IGenericRepository<CmsContent> cmsRepo, IMapper mapper)
        {
            _cmsRepo = cmsRepo;
            _mapper = mapper;
        }

        // GET: api/CmsContents (Public - Angular fetches this for the Home Page)
        [HttpGet]
        public async Task<IActionResult> GetCmsContents()
        {
            var contents = await _cmsRepo.ListAllAsync();
            return Ok(_mapper.Map<IReadOnlyList<CmsContentDto>>(contents));
        }

        // GET: api/CmsContents/5 (Public)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCmsContent(int id)
        {
            var content = await _cmsRepo.GetByIdAsync(id);
            if (content == null) return NotFound();
            return Ok(_mapper.Map<CmsContentDto>(content));
        }

        // POST: api/CmsContents (Secured!)
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateCmsContent([FromBody] CmsContentCreateDto createDto)
        {
            var content = _mapper.Map<CmsContent>(createDto);
            var createdContent = await _cmsRepo.AddAsync(content);
            var dtoToReturn = _mapper.Map<CmsContentDto>(createdContent);

            return CreatedAtAction(nameof(GetCmsContent), new { id = dtoToReturn.Id }, dtoToReturn);
        }

        // PUT: api/CmsContents/5 (Secured!)
        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateCmsContent(int id, [FromBody] CmsContentUpdateDto updateDto)
        {
            var existingContent = await _cmsRepo.GetByIdAsync(id);
            if (existingContent == null) return NotFound();

            _mapper.Map(updateDto, existingContent);
            await _cmsRepo.UpdateAsync(existingContent);

            return NoContent();
        }

        // DELETE: api/CmsContents/5 (Secured!)
        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteCmsContent(int id)
        {
            var existingContent = await _cmsRepo.GetByIdAsync(id);
            if (existingContent == null) return NotFound();

            await _cmsRepo.DeleteAsync(existingContent);
            return NoContent();
        }
    }
}