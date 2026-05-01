using System.ComponentModel.DataAnnotations;

namespace OpenEMRWeb.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(11)]
        public string IdentityNumber { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string ContactNumber { get; set; }
        public string Address { get; set; }
        public DateTime RegistrationDate { get; set; } = DateTime.Now;
    }
}
