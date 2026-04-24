using System.ComponentModel.DataAnnotations;

namespace TestWebApi321.Models
{
    public class Coin
    {
        [Key]
        public int id_Coin { get; set; }
        public int id_User { get; set; }

        public long Amount { get; set; }
        public string TransactionType { get; set; }
    public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public long BalanceAfter { get; set; }
    }
}
