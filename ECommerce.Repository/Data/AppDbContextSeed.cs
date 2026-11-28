using ECommerce.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Repository.Data
{
    public static class AppDbContextSeeed
    {

        public static async Task SeedAsync(AppDbContext dbContext)
        {
            var BrandData = File.ReadAllText("../ECommerce.Repository/Data/DataSeed/brands.json");

            var brands = JsonSerializer.Deserialize<List<ProductBrand>>(BrandData);
            if (brands?.Count > 0)
            {       
                foreach (var brand in brands)
                {
                    await dbContext.Set<ProductBrand>().AddAsync(brand);
                }
            }
            await dbContext.SaveChangesAsync();



            var TypeData = File.ReadAllText("../ECommerce.Repository/Data/DataSeed/types.json");

            var Types = JsonSerializer.Deserialize<List<ProductType>>(TypeData);
            if (Types?.Count > 0)
            {
                foreach (var Type in Types)
                {
                    await dbContext.Set<ProductType>().AddAsync(Type);

                }
            }
            await dbContext.SaveChangesAsync();


            var ProductData = File.ReadAllText("../ECommerce.Repository/Data/DataSeed/products.json");

            var products = JsonSerializer.Deserialize<List<Product>>(ProductData);
            if (products?.Count > 0)
            {
                foreach (var product in products)
                {
                    await dbContext.Set<Product>().AddAsync(product);

                }
            }
            await dbContext.SaveChangesAsync();


        }
    }
}