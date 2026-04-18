using System.ComponentModel.DataAnnotations;

namespace TestWebApi321.Models
{
    public class User
    {
        [Key]
        public int id_User { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public long Coins { get; set; } = 0;
        public int HighScore { get; set; } = 0;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime LastPlayedAt { get; set; } = DateTime.UtcNow;
        public int Role_id { get; set; } = 0;
    }
}
