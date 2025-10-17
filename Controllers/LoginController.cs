using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace FishingApiUniProject.Controllers
{
    [Route("api/[controller]")] 
    [ApiController]
    public class LoginController : Controller
    {
        private static List<LoginRequest> _logins = new List<LoginRequest>();

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrEmpty(request.Fullname) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Username and Password required.");

            _logins.Add(request); // əvvəlkiləri saxla
            return Ok(_logins);  // bütün username/password-ləri qaytar
        }
    }
    public class LoginRequest
    {
        public string Fullname { get; set; }
        public string Password { get; set; }
    }
}
