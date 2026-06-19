using Microsoft.EntityFrameworkCore;
using SinglePageArchitecture.Models.Frameworks;
using System.Reflection;

namespace SinglePageArchitecture.Models
{
    public class ProjectDbContext : DbContext
    {
        // استفاده از <ProjectDbContext> برای رعایت استانداردهای Dependency Injection توصیه می‌شود
        public ProjectDbContext(DbContextOptions<ProjectDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ۱. ابتدا تمام کانفیگ‌های دست‌نویس (Fluent API) اعمال می‌شوند
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            // ۲. سپس هر انتیتی که اینترفیس IDbSetEntity دارد اما براش فایل کانفیگ ننوشتیم، خودکار ثبت می‌شود
            modelBuilder.RegisterAllEntities<IDbSetEntity>(typeof(IDbSetEntity).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
