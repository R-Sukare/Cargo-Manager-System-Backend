using System.ComponentModel.DataAnnotations;

namespace ProductMicroServices.Models
{
    public class City
    {
        [Key]
        public int CityId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, MaxLength(100)]
        public string State { get; set; }

        [Required]
        public decimal Price { get; set; }
    }
}
