using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ProductMicroServices.Models
{
    public class GatePass
    {
        [Key]
        public int GatePassId { get; set; }

        [ForeignKey("CargoOrder")]
        public int CargoOrderId { get; set; }

        [Required]
        public string GatePassType { get; set; }

        [Required]
        public bool IsIn { get; set; }

        [Required]
        public bool IsOut { get; set; }

        [Required]
        public DateTime IssuedAt { get; set; }
    }
}
