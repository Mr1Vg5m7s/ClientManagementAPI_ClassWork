using ClientManagementAPI.DTO.ClientDTO;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using ClientManagementAPI.DTOs;

namespace ClientManagementAPI.Interfaces
{
    public interface IClientsService
    {
        Task<List<ClientResponseDto>> GetAllAsync();

        Task<ClientResponseDto?> GetByIdAsync(int id);

        Task<ClientResponseDto> CreateAsync(
            ClientCreateDto dto);

        Task<bool> UpdateAsync(
            int id,
            ClientUpdateDto dto);

        Task<bool> DeleteAsync(int id);

        Task<bool> EmailExistsAsync(string email);
    }

}