using Newtonsoft.Json;

public class Position
{
    [JsonProperty("x", Required = Required.Always)]
    public int X { get; set; }

    [JsonProperty("y", Required = Required.Always)]
    public int Y { get; set; }
}
