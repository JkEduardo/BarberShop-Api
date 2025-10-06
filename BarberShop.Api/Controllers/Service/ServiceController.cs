using Microsoft.AspNetCore.Mvc;
using BarberShop.Domain.Entities;
using BarberShop.Domain.Interfaces;
using BarberShop.Application.Common;

namespace BarberShop.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceRepository _repo;

        public ServiceController(IServiceRepository repo)
        {
            _repo = repo;
        }

        [HttpPost]
        public async Task<ActionResult<Result<Service>>> Add(Service service)
        {
            var id = await _repo.AddAsync(service);
            return id > 0
                ? Result<Service>.Ok(service, "Servicio agregado correctamente")
                : Result<Service>.Fail("Error al agregar el servicio");
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Result<Service>>> Update(int id, Service service)
        {
            service.Id = id;
            var updatedId = await _repo.UpdateAsync(service);
            return updatedId > 0
                ? Result<Service>.Ok(service, "Servicio actualizado correctamente")
                : Result<Service>.Fail("No se encontró el servicio para actualizar");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Result<string>>> Delete(int id)
        {
            var deletedId = await _repo.DeleteAsync(id);
            return deletedId > 0
                ? Result<string>.Ok("Servicio eliminado correctamente")
                : Result<string>.Fail("No se encontró el servicio para eliminar");
        }

        [HttpGet]
        public async Task<ActionResult<Result<Service>>> GetAll(int? id, string? name, bool? hasImage)
        {
            var list = await _repo.GetAllAsync(id, name, hasImage);
            return list.Any()
                ? Result<Service>.OkList(list.ToList(), "Lista de servicios obtenida correctamente")
                : Result<Service>.Fail("No se encontraron servicios");
        }
    }
}


