using AutoMapper;
using ECommerce.API.DTOs;
using ECommerce.Core.Models;

namespace ECommerce.API.Helper
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            CreateMap<Product, ProductToReturnDTO>()
                .ForMember(d => d.Brand, o => o.MapFrom(s => s.ProductBrand.Name))
                .ForMember(d => d.Type, o => o.MapFrom(s => s.ProductType.Name))
                .ForMember(d => d.PictureUrl, o => o.MapFrom<ProductPictureUrlSolver>());
            CreateMap<RegisterDto, AppUser>()
           .ForMember(d => d.UserName, o => o.MapFrom(s => s.Email));

        }

    }
}
