using System.Globalization;
using System.Net.Mime;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using MyApp.Dto.Login;

namespace MyApp.Namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class Login : ControllerBase
    {
        [HttpPost("{userName}/{audienceId}")]
        [Consumes(MediaTypeNames.Application.Json)]
        public IActionResult Authenticate(string userName, int audienceId, [FromBody] LoginRequestDto userDto)
        {
        // Check for malformed request
        if (string.IsNullOrEmpty(userName) || audienceId < 0 || userDto == null)
        {
            return BadRequest(new { message = "Malformed Request" });
        }

        // Log the userDto to verify it contains data
        Console.WriteLine($"Return Token:");

        LoginResponseDto loginResponseDto = new LoginResponseDto(); // TODO: Return Token after checking user credentials


        return Ok(loginResponseDto); 
}

        [HttpDelete("{userName}/{audienceId}")]
        public IActionResult LogOut(string userName, int audienceId)
        {
            if (string.IsNullOrEmpty(userName) || int.IsNegative(audienceId))
            {
                return BadRequest(new { message = "Malformed Request" });
            }
            // TODO: Logout Actions
            Console.WriteLine("Logout");
            return Ok(new { });
        }
        [HttpGet("{userName}/{audienceId}")]
        public IActionResult LoginStatus(string userName, int audienceId)
        {
            if (string.IsNullOrEmpty(userName) || int.IsNegative(audienceId))
            {
                return BadRequest(new { message = "Malformed Request" });
            }
            // TODO: Get Logins session status
            return Ok(new {});
        }

        [HttpPatch("{userName}/{audienceId}")]
        public IActionResult GetNewAuthToken(string userName, int audienceId)
        {
            // TODO: After check of RefreschToken send new valid Auth Token
            return Ok();
        }
    }
}
