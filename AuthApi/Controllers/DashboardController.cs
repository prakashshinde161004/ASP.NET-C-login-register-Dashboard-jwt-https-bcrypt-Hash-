using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AuthApi.Data;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public IActionResult Get()
        {
            var userId = int.Parse(User.FindFirst("id").Value);
            var user = UserStore.Users.FirstOrDefault(u => u.Id == userId);

            return Ok(new { message = "Welcome", user });
        }
    }
}
