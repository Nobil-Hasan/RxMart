using System;
using System.Linq;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using RxMartBd.Core.Entities;
using RxMartBd.Core.Interfaces;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;

namespace RxMartBd.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly IGenericRepository<User> _userRepo;
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;

        public AuthService(IGenericRepository<User> userRepo, IMapper mapper, IConfiguration config, IEmailService emailService)
        {
            _userRepo = userRepo;
            _mapper = mapper;
            _config = config;
            _emailService = emailService;
        }

        public async Task<AuthResponseDto?> RegisterAsync(RegisterDto registerDto)
        {
            // 1. Check for duplicates 
            var existingUsers = await _userRepo.ListAllAsync();
            if (existingUsers.Any(u => u.Email == registerDto.Email || u.Phone == registerDto.Phone))
            {
                throw new Exception("A user with this Email or Phone already exists.");
            }

            // 2. Map DTO to Entity automatically
            var user = _mapper.Map<User>(registerDto);

            // 3. SECURE THE PASSWORD
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            // 4. Save to Database
            var createdUser = await _userRepo.AddAsync(user);

            // 4.5 Send the beautiful welcome email 
            try
            {
                await _emailService.SendWelcomeEmailAsync(createdUser.Email, registerDto.FullName);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"\n\n=== MAILKIT ERROR ===\nFailed to send welcome email: {ex.Message}\n=====================\n\n");
            }

            // 5. Generate the JWT Token
            var token = GenerateJwtToken(createdUser);

            // 6. Map back to safe DTO and attach token
            var response = _mapper.Map<AuthResponseDto>(createdUser);
            response.Token = token;

            return response;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            // 1. Find User by Phone OR Email
            var users = await _userRepo.ListAllAsync();
            var user = users.FirstOrDefault(u =>
                u.Email == loginDto.PhoneOrEmail ||
                u.Phone == loginDto.PhoneOrEmail);

            // 2. Verify BCrypt Hash
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                return null; // Unauthorized
            }

            // 3. Generate Token and Response
            var token = GenerateJwtToken(user);
            var response = _mapper.Map<AuthResponseDto>(user);
            response.Token = token;

            return response;
        }

        // --- NEW: FORGOT PASSWORD LOGIC ---
        public async Task<bool> ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            var users = await _userRepo.ListAllAsync();
            var user = users.FirstOrDefault(u => u.Email == dto.Email);

            // To prevent hackers from guessing emails, we pretend it worked even if the user isn't found
            if (user == null)
            {
                return true;
            }

            // 1. Generate a secure, random reset token (Guid without dashes)
            var resetToken = Guid.NewGuid().ToString("N");

            // 2. Hijack the OTP fields to store the token and set expiration to 15 mins
            user.OtpCode = resetToken;
            user.OtpExpiresAt = DateTime.UtcNow.AddMinutes(15);

            // 3. Update the user in the database
            await _userRepo.UpdateAsync(user);

            // 4. Construct the precise frontend link
            var resetLink = $"http://localhost:4200/reset-password?email={user.Email}&token={resetToken}";

            // 5. Send the email
            try
            {
                await _emailService.SendPasswordResetEmailAsync(user.Email, resetLink);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"\n\n=== MAILKIT ERROR ===\nFailed to send reset email: {ex.Message}\n=====================\n\n");
            }

            return true;
        }

        // --- NEW: RESET PASSWORD LOGIC ---
        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var users = await _userRepo.ListAllAsync();
            var user = users.FirstOrDefault(u => u.Email == dto.Email);

            // 1. Verify user exists, token matches, and token hasn't expired yet
            if (user == null || user.OtpCode != dto.Token || user.OtpExpiresAt < DateTime.UtcNow)
            {
                return false;
            }

            // 2. Hash the brand new password
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            // 3. Clear the token so it can never be reused
            user.OtpCode = string.Empty;

            // Set expiration to the past to safely neutralize the timer
            user.OtpExpiresAt = DateTime.UtcNow.AddDays(-1);

            // 4. Update the user in the database
            await _userRepo.UpdateAsync(user);

            return true;
        }

        // --- THE JWT ENGINE ---
        private string GenerateJwtToken(User user)
        {
            var secretKey = _config["JwtSettings:SecretKey"];
            if (string.IsNullOrEmpty(secretKey) || secretKey.Length < 32)
            {
                throw new Exception("JWT Secret Key is missing or too short! Must be at least 32 characters.");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("Phone", user.Phone)
            };

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}