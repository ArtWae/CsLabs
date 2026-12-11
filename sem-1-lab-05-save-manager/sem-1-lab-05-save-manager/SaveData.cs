using Newtonsoft.Json;

public class SaveData
{
    [JsonProperty("character", Required = Required.Always)]
    public string Character { get; set; } = "";

    [JsonProperty("map", Required = Required.Always)]
    public string Map { get; set; } = "";

    [JsonProperty("position", Required = Required.Always)]
    public Position Position { get; set; } = new Position();

    [JsonProperty("health", Required = Required.Always)]
    public int Health { get; set; }

    [JsonProperty("inventory", Required = Required.Always)]
    public List<string> Inventory { get; set; } = new List<string>();
}
