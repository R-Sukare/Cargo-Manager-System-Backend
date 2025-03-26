using System.ComponentModel.DataAnnotations;

namespace ProductMicroServices.Models
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; }

        [Required, MaxLength(15)]
        public string PhoneNumber { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [Required, MaxLength(50)]
        public string Position { get; set; }

        //[ForeignKey("Administrator")]
        public int AdministratorId { get; set; }
        public virtual Administrator? Administrator { get; set; }
    }
}
