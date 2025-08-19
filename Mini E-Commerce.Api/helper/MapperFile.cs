using AutoMapper;
using Mini_E_Commerce.Api.Dtos;
using Mini_E_Commerce.Core.Entities;
using Mini_E_Commerce.Core.Entities.AuthModels;

namespace Mini_E_Commerce.Api.helper
{
    public class MapperFile:Profile
    {
        public MapperFile()
        {
            CreateMap< Product, ProductDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));

            CreateMap<ProductDto, Product>();

            CreateMap<ProductCreateDto, Product>()
                 .ForMember(dest => dest.ImageUrl, opt => opt.Ignore());
  
            CreateMap<CategoryDto, Category>()
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            CreateMap<Category, CategoryDto>();

            CreateMap<RegisterModel, ApplicationUser>();

            CreateMap<LoginModel, ApplicationUser>();

            CreateMap<Cart, CartDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items)); 

            CreateMap<CartItem, CartItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.PictureUrl, opt => opt.MapFrom(src => src.Product.ImageUrl))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price));


        }
    }
}
