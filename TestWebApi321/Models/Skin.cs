using System.ComponentModel.DataAnnotations;

namespace TestWebApi321.Models
{
    public class Skin
    {
        [Key]
        public int id_Skin { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public long Price { get; set; }
        public string ImageUrl { get; set; }
        public bool IsAvailable { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int RarityLevel { get; set; } = 1;
    }
}
