using System.Text.Json.Serialization;

namespace RawMvc.Core.Models;

public class Pokemon
{
    public int Id { get; set; }
    [JsonPropertyName("id")]
    public int PokeDexId { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; }
}