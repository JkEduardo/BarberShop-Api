using BarberShop.Domain.Entities;
using BarberShop.Domain.Interfaces;
using BarberShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace BarberShop.Infrastructure.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        private readonly BarberShopDbContext _db;

        public ServiceRepository(BarberShopDbContext db)
        {
            _db = db;
        }

        public async Task<int> AddAsync(Service service)
        {
            try
            {
                _db.tb_Service.Add(service);
                await _db.SaveChangesAsync();
                return service.Id;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al agregar servicio {@Service}", service);
                return 0;
            }
        }

        public async Task<int> UpdateAsync(Service service)
        {
            try
            {
                var existing = await _db.tb_Service.FindAsync(service.Id);
                if (existing == null) return 0;

                existing.Name = service.Name;
                existing.Description = service.Description;
                existing.Cost = service.Cost;
                existing.Quantity = service.Quantity;
                existing.Image = service.Image;

                await _db.SaveChangesAsync();
                return existing.Id;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al actualizar servicio con Id={Id}", service.Id);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                var existing = await _db.tb_Service.FindAsync(id);
                if (existing == null) return 0;

                _db.tb_Service.Remove(existing);
                await _db.SaveChangesAsync();
                return id;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al eliminar servicio con Id={Id}", id);
                return 0;
            }
        }

        public async Task<IEnumerable<Service>> GetAllAsync(
            int? id = null, string? name = null, bool? hasImage = null)
        {
            try
            {
                var query = _db.tb_Service.AsQueryable();

                if (id.HasValue)
                    query = query.Where(s => s.Id == id.Value);

                if (!string.IsNullOrEmpty(name))
                    query = query.Where(s => s.Name.Contains(name));

                if (hasImage.HasValue)
                {
                    query = hasImage.Value
                        ? query.Where(s => s.Image != null)
                        : query.Where(s => s.Image == null);
                }

                return await query.OrderByDescending(s => s.Id).ToListAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al obtener servicios con filtros: Id={Id}, Name={Name}, HasImage={HasImage}", id, name, hasImage);
                return Enumerable.Empty<Service>();
            }
        }
    }
}
