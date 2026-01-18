using BiProject.Data.Repositories;
using BiProject.Models;

namespace BiProject.Services
{
    public interface IProductService
    {
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<Product?> GetProductAsync(int id);
        Task SaveProductAsync(Product product);
        Task DeleteProductAsync(int id);
    }

    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;

        public ProductService(IProductRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Product>> GetProductsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Product?> GetProductAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task SaveProductAsync(Product product)
        {
            if (product.Id == 0)
                await _repository.CreateAsync(product);
            else
                await _repository.UpdateAsync(product);
        }

        public async Task DeleteProductAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
