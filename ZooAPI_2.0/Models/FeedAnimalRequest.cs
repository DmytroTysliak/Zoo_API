using System.ComponentModel.DataAnnotations;

namespace ZooAPI.Models
{
    public class FeedAnimalRequest
    {
        [Range(1, 100, ErrorMessage = "Кількість їжі має бути від 1 до 100")]
        public int FoodAmount { get; set; }
    }
}