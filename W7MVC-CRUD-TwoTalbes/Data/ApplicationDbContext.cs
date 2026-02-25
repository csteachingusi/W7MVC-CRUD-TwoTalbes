using Microsoft.EntityFrameworkCore;
using W7MVC_CRUD_TwoTalbes.Models;

namespace W7MVC_CRUD_TwoTalbes.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
            : base(options)
        {
        }
        public DbSet<Property> Properties { get; set; }
        public DbSet<Tenant> Tenants { get; set; }

        // Configure the relationship between Property and Tenant
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configure one-to-many relationship between Property and Tenant
            modelBuilder.Entity<Tenant>()
                .HasOne(t => t.Property)
                .WithMany(p => p.Tenants)
                .HasForeignKey("PropertyID") // Use shadow property for foreign key
                .OnDelete(DeleteBehavior.Cascade); // Set foreign key to null when a Property is deleted
        }
    }
}
