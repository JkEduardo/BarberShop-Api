using BarberShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop.Domain.Interfaces
{
    public interface IBrandRepository
    {
        Task<int> AddAsync(Brand brand);
        Task<int> UpdateAsync(Brand brand);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<Brand>> GetAllAsync(int? id = null, string? name = null, bool? hasUrl = null);
    }
}
