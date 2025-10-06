using BarberShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BarberShop.Domain.Interfaces
{
    public interface IServiceRepository
    {
        Task<int> AddAsync(Service service);
        Task<int> UpdateAsync(Service service);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<Service>> GetAllAsync(
            int? id = null,
            string? name = null,
            bool? hasImage = null);
    }
}
