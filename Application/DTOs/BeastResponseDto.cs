namespace BestiaryApi.Application.DTOs
{
    public class BeastResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImagePath { get; set; } = null!;
        public DateTime CreateAt { get; set; }
    }
}
