using AutoMapper;
using ECommerce.API.DTOs;
using ECommerce.Core.Models;

namespace ECommerce.API.Helper
{
    public class ProductPictureUrlSolver : IValueResolver<Product, ProductToReturnDTO, string>
    {
        private readonly IConfiguration _configuration;

        public ProductPictureUrlSolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }


        public string Resolve(Product source, ProductToReturnDTO destination, string destMember, ResolutionContext context)
        {
if(!string.IsNullOrEmpty(source.PictureUrl))
            {
                return $"{_configuration["ApiBaseUrl"]}{source.PictureUrl}";
            }
else
                return string.Empty ;
        }
    }
}
