using AutoMapper;
using ClientManagementAPI.DTO.ProductDTO;
using ClientManagementAPI.Models;

namespace ClientManagementAPI.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductCreateDto>();
            CreateMap<ProductCreateDto, Product>();
            CreateMap<Product, ProductResponseDto>();
        }
    }
}
