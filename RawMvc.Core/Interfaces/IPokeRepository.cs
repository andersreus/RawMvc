using RawMvc.Core.Models;

namespace RawMvc.Core.Interfaces;

public interface IPokeRepository
{
    Task InsertIntoDatabase(Pokemon pokemon);
    Task DeletePokemon(Pokemon pokemon);
    Task<Pokemon> GetPokemon(int id);
    Task<List<Pokemon>> GetAllPokemons();
}