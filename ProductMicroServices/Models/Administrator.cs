using System.ComponentModel.DataAnnotations;

namespace ProductMicroServices.Models
{
    public class Administrator
    {
        [Key]
        public int AdministratorId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; }

        [Required, MaxLength(15)]
        public string PhoneNumber { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        // One-to-Many administrator can manage multiple Employees
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
