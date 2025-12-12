using CoreApiForAngular.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CoreApiForAngular.CustomTools
{
    public static class DataSeedStructure
    {
        public static void AddCategories(ModelBuilder modelBuilder)
        {
            //Primary key burada tetinmez, elle girilir.
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, CategoryName = "Electronics", Description = "Electronic items and gadgets" },
                new Category { Id = 2, CategoryName = "Books", Description = "Various kinds of books" },
                new Category { Id = 3, CategoryName = "Clothing", Description = "Apparel and garments" }
            );
        }
    }
}
