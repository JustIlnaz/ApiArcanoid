using Microsoft.EntityFrameworkCore;
using TestWebApi321.Models;

namespace TestWebApi321.DatabaseContext
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions options) : base(options) 
        { 
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Login> Logins { get; set; }
        public DbSet<Coin> Coins { get; set; }
        public DbSet<Skin> Skins { get; set; }
        public DbSet<UserSkin> UserSkins { get; set; }
        public DbSet<GameSession> GameSessions { get; set; }
    }
}
