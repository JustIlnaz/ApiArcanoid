using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestWebApi321.Models
{
    public class Coin
    {
        [Key]
        public int id_Coin { get; set; }

        [ForeignKey("User")]
        public int id_User { get; set; }
        public User User { get; set; }

        public long Amount { get; set; }
        public string TransactionType { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public long BalanceAfter { get; set; }
    }
}
