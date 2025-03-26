using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Product
{
    [Key]
    public int ProductId { get; set; }

    [ForeignKey("CargoOrder")]
    public int CargoOrderId { get; set; }

    [Required, MaxLength(200)]
    public string ProductName { get; set; }

    [Required, Column(TypeName = "decimal(18,2)")]
    public decimal Weight { get; set; }

    public string Description { get; set; }
    public string Name { get; set; }
}
