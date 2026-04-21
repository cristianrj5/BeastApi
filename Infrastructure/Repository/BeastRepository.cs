
using BestiaryApi.Application.Interfaces;
using BestiaryApi.Domain.Entities;
using BestiaryApi.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BestiaryApi.Infrastructure.Repository
{
    public class BeastRepository : IBeastRepository
    {
        private readonly AppDbContext _context;

        public BeastRepository(AppDbContext context) { _context = context; }

        public async Task<Beast?> GetBeastById(int id)
        {
            return await _context.Beasts
                .Include(b=>b.Details)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Beast>> GetAllBeast()
        {
            return await _context.Beasts.ToListAsync();
        }

        public async Task AddBeast(Beast beast)
        {
            _context.Beasts.Add(beast);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBeast(int id, Beast beast)
        {
            var existing = await _context.Beasts.FindAsync(id);
            if (existing == null) return;

            existing.Name = beast.Name;
            existing.Description = beast.Description;
        }

        public async Task DeleteBeast(int id)
        {
            var beast = await _context.Beasts.FindAsync(id);
            if (beast == null) return;

            _context.Beasts.Remove(beast);
            await _context.SaveChangesAsync();
        }

        public async Task AddDetail(BeastDetail detail)
        {
            _context.Set<BeastDetail>().Add(detail);
            await _context.SaveChangesAsync();
        }

    }
}
