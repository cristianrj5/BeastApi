using BestiaryApi.Application.Interfaces;
using BestiaryApi.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BestiaryApi.Application.Services
{
    public class BeastService : IBeastService
    {
        private readonly IBeastRepository _repository;

        public BeastService(IBeastRepository repository) { _repository = repository; }


        public Task<IEnumerable<Beast>> GetAll()
        {
            return _repository.GetAllBeast();
        }

        public Task<Beast?> GetById(int id)
        {
            return _repository.GetBeastById(id);
        }
        public Task Create(Beast beast)
        {
            return _repository.AddBeast(beast);
        }

        public Task Delete(int id)
        {
            return _repository.DeleteBeast(id);
        }

        public Task Update(int id, Beast beast)
        {
            return _repository.UpdateBeast(id, beast);
        }

        public async Task AddDetailToBeast(int beastId, BeastDetail detail)
        {
            detail.BeastId = beastId;

            await _repository.AddDetail(detail);
        }
    }
}
