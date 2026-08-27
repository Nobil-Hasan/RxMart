using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using RxMartBd.Core.Entities;
using RxMartBd.Core.Interfaces;
using RxMartBd.Services.DTOs;

namespace RxMartBd.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IGenericRepository<User> _userRepo;
        private readonly IMapper _mapper;

        // Inject the mapper into the constructor
        public UsersController(IGenericRepository<User> userRepo, IMapper mapper)
        {
            _userRepo = userRepo;
            _mapper = mapper;
        }

        // 1. GET ALL: api/users
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userRepo.ListAllAsync();

            // MAGIC: Convert entity list to DTO list in one line
            var usersDto = _mapper.Map<IReadOnlyList<UserDto>>(users);

            return Ok(usersDto);
        }

        // 2. GET BY ID: api/users/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);

            if (user == null) return NotFound();

            // MAGIC: Convert single entity to DTO
            return Ok(_mapper.Map<UserDto>(user));
        }

        // 3. CREATE: api/users
        [HttpPost]
        public async Task<IActionResult> CreateUser(UserCreateDto createDto)
        {
            // MAGIC: Map DTO to Entity
            var newUser = _mapper.Map<User>(createDto);

            // MANUAL FIX: AutoMapper doesn't know "Password" goes into "PasswordHash"
            newUser.PasswordHash = createDto.Password; // TODO: Add BCrypt later

            var createdUser = await _userRepo.AddAsync(newUser);

            // MAGIC: Map Entity back to safe DTO
            var createdDto = _mapper.Map<UserDto>(createdUser);

            return CreatedAtAction(nameof(GetUser), new { id = createdUser.Id }, createdDto);
        }

        // 4. UPDATE: api/users/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, UserUpdateDto updateDto)
        {
            var existingUser = await _userRepo.GetByIdAsync(id);
            if (existingUser == null) return NotFound();

            // MAGIC: Overwrite existing properties with DTO properties
            _mapper.Map(updateDto, existingUser);

            await _userRepo.UpdateAsync(existingUser);

            return NoContent();
        }

        // 5. DELETE: api/users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _userRepo.GetByIdAsync(id);
            if (user == null) return NotFound();

            await _userRepo.DeleteAsync(user);

            return NoContent();
        }
    }
}