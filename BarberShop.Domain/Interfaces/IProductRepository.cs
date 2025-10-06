using BarberShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<int> AddAsync(Product product);
        Task<int> UpdateAsync(Product product);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<Product>> GetAllAsync(
            int? id = null,
            int? brandId = null,
            string? name = null,
            bool? hasImage = null);
    }
}
