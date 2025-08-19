using Mini_E_Commerce.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Mini_E_Commerce.Repository.Data
{
    public class AppDbContextSeed
    {
        public static async Task SeedAsync(AppDbContext dbContext)
        {
           if(!dbContext.Categories.Any())
            {
                var CategoryData = File.ReadAllText("../Mini E-Commerce.Repository/Data/DataSeed/Category.json");
                var Categories = JsonSerializer.Deserialize<List<Category>>(CategoryData);
                if (Categories != null && Categories.Count > 0)
                {
                    foreach (var category in Categories)
                    {
                        // add the category to the database
                        await dbContext.Categories.AddAsync(category);
                    }
                    // save changes to the database
                    await dbContext.SaveChangesAsync();
                }
            }

           if(!dbContext.Products.Any())
            {
                var ProductData = File.ReadAllText("../Mini E-Commerce.Repository/Data/DataSeed/products.json");
                var Products = JsonSerializer.Deserialize<List<Product>>(ProductData);
                if (Products != null && Products.Count > 0)
                {
                    foreach (var product in Products)
                    {   // add the product to the database
                        await dbContext.Products.AddAsync(product);
                    }
                    // save changes to the database
                    await dbContext.SaveChangesAsync();
                }
            }

        }
    }
}
