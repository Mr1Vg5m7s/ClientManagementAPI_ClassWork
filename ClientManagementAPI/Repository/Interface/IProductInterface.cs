using ClientManagementAPI.Models;
namespace ClientManagementAPI.Repository.Interface
{
    public interface IProductInterface
    {
        Task<List<Product>> GetAllAsync();

        Task<Product?> GetByIdAsync(int id);
        Task<Product?> CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task Delete(Product product);
    }
}
