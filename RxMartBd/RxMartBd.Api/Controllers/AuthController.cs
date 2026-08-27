using Microsoft.AspNetCore.Mvc;
using RxMartBd.Services.DTOs;
using RxMartBd.Services.Interfaces;
using System;
using System.Threading.Tasks;

namespace RxMartBd.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                // This calls the logic we wrote with AutoMapper and BCrypt
                var result = await _authService.RegisterAsync(registerDto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                // If they use a duplicate email/phone, the service throws an error here
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await _authService.LoginAsync(loginDto);

            if (result == null)
            {
                // BCrypt failed or user doesn't exist
                return Unauthorized(new { Message = "Invalid phone/email or password." });
            }

            // Success! Return the Token and User Info
            return Ok(result);
        }

        // --- NEW: FORGOT PASSWORD ENDPOINT ---
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);

            // Always return Ok for security (prevents email enumeration attacks)
            return Ok(new { Message = "If an account with that email exists, a password reset link has been sent." });
        }

        // --- NEW: RESET PASSWORD ENDPOINT ---
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);

            if (!result)
            {
                return BadRequest(new { Message = "Invalid or expired token." });
            }

            return Ok(new { Message = "Password has been successfully reset. You can now log in." });
        }
    }
}