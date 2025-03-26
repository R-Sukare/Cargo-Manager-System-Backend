using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CargoDetails
{
    [Key]
    public int CargoDetailsId { get; set; }

    // Foreign Keys & Navigation Properties
    [ForeignKey("CargoOrder")]
    public int CargoOrderId { get; set; }
    public CargoOrder? CargoOrder { get; set; }

    [ForeignKey("Product")]
    public int ProductId { get; set; }
    public Product? Product { get; set; }

}
