using Microsoft.AspNetCore.Mvc;
using SkinCareBooking.Models;
using SkinCareBooking.Services;

namespace SkinCareBooking.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly UserService _userService;
        public UserController(UserService userService)
        {
            _userService = userService;
        }
        [HttpGet]
        public async Task<IEnumerable<User>> getAllUser()
        {
            return await _userService.GetAllUsers();
        }
        [HttpPost]
        public async Task<IActionResult> createUser([FromBody] User user)
        {
            if (!ModelState.IsValid) 
                return BadRequest(ModelState); 
            var result = await _userService.AddUser(user); 
            if (!result.Success) 
                return Conflict(new { message = result.Message }); // HTTP 409
            return Ok(new { message = result.Message });
        }
    }
}
