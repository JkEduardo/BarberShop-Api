using Microsoft.AspNetCore.Mvc;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Interfaces;
using BarberShop.Application.Common;

namespace BarberShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrandController : ControllerBase
    {
        private readonly IBrandRepository _repo;

        public BrandController(IBrandRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<ActionResult<Result<Brand>>> Add(Brand brand)
        {
            var id = await _repo.AddAsync(brand);
            return id > 0
                ? Result<Brand>.Ok(brand, "Marca agregada correctamente")
                : Result<Brand>.Fail("Error al agregar la marca");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Result<Brand>>> Update(int id, Brand brand)
        {
            brand.Id = id;
            var updatedId = await _repo.UpdateAsync(brand);
            return updatedId > 0
                ? Result<Brand>.Ok(brand, "Marca actualizada correctamente")
                : Result<Brand>.Fail("No se encontró la marca para actualizar");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Result<string>>> Delete(int id)
        {
            var deletedId = await _repo.DeleteAsync(id);
            return deletedId > 0
                ? Result<string>.Ok("Marca eliminada correctamente")
                : Result<string>.Fail("No se encontró la marca para eliminar");
        }

        [HttpGet]
        public async Task<ActionResult<Result<Brand>>> GetAll(int? id, string? name, bool? hasUrl)
        {
            var list = await _repo.GetAllAsync(id, name, hasUrl);
            return list.Any()
                ? Result<Brand>.OkList(list.ToList(), "Lista de marcas obtenida correctamente")
                : Result<Brand>.Fail("No se encontraron marcas");
        }
    }
}

