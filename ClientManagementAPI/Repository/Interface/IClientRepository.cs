using ClientManagementAPI.DTO.ClientDTO;
using ClientManagementAPI.Model;

namespace ClientManagementAPI.Repository.Interfaces
{
    public interface IClientsRepository
    {
        Task<List<Client>> GetAllAsync();

        Task<Client?> GetByIdAsync(int id);

        Task<Client?> GetByEmailAsync(string email);

        Task<Client> CreateAsync(Client client);

        Task UpdateAsync(Client client);

        Task DeleteAsync(Client client);


    }

}
