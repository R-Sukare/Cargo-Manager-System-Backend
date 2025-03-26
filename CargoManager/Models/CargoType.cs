using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CargoType
{
    [Key]
    public int CargoTypeId { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; }

    [Required, Column(TypeName = "decimal(18,2)")]
    public decimal BasePrice { get; set; }
}