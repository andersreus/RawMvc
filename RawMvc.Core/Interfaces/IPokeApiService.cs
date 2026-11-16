using RawMvc.Core.Models;
using RawMvc.Core.Models.DTOs;

namespace RawMvc.Core.Interfaces;

public interface IPokeApiService
{
    Task<Pokemon> GetPokemonFromApi(int id);
    Task<IEnumerable<Pokemon>> GetFirstGenPokemons();
    Task<List<PokemonDto>> GetAllPokemons();
    Task<List<PokemonDto>> ConvertToPokemonModel(List<Pokemon> pokemons);
    Task ImportFirstGenIntoDatabase();
    Task DeletePokemon(int id);
    Task DeleteAllPokemons();
}