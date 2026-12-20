using Application.Models.Identity;
using HR.LeaveManagement.Application.Contracts.Identity;
using HR.LeaveManagement.Application.Models;
using HR.LeaveManagement.Application.Models.Identity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HR.LeaveManagement.API.Controllers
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
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(AuthRequest request)
        {
            var result = await _authService.Login(request);
            if (!result.IsSuccess)
                return Ok(new AuthResponse { Id = string.Empty });
            return Ok(result.Data);
        }

        [HttpPost("Register")]
        public async Task<ActionResult<RegistrationResponse>> Register(RegistrationRequest request)
        {
            var result = await _authService.Register(request);
            if (!result.IsSuccess)
            {
                // Same problem-details shape as the other API errors, so the UI can show the reason.
                return BadRequest(new ProblemDetails
                {
                    Title = "Registration failed",
                    Detail = result.ErrorMessage,
                    Status = StatusCodes.Status400BadRequest
                });
            }

            return Ok(result.Data);
        }
    }
}
