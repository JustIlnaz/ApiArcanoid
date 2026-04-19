using System.ComponentModel.DataAnnotations;

namespace TestWebApi321.Models
{
    public class GameSession
    {
        [Key]
        public int id_GameSession { get; set; }
        public int id_User { get; set; }

        public int Score { get; set; }
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;
        public DateTime? EndedAt { get; set; }
        public bool IsActive { get; set; } = true;
        public long CoinsEarned { get; set; } = 0;
        public int LevelReached { get; set; } = 1;
    }
}
