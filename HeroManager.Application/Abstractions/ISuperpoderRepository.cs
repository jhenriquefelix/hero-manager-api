
using HeroManager.Domain.Entities;

namespace HeroManager.Application.Abstractions
{
    public interface ISuperpoderRepository
    {
        Task<List<Superpoder>> ListAsync(CancellationToken ct = default);
        Task<Superpoder?> GetByIdAsync(int id, CancellationToken ct = default); 
        Task<List<Superpoder>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    }
}
