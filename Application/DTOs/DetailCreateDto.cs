using BestiaryApi.Domain.Entities;

namespace BestiaryApi.Application.DTOs
{
    public class DetailCreateDto
    {
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public IFormFile? Image { get; set; }
    }
}
