using HeroManager.Application.Abstractions;
using HeroManager.Application.Dtos;
using HeroManager.Application.Mapping;
using HeroManager.Domain.Abstractions;
using HeroManager.Domain.Entities;

namespace HeroManager.Application.Services;

public class HeroiService(IHeroiRepository herois, ISuperpoderRepository poderes, IUnitOfWork uow)
{
    public async Task<HeroiDto> CreateAsync(CreateHeroiDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome) ||
            string.IsNullOrWhiteSpace(dto.NomeHeroi) ||
            dto.SuperpoderIds is null || dto.SuperpoderIds.Count == 0)
            throw new ArgumentException("Campos obrigatórios ausentes.");

        if (await herois.ExistsNomeHeroiAsync(dto.NomeHeroi, null, ct))
            throw new InvalidOperationException("Nome de herói já em uso.");

        var encontrados = await poderes.GetByIdsAsync(dto.SuperpoderIds.Distinct(), ct);
        if (encontrados.Count != dto.SuperpoderIds.Distinct().Count())
            throw new ArgumentException("Há superpoder(es) inexistente(s).");

        var h = new Heroi
        {
            Nome = dto.Nome,
            NomeHeroi = dto.NomeHeroi,
            DataNascimento = dto.DataNascimento,
            Altura = dto.Altura,
            Peso = dto.Peso,
            HeroisSuperpoderes = encontrados.Select(p => new HeroiSuperpoder { SuperpoderId = p.Id }).ToList()
        };

        await herois.AddAsync(h, ct);
        await uow.SaveChangesAsync(ct);

        var recarregado = await herois.GetByIdWithPowersAsync(h.Id, ct);
        return recarregado!.ToDto();
    }

    public async Task<List<HeroiDto>> ListAsync(CancellationToken ct = default) =>
        (await herois.ListWithPowersAsync(ct)).Select(x => x.ToDto()).ToList();

    public async Task<HeroiDto?> GetAsync(int id, CancellationToken ct = default) =>
        (await herois.GetByIdWithPowersAsync(id, ct))?.ToDto();

    public async Task<HeroiDto?> UpdateAsync(int id, UpdateHeroiDto dto, CancellationToken ct = default)
    {
        var h = await herois.GetByIdWithPowersAsync(id, ct);
        if (h is null) return null;

        if (!string.IsNullOrWhiteSpace(dto.Nome)) h.Nome = dto.Nome;
        if (!string.IsNullOrWhiteSpace(dto.NomeHeroi))
        {
            if (await herois.ExistsNomeHeroiAsync(dto.NomeHeroi, id, ct))
                throw new InvalidOperationException("Nome de herói já em uso por outro registro.");
            h.NomeHeroi = dto.NomeHeroi;
        }
        if (dto.DataNascimento.HasValue) h.DataNascimento = dto.DataNascimento.Value;
        if (dto.Altura.HasValue) h.Altura = dto.Altura.Value;
        if (dto.Peso.HasValue) h.Peso = dto.Peso.Value;

        if (dto.SuperpoderIds is not null)
        {
            var encontrados = await poderes.GetByIdsAsync(dto.SuperpoderIds.Distinct(), ct);
            if (encontrados.Count != dto.SuperpoderIds.Distinct().Count())
                throw new ArgumentException("Há superpoder(es) inexistente(s).");

            h.HeroisSuperpoderes.Clear();
            foreach (var p in encontrados)
                h.HeroisSuperpoderes.Add(new HeroiSuperpoder { HeroiId = id, SuperpoderId = p.Id });
        }

        await uow.SaveChangesAsync(ct);
        return (await herois.GetByIdWithPowersAsync(id, ct))?.ToDto();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var h = await herois.GetByIdWithPowersAsync(id, ct);
        if (h is null) return false;
        herois.Remove(h);
        await uow.SaveChangesAsync(ct);
        return true;
    }
}
