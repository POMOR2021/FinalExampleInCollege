using Microsoft.EntityFrameworkCore;

namespace FinalDataLayerLibrary.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<FinalUser> User { get; set; }
        public DbSet<FinalOrder> Order { get; set; }
        public DbSet<FinalBook> Book { get; set; }
        public DbSet<FinalOrderItem> OrderItem { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public AppDbContext()
        {
        }
    }
}
