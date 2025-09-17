using HeroManager.Application.Abstractions;
using System;

namespace HeroManager.Infrastructure.Data;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
