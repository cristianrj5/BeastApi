using BestiaryApi.Application.Interfaces;
using BestiaryApi.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using BestiaryApi.Application.DTOs;

namespace BestiaryApi.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]

    public class BeastController : ControllerBase
    {
        private readonly IBeastService _service;

        public BeastController(IBeastService service) { _service = service; }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id:int}")]

        public async Task<IActionResult> Get(int id)
        {
            var beast = await _service.GetById(id);
            if (beast == null) {
                return NotFound(new { message = "la bestia no descansa en este tomo" });
            }

            return Ok(beast);
        }

        [HttpPost]

        public async Task<IActionResult> Create([FromForm] BeastCreateDto dto)
        {
            if (dto.Image == null || dto.Image.Length == 0)
            {
                return BadRequest("Se requiere una imagen para el bestiario.");
            }

            try
            {
                var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsPath)) Directory.CreateDirectory(uploadsPath);

                var mainFileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Image.FileName);
                var mainFilePath = Path.Combine(uploadsPath, mainFileName);
                using (var stream = new FileStream(mainFilePath, FileMode.Create))
                {
                    await dto.Image.CopyToAsync(stream);
                }

                var beastEntity = new Beast
                {
                    Name = dto.Name,
                    Description = dto.Description,
                    ImagePath = "/uploads/" + mainFileName,
                    CreateAt = DateTime.Now,
                    Details = new List<BeastDetail>()
                };

                if (dto.ExtraDetails != null && dto.ExtraDetails.Count > 0)
                {
                    foreach (var detailDto in dto.ExtraDetails)
                    {
                        string? detailImagePath = null;

                        if (detailDto.Image != null && detailDto.Image.Length > 0)
                        {
                            var detFileName = Guid.NewGuid().ToString() + Path.GetExtension(detailDto.Image.FileName);
                            var detFilePath = Path.Combine(uploadsPath, detFileName);
                            using (var stream = new FileStream(detFilePath, FileMode.Create))
                            {
                                await detailDto.Image.CopyToAsync(stream);
                            }
                            detailImagePath = "/uploads/" + detFileName;
                        }

                        beastEntity.Details.Add(new BeastDetail
                        {
                            Title = detailDto.Title,
                            Content = detailDto.Content,
                            ImagePath = detailImagePath
                        });
                    }
                }

                await _service.Create(beastEntity);

                return Ok(new { message = "Bestia y detalles registrados con éxito" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
            return Ok();
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Beast beast)
        {
            await _service.Update(id, beast);
            return Ok();
        }

    }
}
