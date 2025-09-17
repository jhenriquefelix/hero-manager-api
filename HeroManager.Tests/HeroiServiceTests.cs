using FluentAssertions;
using HeroManager.Application.Dtos;
using HeroManager.Application.Services;
using HeroManager.Infrastructure.Data;
using HeroManager.Infrastructure.Repositories;

namespace HeroManager.Tests;

public class HeroiServiceTests
{
    private static (HeroiService svc, AppDbContext db) BuildSut()
    {
        var f = new TestDbFactory();
        var db = f.Db;
        var herois = new HeroiRepository(db);
        var poderes = new SuperpoderRepository(db);
        var uow = new UnitOfWork(db);
        var svc = new HeroiService(herois, poderes, uow);
        return (svc, db);
    }

    [Fact]
    public async Task Create_deve_criar_heroi_com_poderes()
    {
        var (svc, db) = BuildSut();
        var dto = new CreateHeroiDto("Bruce Wayne", "Batman", new(1972, 2, 19), 1.88, 95,
            db.Superpoderes.Select(s => s.Id).Take(2).ToList());
        var res = await svc.CreateAsync(dto);
        res.NomeHeroi.Should().Be("Batman");
        res.Superpoderes.Should().HaveCount(2);
    }
}
