using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Retail.Auth.Business.IServices;
using Retail.Auth.Models.DTOs;

namespace Retail.Auth.API.Controllers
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
        public async Task<IActionResult> Login(
           LoginRequest request)
        {
            if (request.TenantId <= 0 ||
                string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    message = "TenantId, email and password are required."
                });
            }

            var response = await _authService.LoginAsync(request);

            if (response == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid email or password."
                });
            }

            return Ok(new
            {
                message = "Login successful",
                data = response
            });
        }


        [HttpPost("signup")]
        public async Task<IActionResult> SignUp(
      [FromBody] SignUpRequest request)
        {
         
                var result = await _authService.SignUpAsync(request);

                return StatusCode(
                    StatusCodes.Status201Created,
                    new
                    {
                        success = true,
                        data = result
                    });
        }

        public void Test()
        {
            int c = 10 + 25+45;
        }

        public void Dev11()
        {
            int d = 45;
            int c = 45;
        }

        public void Dev2()
        {
            int d = 3 + 4+7+8;
        }

        public void Dev3()
        {
            int d = 3 + 4 + 7 + 8+7;
        }
        public void Dev33()
        {
            int d = 45;
            int c = 45;
        }
    }
}
