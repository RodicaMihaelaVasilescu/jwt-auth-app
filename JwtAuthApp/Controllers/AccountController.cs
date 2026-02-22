using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using JwtAuthApp.Models;
using JwtAuthApp.Services;

namespace JwtAuthApp.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly JwtService _jwtService;

        public AccountController(JwtService jwtService) =>
            _jwtService = jwtService;

        [AllowAnonymous]
        [HttpPost]
        [ActionName("Login")]
        public async Task<ActionResult<LoginResponseModel>> Login(LoginRequestModel request)
        {
            var result = await _jwtService.Authenticate(request);
            if (result is null)
                return Unauthorized();

            return result;
        }

        [AllowAnonymous]
        [HttpPost]
        [ActionName("Register")]
        public async Task<ActionResult<LoginResponseModel>> Register(LoginRequestModel request)
        {
            var result = await _jwtService.Register(request);

            if (result is false)
                return BadRequest("Username already exists or invalid input.");

            return Ok(result);
        }
    }
}
