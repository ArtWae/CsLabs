using Newtonsoft.Json;

public class SaveEntry
{
    [JsonProperty("name", Required = Required.Always)]
    public string Name { get; set; } = "";

    [JsonProperty("file", Required = Required.Always)]
    public string FileName { get; set; } = "";

    [JsonProperty("updatedAt", Required = Required.Always)]
    public DateTime UpdatedAt { get; set; }
}
