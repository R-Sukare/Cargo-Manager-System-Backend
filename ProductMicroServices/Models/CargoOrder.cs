using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProductMicroServices.Models
{
    public class CargoOrder
    {
        [Key]
        public int CargoOrderId { get; set; }

        // Foreign Keys & Navigation Properties
        [ForeignKey("Customer")]
        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        [ForeignKey("Employee")]
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }

        [ForeignKey("CargoType")]
        public int CargoTypeId { get; set; }
        public CargoType? CargoType { get; set; }

        // GatePass - Shared for all cargo order details in this order
        [ForeignKey("StartGatePass")]
        public int? StartGatePassId { get; set; }
        public GatePass? StartGatePass { get; set; }

        [ForeignKey("DestinationGatePass")]
        public int? DestinationGatePassId { get; set; }
        public GatePass? DestinationGatePass { get; set; }

        // Destination City (One Fixed Source City, So Only Destination is Needed)
        [ForeignKey("DestinationCity")]
        public int DestinationCityId { get; set; }
        public City? DestinationCity { get; set; }

        // Order Details
        [Required, Column(TypeName = "decimal(18,2)")]
        public decimal CargoCost { get; set; }

        [Required]
        public string Status { get; set; } // Pending, In Transit, Delivered, Cancelled

        [Required]
        public DateTime OrderDate { get; set; }

        // One-to-Many: A Cargo Order can have multiple CargoDetails
        public ICollection<CargoDetails>? CargoDetails { get; set; } = new List<CargoDetails>();
    }
}
