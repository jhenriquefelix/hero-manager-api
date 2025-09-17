using HeroManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HeroManager.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Heroi> Herois => Set<Heroi>();
    public DbSet<Superpoder> Superpoderes => Set<Superpoder>();
    public DbSet<HeroiSuperpoder> HeroisSuperpoderes => Set<HeroiSuperpoder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Heroi>(e =>
        {
            e.ToTable("Herois");
            e.HasKey(x => x.Id);
            e.Property(x => x.Nome).HasMaxLength(120).IsRequired();
            e.Property(x => x.NomeHeroi).HasMaxLength(120).IsRequired();
            e.Property(x => x.DataNascimento).IsRequired();
            e.Property(x => x.Altura).IsRequired();
            e.Property(x => x.Peso).IsRequired();
            e.HasIndex(x => x.NomeHeroi).IsUnique();
        });

        modelBuilder.Entity<Superpoder>(e =>
        {
            e.ToTable("Superpoderes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Descricao).HasMaxLength(250);
            e.Property(x => x.SuperpoderNome).HasMaxLength(50).IsRequired();
        });

        modelBuilder.Entity<HeroiSuperpoder>(e =>
        {
            e.ToTable("HeroisSuperpoderes");
            e.HasKey(x => new { x.HeroiId, x.SuperpoderId });
            e.HasOne(x => x.Heroi).WithMany(h => h.HeroisSuperpoderes)
                .HasForeignKey(x => x.HeroiId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Superpoder).WithMany(s => s.HeroisSuperpoderes)
                .HasForeignKey(x => x.SuperpoderId).OnDelete(DeleteBehavior.Cascade);
        });

        // Seed básico de superpoderes
        modelBuilder.Entity<Superpoder>().HasData(
            new Superpoder { Id = 1, SuperpoderNome = "Força sobre-humana", Descricao = "Músculos no talo." },
            new Superpoder { Id = 2, SuperpoderNome = "Voo", Descricao = "Voar e planar." },
            new Superpoder { Id = 3, SuperpoderNome = "Invisibilidade", Descricao = "Sumir da vista." }
        );
    }
}
