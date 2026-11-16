using Microsoft.EntityFrameworkCore;
using RawMvc.Core.Models;

namespace RawMvc.Core.Data;

public class PokemonContext : DbContext
{
    public PokemonContext(DbContextOptions<PokemonContext> options) : base(options)
    {
    }
    
    public DbSet<Pokemon> Pokemons { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pokemon>().ToTable("Pokemon");
    }
}