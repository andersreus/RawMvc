using System.Text.Json;
using RawMvc.Core.Interfaces;
using RawMvc.Core.Models;
using RawMvc.Core.Models.DTOs;

namespace RawMvc.Core.Services;

public class PokeApiService : IPokeApiService
{
    private string pokemonBaseUrl = "https://pokeapi.co/api/v2/pokemon/";
    private readonly IHttpClientFactory _clientFactory;
    private readonly IPokeRepository _pokeRepository;

    public PokeApiService(IHttpClientFactory clientFactory, IPokeRepository pokeRepository)
    {
        _clientFactory = clientFactory;
        _pokeRepository = pokeRepository;
    }
    
    public async Task<Pokemon> GetPokemonFromApi(int id)
    {
        var client = _clientFactory.CreateClient();
        var response = await client.GetAsync($"{pokemonBaseUrl + id}");
        response.EnsureSuccessStatusCode();

        var stream = await response.Content.ReadAsStreamAsync();

        var pokemon = await JsonSerializer.DeserializeAsync<Pokemon>(stream);
        
        // need to handle this properly
        if (pokemon is null)
        {
            return null;
        }
        
        return pokemon;
    }

    public async Task<IEnumerable<Pokemon>> GetFirstGenPokemons()
    {
        var client = CreateClient();
        var pokemonGameIndex = 1;
        // need to use AsyncEnumarable instead? 
        var firstGenPokemons = new List<Pokemon>();
        while (pokemonGameIndex < 152)
        {
            var response = await client.GetAsync($"{pokemonBaseUrl + pokemonGameIndex}");
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            var pokemon = await JsonSerializer.DeserializeAsync<Pokemon>(stream);
            if (pokemon is null)
            {
                return null;
            }
            firstGenPokemons.Add(pokemon);
            pokemonGameIndex++;
        }
        return firstGenPokemons;
    }

    public async Task<List<PokemonDto>> GetAllPokemons()
    {
        var pokemons = await _pokeRepository.GetAllPokemons();
        var dtos = await ConvertToPokemonModel(pokemons);
        return dtos;
    }

    public async Task<List<PokemonDto>> ConvertToPokemonModel(List<Pokemon> pokemons)
    {
        var pokemonDtos = pokemons.Select(pok => new PokemonDto
        {
            Id = pok.Id,
            Name = pok.Name,
            PokemonIndexNumber = pok.PokeDexId

        }).ToList();

        return pokemonDtos;
    }

    public async Task ImportFirstGenIntoDatabase()
    {
        var pokemons = await GetFirstGenPokemons();

        foreach (var pokemon in pokemons)
        {
            await _pokeRepository.InsertIntoDatabase(pokemon);
        }
    }

    public async Task DeletePokemon(int id)
    {
        var pokemon = await _pokeRepository.GetPokemon(id);
        await _pokeRepository.DeletePokemon(pokemon);
    }

    public async Task DeleteAllPokemons()
    {
        
    }

    public HttpClient CreateClient()
    {
        var client = _clientFactory.CreateClient();
        return client;
    }
}