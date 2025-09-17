using HeroManager.Application.Dtos;
using HeroManager.Domain.Entities;

namespace HeroManager.Application.Mapping
{
    public static class HeroiMapping
    {
        public static HeroiDto ToDto(this Heroi h) =>
            new(h.Id, h.Nome, h.NomeHeroi, h.DataNascimento, h.Altura, h.Peso,
                h.HeroisSuperpoderes
                 .Select(hs => new SuperpoderDto(hs.Superpoder.Id, hs.Superpoder.SuperpoderNome, hs.Superpoder.Descricao))
                 .OrderBy(x => x.Nome).ToList());
    }
}
