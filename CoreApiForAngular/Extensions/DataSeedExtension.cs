using CoreApiForAngular.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreApiForAngular.Extensions
{
    //DataseedStucture ile aynı işi yapar, farklı bir yaklaşımdır. Context içinde kullanımını incele.
    public static class DataSeedExtension
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, CategoryName = "Electronics", Description = "Electronic items and gadgets" },
                new Category { Id = 2, CategoryName = "Books", Description = "Various kinds of books" },
                new Category { Id = 3, CategoryName = "Clothing", Description = "Apparel and garments" }
            );
        }
    }
}
