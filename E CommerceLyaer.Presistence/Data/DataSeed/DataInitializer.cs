using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProductModule;
using E_CommerceLyaer.Presistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_CommerceLyaer.Presistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        private readonly StoreDbContext _dbContext;

        public DataInitializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task InitializeAsync()
        {
            try
            {
                var HasProducts = await _dbContext.Products.AnyAsync();
                var HasProductBrands = await _dbContext.ProductBrands.AnyAsync();
                var HasProductTypes = await _dbContext.ProductTypes.AnyAsync();
                if (HasProducts && HasProductBrands && HasProductTypes) return;

                if (!HasProductBrands)
                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                if (!HasProductTypes)
                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);

                await _dbContext.SaveChangesAsync();
                if (!HasProducts)
                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);
                await _dbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during data seeding: {ex}");
            }
        }


        #region Helper Methods

        private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            //F:\route_course\C#\6- API\Aliaa\E-CommerceSolution\E CommerceLyaer.Presistence\Data\DataSeed\JSONFiles\brands.json

            var filePath = Path.Combine(AppContext.BaseDirectory, "Data", "DataSeed", "JSONFiles", fileName);
            //Console.WriteLine(filePath);
            if (!File.Exists(filePath))
                throw new FileNotFoundException(); 
            try
            {
                using var dataStream = File.OpenRead(filePath);
                var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });
                if (data is not null)
                {
                    await dbset.AddRangeAsync(data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while reading json file : {ex}");
                return;
            }

        }


        #endregion
    }
}
