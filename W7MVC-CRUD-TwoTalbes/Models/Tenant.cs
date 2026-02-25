using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace W7MVC_CRUD_TwoTalbes.Models
{
    public class Tenant
    {
        [Key]
        public int TenantId { get; set; }
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }
        [Required]
        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }
        [Required]
        [StringLength(20)]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string PhoneNumber { get; set; }

        [ForeignKey("Property")]
        public int PropertyID { get; set; }

        //Navigation property to associate Tenant with a Property
        public virtual Property? Property { get; set; }
    }
}
