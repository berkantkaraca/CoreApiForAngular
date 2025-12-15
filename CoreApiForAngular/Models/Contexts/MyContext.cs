using CoreApiForAngular.Extensions;
using CoreApiForAngular.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreApiForAngular.Models.Contexts
{
    public class MyContext : DbContext
    {
        public MyContext(DbContextOptions<MyContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyContext).Assembly);
            modelBuilder.Seed(); // Extension method kullanımı
            //DataSeedStructure.AddCategories(modelBuilder); // Static class kullanımı

        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
