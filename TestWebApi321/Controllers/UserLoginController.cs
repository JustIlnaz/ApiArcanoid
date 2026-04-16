using Microsoft.AspNetCore.Mvc;
using TestWebApi321.Interfaces;
using TestWebApi321.Requests;

namespace TestWebApi321.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
[Route("api/UsersLogins")]
    public class UserLoginController : ControllerBase
    {
        private readonly IUsersLoginsService _userLoginService;

        public UserLoginController(IUsersLoginsService userLoginService)
        {
            _userLoginService = userLoginService;
        }

        [HttpPost]
        [Route("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            return await _userLoginService.LoginAsync(request);
        }

        [HttpGet]
        [Route("getAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            return await _userLoginService.GetAllUsersAsync();
        }

        [HttpPost]
        [Route("createNewUserAndLogin")]
        public async Task<IActionResult> CreateNewUserAndLogin(CreateNewUser newUser)
        {
            return await _userLoginService.CreateNewUserAndLoginAsync(newUser);
        }
    }
}
