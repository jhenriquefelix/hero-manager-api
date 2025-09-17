using HeroManager.Application.Abstractions;
using HeroManager.Domain.Entities;
using HeroManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HeroManager.Infrastructure.Repositories;

public class SuperpoderRepository(AppDbContext db) : ISuperpoderRepository
{
    public Task<List<Superpoder>> ListAsync(CancellationToken ct = default) =>
           db.Superpoderes.OrderBy(s => s.SuperpoderNome).ToListAsync(ct);

    public Task<Superpoder?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Superpoderes.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<List<Superpoder>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default) =>
        db.Superpoderes.Where(s => ids.Contains(s.Id)).ToListAsync(ct);
}
