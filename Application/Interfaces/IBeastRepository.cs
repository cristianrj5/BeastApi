using BestiaryApi.Domain.Entities;

namespace BestiaryApi.Application.Interfaces
{
    public interface IBeastRepository
    {
        Task<Beast?> GetBeastById(int id);
        Task<IEnumerable<Beast>> GetAllBeast();
        Task AddBeast(Beast beast);
        Task UpdateBeast(int id, Beast beast);
        Task DeleteBeast(int id);
        Task AddDetail(BeastDetail detail);
    }
}
