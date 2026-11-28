using ECommerce.Core.Models;
using ECommerce.Core.Repository;
using ECommerce.Repository.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Repository
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        private readonly AppDbContext _dbContext;

        public ProductRepository(AppDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public override async Task<IEnumerable<Product>> GetALL()
        {
            return await _dbContext.Set<Product>()
          .Include(p => p.ProductBrand)
          .Include(p => p.ProductType)
          .ToListAsync();       
        }
        public override async Task<Product> GetByIdAsync(int id)
        {
            return await _dbContext.Set<Product>()
                .Include(p => p.ProductBrand)
                .Include(p => p.ProductType)
                .FirstOrDefaultAsync(p => p.Id == id);
        }
    }
    }