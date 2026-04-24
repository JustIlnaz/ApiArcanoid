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
        private readonly ILogger<UserLoginService> _logger;

        public UserLoginService(ContextDb context, ILogger<UserLoginService> logger)
        {
            _context = context;
            _logger = logger;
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login failed");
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
                if (newUser == null || string.IsNullOrWhiteSpace(newUser.Username) || string.IsNullOrWhiteSpace(newUser.Password))
                {
                    return new BadRequestObjectResult(new
                    {
                        success = false,
                        status = false,
                        message = "Username and password are required"
                    });
                }

                var username = newUser.Username.Trim();

                var existingLogin = await _context.Logins.FirstOrDefaultAsync(l => l.LoginT == username);
                if (existingLogin != null)
                {
                    return new BadRequestObjectResult(new
                    {
                        success = false,
                        status = false,
                        message = "Username already exists"
                    });
                }

                await using var tx = await _context.Database.BeginTransactionAsync();

                var user = new User()
                {
                    Name = username,
                    Description = string.Empty
                };

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                var login = new Login()
                {
                    User_id = user.id_User,
                    Password = newUser.Password,
                    LoginT = username
                };

                await _context.Logins.AddAsync(login);
                await _context.SaveChangesAsync();

                // Keep registration successful even if skin setup is temporarily broken.
                try
                {
                    var defaultSkinId = await _context.Skins
                        .OrderBy(s => s.id_Skin)
                        .Select(s => (int?)s.id_Skin)
                        .FirstOrDefaultAsync();

                    if (defaultSkinId.HasValue)
                    {
                        var userSkin = new UserSkin
                        {
                            id_User = user.id_User,
                            id_Skin = defaultSkinId.Value,
                            IsEquipped = true,
                            PurchasedAt = DateTime.UtcNow
                        };

                        await _context.UserSkins.AddAsync(userSkin);
                        await _context.SaveChangesAsync();
                    }
                }
                catch (Exception skinEx)
                {
                    _logger.LogWarning(skinEx, "User created, but default skin assignment failed for user {UserId}", user.id_User);
                }

                await tx.CommitAsync();

                return new OkObjectResult(new
                {
                    success = true,
                    status = true,
                    token = user.id_User.ToString(),
                    userId = user.id_User,
                    message = "User registered successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration failed");
                var details = ex.InnerException?.Message ?? ex.Message;
                return new BadRequestObjectResult(new
                {
                    success = false,
                    status = false,
                    message = $"Registration failed: {details}"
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get users");
                return new BadRequestObjectResult(new
                {
                    status = false,
                    message = "Failed to get users"
                });
            }
        }
    }
}
