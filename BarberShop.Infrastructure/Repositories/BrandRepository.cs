using BarberShop.Domain.Entities;
using BarberShop.Domain.Interfaces;
using BarberShop.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace BarberShop.Infrastructure.Repositories
{
    public class BrandRepository : IBrandRepository
    {
        private readonly BarberShopDbContext _db;

        public BrandRepository(BarberShopDbContext db)
        {
            _db = db;
        }

        public async Task<int> AddAsync(Brand brand)
        {
            try
            {
                _db.cat_Brand.Add(brand);
                await _db.SaveChangesAsync();
                return brand.Id;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al agregar marca {@Brand}", brand);
                return 0;
            }
        }

        public async Task<int> UpdateAsync(Brand brand)
        {
            try
            {
                var existing = await _db.cat_Brand.FindAsync(brand.Id);
                if (existing == null) return 0;

                existing.Name = brand.Name;
                existing.Url = brand.Url;

                await _db.SaveChangesAsync();
                return existing.Id;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al actualizar marca con Id={Id}", brand.Id);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                var existing = await _db.cat_Brand.FindAsync(id);
                if (existing == null) return 0;

                _db.cat_Brand.Remove(existing);
                await _db.SaveChangesAsync();
                return id;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al eliminar marca con Id={Id}", id);
                return 0;
            }
        }

        public async Task<IEnumerable<Brand>> GetAllAsync(int? id = null, string? name = null, bool? hasUrl = null)
        {
            try
            {
                var query = _db.cat_Brand.AsQueryable();

                if (id.HasValue)
                    query = query.Where(b => b.Id == id.Value);

                if (!string.IsNullOrEmpty(name))
                    query = query.Where(b => b.Name.Contains(name));

                if (hasUrl.HasValue)
                {
                    query = hasUrl.Value
                        ? query.Where(b => b.Url != null)
                        : query.Where(b => b.Url == null);
                }

                return await query.OrderByDescending(b => b.Id).ToListAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al obtener marcas con filtros: Id={Id}, Name={Name}, HasUrl={HasUrl}", id, name, hasUrl);
                return Enumerable.Empty<Brand>();
            }
        }
    }
}

