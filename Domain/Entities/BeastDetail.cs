namespace BestiaryApi.Domain.Entities
{
    public class BeastDetail
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string? ImagePath { get; set; } 
        public int BeastId { get; set; }
        public Beast Beast { get; set; } = null!;
    }
}
