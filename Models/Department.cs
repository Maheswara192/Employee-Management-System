using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace employee.Models
{
    public class Department
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Department Name is required.")]
        [StringLength(100, ErrorMessage = "Department Name cannot exceed 100 characters.")]
        [Display(Name = "Department Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department Code is required.")]
        [StringLength(10, ErrorMessage = "Department Code cannot exceed 10 characters.")]
        [RegularExpression(@"^[A-Z0-9-]{2,10}$", ErrorMessage = "Department Code must be uppercase alphanumeric and can contain hyphens (e.g. HR-01).")]
        [Display(Name = "Department Code")]
        public string Code { get; set; } = string.Empty;

        [Required(ErrorMessage = "Budget is required.")]
        [Range(0, 100000000, ErrorMessage = "Budget must be between 0 and 100,000,000.")]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Budget { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        // Navigation property
        public virtual ICollection<Employee>? Employees { get; set; } = new List<Employee>();
    }
}
