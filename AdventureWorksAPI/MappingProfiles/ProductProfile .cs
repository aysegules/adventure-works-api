using AdventureWorksAPI.DTOs.Product;
using AdventureWorksAPI.Models;
using AutoMapper;

namespace AdventureWorksAPI.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductResponseDto>();

            CreateMap<CreateProductDto, Product>();

            CreateMap<UpdateProductDto, Product>();
        }
    }
}
