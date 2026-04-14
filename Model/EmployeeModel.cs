using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.api.Model
{
    [Table("EmployeeTbl")]
    public class EmployeeModel
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeId { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required, MaxLength(10)]
        public string ContactNo { get; set; } = string.Empty;
        [Required, MaxLength(50)]
        public string Email { get; set; } = string.Empty;
        [Required, MaxLength(50)]
        public string City { get; set; } = string.Empty;
        [Required, MaxLength(50)]
        public string State { get; set; } = string.Empty;
        [Required, MaxLength(10)]
        public string PinCode { get; set; } = string.Empty;
        [Required, MaxLength(50)]
        public string AltContactNo { get; set; } = string.Empty;
        [Required, MaxLength(2000)]
        public string Address { get; set; } = string.Empty;
        public int DesignationId { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public string Role { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string ContactNo { get; set; } = string.Empty;
    }

}
