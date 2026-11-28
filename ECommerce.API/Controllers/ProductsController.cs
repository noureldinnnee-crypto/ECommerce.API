using AutoMapper;
using ECommerce.API.DTOs;
using ECommerce.API.Errors;
using ECommerce.Core.Models;
using ECommerce.Core.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{

    public class ProductsController : ApiBaseController
    {

        private readonly IProductRepository _productRepo;
        private readonly IMapper _mapper;
        public ProductsController(IProductRepository productRepo,IMapper mapper)
        {
            _productRepo = productRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _productRepo.GetALL();
            var productDto = _mapper.Map<IEnumerable<ProductToReturnDTO>>(products);
            return Ok(productDto);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            var productDto= _mapper.Map<ProductToReturnDTO>(product);
            return Ok(productDto);
        }
    }
}
