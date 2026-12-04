using AutoMapper;
using ClientManagementAPI.Data;
using ClientManagementAPI.DTO.OrderDTO;
using ClientManagementAPI.DTOs;
using ClientManagementAPI.Model;
using Microsoft.EntityFrameworkCore;
using ClientManagementAPI.DTO.ProductDTO;
using ClientManagementAPI.Models;

namespace ClientManagementAPI.Services
{
    public class ProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public ProductService(
                       ApplicationDbContext context,
                                  IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        //
        public async Task<List<ProductResponseDto>> GetAllAsync()
        {
            var products = await _context.Products
                .AsNoTracking()
                .ToListAsync();

            return _mapper.Map<List<ProductResponseDto>>(products);
        }
        //
        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return null;
            }

            return _mapper.Map<ProductResponseDto>(product);
        }
        //
        public async Task<ProductResponseDto> CreateAsync(ProductCreateDto dto)
        {
            var product = _mapper.Map<Product>(dto);

            _context.Products.Add(product);

            await _context.SaveChangesAsync();

            return _mapper.Map<ProductResponseDto>(product);
        }
        //
        public async Task<bool> UpdateAsync(int id, ProductUpdateDto dto)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return false;
            }

            _mapper.Map(dto, product);

            await _context.SaveChangesAsync();

            return true;
        }
        //
        public async Task<bool> DeleteAsync(int id)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();

            return true;
        }
    }

}
