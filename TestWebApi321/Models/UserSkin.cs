using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TestWebApi321.Models
{
    public class UserSkin
    {
        [Key]
        public int id_UserSkin { get; set; }

        [ForeignKey("User")]
        public int id_User { get; set; }
        public User User { get; set; }

        [ForeignKey("Skin")]
        public int id_Skin { get; set; }
        public Skin Skin { get; set; }

        public bool IsEquipped { get; set; } = false;
        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;
    }
}
