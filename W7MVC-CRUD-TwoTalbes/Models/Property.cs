using System.ComponentModel.DataAnnotations;

namespace W7MVC_CRUD_TwoTalbes.Models
{
    public class Property
    {
        [Key]
        public int PropertyID { get; set; }
        [StringLength(100)]
        public string PropertyName { get; set; }
        [StringLength(255)]
        public string Address { get; set; }
        [StringLength(20)]
        public string UnitNumber { get; set; }
        [Required(ErrorMessage = "Monthly Rent is required.")]
        [Range(0, double.MaxValue, ErrorMessage = "Monthly Rent must be a positive number.")]
        public decimal MonthlyRent { get; set; }

        //Navigation property to associate Property with a Tenant
        public virtual ICollection<Tenant> Tenants { get; set; }=new List<Tenant>();
    }
}
