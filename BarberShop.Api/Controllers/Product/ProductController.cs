using Microsoft.AspNetCore.Mvc;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Interfaces;
using BarberShop.Application.Common;

namespace BarberShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _repo;

        public ProductController(IProductRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<ActionResult<Result<Product>>> Add(Product product)
        {
            var id = await _repo.AddAsync(product);
            if (id > 0)
            {
                product.Id = id;
                return Result<Product>.Ok(product, "Producto agregado correctamente");
            }
            return Result<Product>.Fail("Error al agregar el producto");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Result<Product>>> Update(int id, Product product)
        {
            product.Id = id;
            var rows = await _repo.UpdateAsync(product);
            return rows > 0
                ? Result<Product>.Ok(product, "Producto actualizado correctamente")
                : Result<Product>.Fail("No se encontró el producto para actualizar");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Result<string>>> Delete(int id)
        {
            var rows = await _repo.DeleteAsync(id);
            return rows > 0
                ? Result<string>.Ok("Producto eliminado correctamente")
                : Result<string>.Fail("No se encontró el producto para eliminar");
        }

        [HttpGet]
        public async Task<ActionResult<Result<Product>>> GetAll(
            int? id, int? brandId, string? name, bool? hasImage)
        {
            var list = await _repo.GetAllAsync(id, brandId, name, hasImage);
            return list.Any()
                ? Result<Product>.OkList(list.ToList(), "Lista de productos obtenida correctamente")
                : Result<Product>.Fail("No se encontraron productos");
        }
    }
}

