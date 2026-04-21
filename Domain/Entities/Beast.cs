namespace BestiaryApi.Domain.Entities
{
    public class Beast
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string ImagePath { get; set; } = null!;
        public DateTime CreateAt { get; set; }
        public ICollection<BeastDetail> Details { get; set; } = new List<BeastDetail>();
    }
}
