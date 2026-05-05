using System.ComponentModel.DataAnnotations;

namespace AnimalCrossingApp.Models
{
    public class Villager
    {
        // primary key for the villagers table
        [Key]
        public int Id { get; set; }

        public string NookId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string Personality { get; set; } = string.Empty;
        public string Birthday { get; set; } = string.Empty;
        public string Catchphrase { get; set; } = string.Empty;
        public string Hobby { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string IconUrl { get; set; } = string.Empty;
        public bool MyVillagers { get; set; }
        public bool WantedVillagers { get; set; }
    }
}
