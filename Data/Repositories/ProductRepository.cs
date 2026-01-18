using BiProject.Models;
using Microsoft.Extensions.Configuration;
using System.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Linq;

namespace BiProject.Data.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<int> CreateAsync(Product product);
        Task<int> UpdateAsync(Product product);
        Task<int> DeleteAsync(int id);
    }

    public class ProductRepository : BaseDAO, IProductRepository
    {
        // Using "BIsql" as default for this sample
        public ProductRepository(IConfiguration configuration) : base(configuration, "BIsql")
        {
        }

        private static readonly List<Product> _mockProducts = new()
        {
            new Product { Id = 1, Name = "Laptop (Mock)", Price = 1200.00m, Stock = 10, Category = "Electronics" },
            new Product { Id = 2, Name = "Smartphone (Mock)", Price = 800.00m, Stock = 25, Category = "Electronics" },
            new Product { Id = 3, Name = "Desk Chair (Mock)", Price = 150.00m, Stock = 50, Category = "Furniture" },
            new Product { Id = 4, Name = "Coffee Maker (Mock)", Price = 75.00m, Stock = 15, Category = "Appliances" }
        };

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            try
            {
                return await QueryAsync<Product>("sp_GetAllProducts");
            }
            catch (Exception ex) when (ex is SqlException || ex is TimeoutException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}. Returning mock data.");
                return _mockProducts;
            }
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            try
            {
                return await QueryFirstOrDefaultAsync<Product>("sp_GetProductById", new { Id = id });
            }
            catch (Exception ex) when (ex is SqlException || ex is TimeoutException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}. Returning mock data for ID {id}.");
                return _mockProducts.FirstOrDefault(p => p.Id == id);
            }
        }

        public async Task<int> CreateAsync(Product product)
        {
            try
            {
                return await ExecuteAsync("sp_CreateProduct", new 
                { 
                    Name = product.Name, 
                    Price = product.Price, 
                    Stock = product.Stock, 
                    Category = product.Category 
                });
            }
            catch (Exception ex) when (ex is SqlException || ex is TimeoutException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}. Creating in mock data.");
                product.Id = _mockProducts.Any() ? _mockProducts.Max(p => p.Id) + 1 : 1;
                _mockProducts.Add(product);
                return product.Id;
            }
        }

        public async Task<int> UpdateAsync(Product product)
        {
            try
            {
                return await ExecuteAsync("sp_UpdateProduct", new 
                { 
                    Id = product.Id,
                    Name = product.Name, 
                    Price = product.Price, 
                    Stock = product.Stock, 
                    Category = product.Category 
                });
            }
            catch (Exception ex) when (ex is SqlException || ex is TimeoutException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}. Updating in mock data.");
                var existing = _mockProducts.FirstOrDefault(p => p.Id == product.Id);
                if (existing != null)
                {
                    existing.Name = product.Name;
                    existing.Price = product.Price;
                    existing.Stock = product.Stock;
                    existing.Category = product.Category;
                    return 1;
                }
                return 0;
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                return await ExecuteAsync("sp_DeleteProduct", new { Id = id });
            }
            catch (Exception ex) when (ex is SqlException || ex is TimeoutException || ex is InvalidOperationException)
            {
                Console.WriteLine($"Database connection failed: {ex.Message}. Deleting from mock data.");
                var item = _mockProducts.FirstOrDefault(p => p.Id == id);
                if (item != null)
                {
                    _mockProducts.Remove(item);
                    return 1;
                }
                return 0;
            }
        }
    }
}
