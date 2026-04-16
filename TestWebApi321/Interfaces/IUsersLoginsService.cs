using Microsoft.AspNetCore.Mvc;
using TestWebApi321.Requests;

namespace TestWebApi321.Interfaces
{
    public interface IUsersLoginsService
    {
        Task<IActionResult> GetAllUsersAsync();
        Task<IActionResult> CreateNewUserAndLoginAsync(CreateNewUser newUser);
        Task<IActionResult> LoginAsync(LoginRequest request);
    }
}
