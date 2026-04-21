namespace BestiaryApi.Application.DTOs
{
    public class BeastCreateDto
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public IFormFile Image { get; set; } = null!;
        public List<DetailCreateDto>? ExtraDetails { get; set; }
    }

}