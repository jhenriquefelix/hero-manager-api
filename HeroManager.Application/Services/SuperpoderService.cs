using HeroManager.Application.Abstractions;
using HeroManager.Application.Dtos;
using HeroManager.Application.Mapping;
using HeroManager.Domain.Abstractions;
using HeroManager.Domain.Entities;

namespace HeroManager.Application.Services;

public class SuperpoderService(ISuperpoderRepository repo)
{
    public async Task<List<SuperpoderDto>> ListAsync(CancellationToken ct = default)
    {
        var itens = await repo.ListAsync(ct);
        return itens
            .OrderBy(s => s.SuperpoderNome)
            .Select(s => new SuperpoderDto(s.Id, s.SuperpoderNome, s.Descricao))
            .ToList();
    }

    public async Task<SuperpoderDto?> GetAsync(int id, CancellationToken ct = default)
    {
        var item = await repo.GetByIdAsync(id, ct);
        return item is null ? null : new SuperpoderDto(item.Id, item.SuperpoderNome, item.Descricao);
    }
}
