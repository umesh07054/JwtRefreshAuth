using Microsoft.EntityFrameworkCore;

namespace JwtRefreshAuth.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<Model.User> Users { get; set; }
        public DbSet<Model.Product> Products { get; set; }
        public DbSet<Model.RefreshToken> RefreshToken { get; set; }
    }
}
