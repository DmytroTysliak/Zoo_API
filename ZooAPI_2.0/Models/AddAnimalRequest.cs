using System.ComponentModel.DataAnnotations;

namespace ZooAPI.Models
{
    public class AddAnimalRequest
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Species { get; set; }

        [Range(1, 100)]
        public int FoodAmount { get; set; }  
    }
}

