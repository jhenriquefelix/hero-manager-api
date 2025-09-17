
using HeroManager.Domain.Entities;

namespace HeroManager.Domain.Abstractions
{
    public interface IHeroiRepository
    {
        Task<bool> ExistsNomeHeroiAsync(string nomeHeroi, int? ignoreId = null, CancellationToken ct = default);
        Task<Heroi?> GetByIdWithPowersAsync(int id, CancellationToken ct = default);
        Task<List<Heroi>> ListWithPowersAsync(CancellationToken ct = default);
        Task AddAsync(Heroi h, CancellationToken ct = default);
        void Remove(Heroi h);
    }
}
