using Microsoft.AspNetCore.Mvc;
using User.Management.Service.Application.DtoModels;

namespace User.Management.Service.WebApi.Controllers
{
    [ApiController]
    [Route("api/user")]
    public class UserController : ControllerBase
    {
        public UserController()
        {
            
        }

        [HttpPost("first-time-profile-update")]
        public async Task<IActionResult> FirstTimeUpdate([FromBody] FirstTimeUpdateDto firstTimeUpdateDto,CancellationToken ct)
        {
            return Ok();
        }
        [HttpGet("getprofile")]
        public async Task GetUserProfile()
        {

        }
    }
}
