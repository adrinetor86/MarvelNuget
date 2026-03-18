using Newtonsoft.Json;

namespace MarvelComicsAJ.Models;

public class ComicsList
{
    [JsonProperty("items")]
    public List<Comic> Items { get; set; }
}