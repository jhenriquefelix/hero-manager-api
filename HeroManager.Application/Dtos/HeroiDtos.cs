using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeroManager.Application.Dtos
{
    public record CreateHeroiDto(string Nome, string NomeHeroi, DateTime DataNascimento,
                                 double Altura, double Peso, List<int> SuperpoderIds);

    public record UpdateHeroiDto(string? Nome, string? NomeHeroi, DateTime? DataNascimento,
                                 double? Altura, double? Peso, List<int>? SuperpoderIds);

    public record SuperpoderDto(int Id, string Nome, string? Descricao);

    public record HeroiDto(int Id, string Nome, string NomeHeroi, DateTime DataNascimento,
                           double Altura, double Peso, List<SuperpoderDto> Superpoderes);
}
