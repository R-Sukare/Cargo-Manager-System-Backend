using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class CargoDetails
{
    [Key]
    public int CargoDetailsId { get; set; }

    // Foreign Keys & Navigation Properties
    

    [ForeignKey("Product")]
    public int ProductId { get; set; }
    public Product? Product { get; set; }

}
