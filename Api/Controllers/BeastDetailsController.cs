using BestiaryApi.Application.DTOs;
using BestiaryApi.Application.Interfaces;
using BestiaryApi.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace BestiaryApi.Api.Controllers
{
    [ApiController]
    [Route("api/beast/{beastId:int}/details")] // Ruta vinculada al ID de la bestia
    public class BeastDetailsController : ControllerBase
    {
        private readonly IBeastService _service;

        public BeastDetailsController(IBeastService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> AddDetail(int beastId, [FromForm] DetailCreateDto dto)
        {
            // 1. Validar que la bestia existe
            var beast = await _service.GetById(beastId);
            if (beast == null) return NotFound("La bestia especificada no existe.");

            try
            {
                string? fileName = null;

                // 2. Procesar la imagen si el DTO la incluye
                if (dto.Image != null && dto.Image.Length > 0)
                {
                    var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                    if (!Directory.Exists(uploadsPath)) Directory.CreateDirectory(uploadsPath);

                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Image.FileName);
                    var filePath = Path.Combine(uploadsPath, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await dto.Image.CopyToAsync(stream);
                    }
                }

                // 3. Crear la entidad de detalle
                var detailEntity = new BeastDetail
                {
                    Title = dto.Title,
                    Content = dto.Content,
                    ImagePath = fileName != null ? "/uploads/" + fileName : null,
                    BeastId = beastId
                };

                // 4. Guardar en la base de datos
                // Nota: Aquí necesitarás un método en tu servicio como AddDetail o Update
                // Si tu servicio aún no lo tiene, podrías necesitar agregarlo a IBeastService
                await _service.AddDetailToBeast(beastId, detailEntity);

                return Ok(new
                {
                    message = "Página de investigación añadida",
                    detailId = detailEntity.Id,
                    path = detailEntity.ImagePath
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }
    }
}