using ClientManagementAPI.DTO.ProductDTO;

namespace ClientManagementAPI.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponseDto>> GetAllAsync();
        Task<ProductResponseDto?> GetByIdAsync(int id);
        Task<bool> DeleteAsync(int id);
        
        Task<ProductResponseDto?> CreateAsync(ProductCreateDto dto);
    }
}
