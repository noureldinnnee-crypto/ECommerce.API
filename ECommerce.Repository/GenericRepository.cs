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
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _dbcontext;
        public GenericRepository(AppDbContext dbContext)
        {
            _dbcontext = dbContext;
        }
        public virtual async Task<IEnumerable<T>> GetALL()
        {

        return await _dbcontext.Set<T>().ToListAsync();
        }

        public virtual async Task<T> GetByIdAsync(int id)
        {
            return await _dbcontext.Set<T>().FindAsync(id);
                }
    }
}
