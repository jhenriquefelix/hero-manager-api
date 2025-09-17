using HeroManager.Domain.Abstractions;
using HeroManager.Domain.Entities;
using HeroManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HeroManager.Infrastructure.Repositories;

public class HeroiRepository(AppDbContext db) : IHeroiRepository
{
    public async Task<bool> ExistsNomeHeroiAsync(string nomeHeroi, int? ignoreId = null, CancellationToken ct = default)
        => await db.Herois.AnyAsync(h => h.NomeHeroi == nomeHeroi && (!ignoreId.HasValue || h.Id != ignoreId), ct);

    public async Task<Heroi?> GetByIdWithPowersAsync(int id, CancellationToken ct = default)
        => await db.Herois
            .Include(h => h.HeroisSuperpoderes).ThenInclude(hs => hs.Superpoder)
            .FirstOrDefaultAsync(h => h.Id == id, ct);

    public async Task<List<Heroi>> ListWithPowersAsync(CancellationToken ct = default)
        => await db.Herois
            .Include(h => h.HeroisSuperpoderes).ThenInclude(hs => hs.Superpoder)
            .OrderBy(h => h.NomeHeroi).ToListAsync(ct);

    public async Task AddAsync(Heroi h, CancellationToken ct = default) => await db.Herois.AddAsync(h, ct);

    public void Remove(Heroi h) => db.Herois.Remove(h);
}
