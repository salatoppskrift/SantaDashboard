using backend.models;
using Microsoft.Extensions.Options;

namespace backend.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Child> Children => Set<Child>();
        public DbSet<Toy> Toys => Set<Toy>();

        protected override void 
    }
}
