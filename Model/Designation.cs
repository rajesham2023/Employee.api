using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Employee.api.Model
{
    [Table("DesignationTbl")]
    public class Designation
    {
        [Key,DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DesignationId { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public int DepartmentId {  get; set; }
    }
}
