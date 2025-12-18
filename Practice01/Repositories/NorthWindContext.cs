using Microsoft.EntityFrameworkCore;
using Practice01.Models;

namespace Practice01.Repositories
{
    public class NorthWindContext : DbContext
    {
        public DbSet<Orders> Orders { get; set; }
        public DbSet<OrderDetails> OrderDetails { get; set; }
        public DbSet<Shippers> Shippers { get; set; }

        public NorthWindContext(DbContextOptions<NorthWindContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Orders>()
                .HasKey(o => new { o.OrderID });

            modelBuilder.Entity<Orders>().Property(o => o.OrderID)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Orders>()
                .HasMany(o => o.OrderDetails)
                .WithOne(od => od.Orders)
                .HasForeignKey(od => od.OrderID);

            modelBuilder.Entity<Orders>()
                .HasOne(o => o.Shippers)
                .WithMany(s => s.Orders)
                .HasForeignKey(o => o.ShipVia)
                .HasPrincipalKey(s => s.ShipperID);

            modelBuilder.Entity<OrderDetails>()
                .ToTable("Order Details");

            modelBuilder.Entity<OrderDetails>()
                .HasKey(od => new { od.OrderID, od.ProductID });

            modelBuilder.Entity<Shippers>()
                .HasKey(s => new { s.ShipperID });
            
            base.OnModelCreating(modelBuilder);
        }
    }
}
