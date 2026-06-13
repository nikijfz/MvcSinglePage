using Microsoft.EntityFrameworkCore;
using SinglePageArchitecture.Models.DomainModels.PersonAggregates;
using SinglePageArchitecture.Models.DomainModels.ProductAggregates;

namespace SinglePageArchitecture.Models
{
    public class ProjectDbContext : DbContext
    {
        public ProjectDbContext(DbContextOptions options) : base(options)
        {

        }
        public DbSet<Person> Person { get; set; }
        public DbSet<Product> Product { get; set; }
    }
}
