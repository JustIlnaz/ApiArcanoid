using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestWebApi321.DatabaseContext;
using TestWebApi321.Interfaces;
using TestWebApi321.Models;
using TestWebApi321.Requests;

namespace TestWebApi321.Service
{
    public class UserLoginService : IUsersLoginsService
    {
        private readonly ContextDb _context;

        public UserLoginService(ContextDb context)
        {
            _context = context;
        }

        public async Task<IActionResult> LoginAsync(LoginRequest request)
        {
            try
            {
                var login = await _context.Logins
                    .Include(l => l.User)
                    .FirstOrDefaultAsync(l => l.LoginT == request.Username && l.Password == request.Password);

                if (login == null)
                {
                    return new UnauthorizedObjectResult(new
                    {
                        success = false,
                        status = false,
                        message = "Invalid username or password"
                    });
                }

                return new OkObjectResult(new
                {
                    success = true,
                    status = true,
                    token = login.User_id.ToString(),
                    userId = login.User_id,
                    userName = login.User.Name
                });
            }
            catch
            {
                return new BadRequestObjectResult(new
                {
                    success = false,
                    status = false,
                    message = "Login failed"
                });
            }
        }

        public async Task<IActionResult> CreateNewUserAndLoginAsync(CreateNewUser newUser)
        {
            try
            {
                var existingLogin = await _context.Logins.FirstOrDefaultAsync(l => l.LoginT == newUser.Username);
                if (existingLogin != null)
                {
                    return new BadRequestObjectResult(new
                    {
                        success = false,
                        status = false,
                        message = "Username already exists"
                    });
                }

                var user = new User()
                {
                    Name = newUser.Username,
                    Description = ""
                };

                var login = new Login()
                {
                    User = user,
                    Password = newUser.Password,
                    LoginT = newUser.Username
                };

                await _context.AddAsync(login);
                await _context.SaveChangesAsync();

                return new OkObjectResult(new
                {
                    success = true,
                    status = true,
                    token = user.id_User.ToString(),
                    userId = user.id_User,
                    message = "User registered successfully"
                });
            }
            catch
            {
                return new BadRequestObjectResult(new
                {
                    success = false,
                    status = false,
                    message = "Registration failed"
                });
            }
        }

        public async Task<IActionResult> GetAllUsersAsync()
        {
            try
            {
                var users = await _context.Users.ToListAsync();
                return new OkObjectResult(new
                {
                    data = new { users = users },
                    status = true
                });
            }
            catch
            {
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Failed to get users"
                });
            }
        }
    }
}
