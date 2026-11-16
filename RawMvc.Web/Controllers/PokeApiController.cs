using Microsoft.AspNetCore.Mvc;
using RawMvc.Core.Interfaces;
using RawMvc.Core.Models;

namespace RawMvc.Web.Controllers;

[ApiController]
[Route("api/poke")]
public class PokeApiController : Controller
{
    private readonly IPokeApiService _pokeApiService;

    public PokeApiController(IPokeApiService pokeApiService)
    {
        _pokeApiService = pokeApiService;
    }
    [HttpGet("getPokes")]
    public async Task<IActionResult> GetAll()
    {
        var pokemons = await _pokeApiService.GetAllPokemons();
        return Ok(pokemons);
    }

    [HttpGet("getPoke")]
    public IActionResult GetOne(int id)
    {
        var pokemon = _pokeApiService.GetPokemonFromApi(id);
        return Ok(pokemon);
    }
    
    [HttpGet("getFirstGen")]
    public IActionResult GetFirstGen()
    {
        var pokemons = _pokeApiService.GetFirstGenPokemons();
        return Ok(pokemons);
    }

    [HttpPost("importFirstGen")]
    public async Task ImportFirstGenToDB()
    {
        await _pokeApiService.ImportFirstGenIntoDatabase();
    }

    [HttpDelete("deletePokemon")]
    public async Task DeletePokemon(int id)
    {
        await _pokeApiService.DeletePokemon(id);
    }
    
    [HttpDelete("deleteAllPokemons")]
    public async Task DeleteAllPokemons()
    {
        await _pokeApiService.DeleteAllPokemons();
    }
}