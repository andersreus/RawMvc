using Microsoft.EntityFrameworkCore;
using RawMvc.Core.Data;
using RawMvc.Core.Interfaces;
using RawMvc.Core.Models;

namespace RawMvc.Core.Repositories;

public class PokeRepository : IPokeRepository
{
    private readonly PokemonContext _dbContext;
    
    public PokeRepository(PokemonContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task InsertIntoDatabase(Pokemon pokemon)
    {
        await _dbContext.AddAsync(pokemon);
        await _dbContext.SaveChangesAsync();
    }

    public async Task DeletePokemon(Pokemon pokemon)
    {
        _dbContext.Remove(pokemon);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<Pokemon> GetPokemon(int id)
    {
        var pokemon = await _dbContext.Pokemons.FirstOrDefaultAsync(p => p.PokeDexId == id);
        return pokemon;
    }

    public async Task<List<Pokemon>> GetAllPokemons()
    {
        var pokemons = await _dbContext.Pokemons.ToListAsync();
        return pokemons;
    }
}