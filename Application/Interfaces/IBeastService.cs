using BestiaryApi.Domain.Entities;
using BestiaryApi.Infrastructure.Data;

namespace BestiaryApi.Application.Interfaces
{
    public interface IBeastService
    {
        Task<IEnumerable<Beast>> GetAll();
        Task<Beast?> GetById(int id);
        Task Create(Beast beast);
        Task Update(int id, Beast beast);
        Task Delete(int id);
        Task AddDetailToBeast(int beastId, BeastDetail detail);
    }
}
