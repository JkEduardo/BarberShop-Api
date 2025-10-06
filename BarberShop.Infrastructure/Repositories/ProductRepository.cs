using BarberShop.Domain.Entities;
using BarberShop.Domain.Interfaces;
using Dapper;
using Serilog;
using System.Data;

namespace BarberShop.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly IDbConnection _connection;

        public ProductRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<int> AddAsync(Product product)
        {
            try
            {
                var sql = @"INSERT INTO tb_Product (Name, Description, Image, Cost, Quantity, BrandId)
                            VALUES (@Name, @Description, @Image, @Cost, @Quantity, @BrandId);
                            SELECT CAST(SCOPE_IDENTITY() as int);";
                return await _connection.ExecuteScalarAsync<int>(sql, product);
            }
            catch(Exception ex)
            {
                Log.Error(ex, "Error al agregar producto {@Product}", product);
                return 0;
            }
        }

        public async Task<int> UpdateAsync(Product product)
        {
            try
            {
                var sql = @"UPDATE tb_Product
                            SET Name = @Name,
                                Description = @Description,
                                Image = @Image,
                                Cost = @Cost,
                                Quantity = @Quantity,
                                BrandId = @BrandId
                            WHERE Id = @Id";
                return await _connection.ExecuteAsync(sql, product);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error al actualizar {@Product}", product);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            try
            {
                var sql = "DELETE FROM tb_Product WHERE Id = @Id";
                return await _connection.ExecuteAsync(sql, new { Id = id });
            }
            catch(Exception ex)
            {
                Log.Error(ex, "Error al eliminar  {@Product}", id);
                return 0;
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync(
            int? id = null,
            int? brandId = null,
            string? name = null,
            bool? hasImage = null)
        {
            try
            {
                var sql = @"SELECT * FROM tb_Product WHERE 1=1";
                var parameters = new DynamicParameters();

                if (id.HasValue)
                {
                    sql += " AND Id = @Id";
                    parameters.Add("Id", id.Value);
                }
                if (brandId.HasValue)
                {
                    sql += " AND BrandId = @BrandId";
                    parameters.Add("BrandId", brandId.Value);
                }
                if (!string.IsNullOrEmpty(name))
                {
                    sql += " AND Name LIKE @Name";
                    parameters.Add("Name", $"%{name}%");
                }
                if (hasImage.HasValue)
                {
                    sql += hasImage.Value ? " AND Image IS NOT NULL" : " AND Image IS NULL";
                }

                sql += " ORDER BY Id DESC";

                return await _connection.QueryAsync<Product>(sql, parameters);
            }
            catch (Exception ex)
            {
                Log.Error(ex,
                "Error al obtener productos con filtros: Id={Id}, BrandId={BrandId}, Name={Name}, HasImage={HasImage}",
                id, brandId, name, hasImage);
                return Enumerable.Empty<Product>();
            }
        }
    }
}
