using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuthEx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {

        [HttpGet("Admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> WelcomeAdmin()
        {
            return Ok("Welcome Admin");
        }

        [HttpGet("HR")]
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> WelcomeHR()
        {
            return Ok("Welcome HR");
        }

        [HttpGet()]
        public async Task<IActionResult> Welcome()
        {
            return Ok("Welcome");
        }
    }
}
