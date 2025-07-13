namespace CompanyCup2025;

using System.Text.Json;
using System.Text.Json.Serialization;

public class ResourceFile
{
    [JsonPropertyName("resources")]
    public List<Resource> Resources { get; set; }
}

public class Resource
{
    [JsonPropertyName("resource_id")]
    public int ResourceId { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("type")]
    public string Type { get; set; }

    [JsonPropertyName("bounding_box")]
    public int BoundingBox { get; set; }

    [JsonPropertyName("cost")]
    public int Cost { get; set; }

    [JsonPropertyName("interest_factor")]
    public int InterestFactor { get; set; }

    [JsonPropertyName("incompatible_with")]
    public List<int> IncompatibleWith { get; set; }

    [JsonPropertyName("orientations")]
    public List<Orientation> Orientations { get; set; }

    public static List<Resource> FromJson(string json) => JsonSerializer.Deserialize<ResourceFile>(json).Resources;

    public static List<Resource> FromFile(string fileName) => JsonSerializer.Deserialize<ResourceFile>(File.ReadAllText(fileName)).Resources;

    public int[,] GridForOrientation(int orientation)
    {
        return Orientations[orientation].Grid.MultiplyGrid(ResourceId);
    }
}

public class Orientation
{
    private List<List<int>> _cells = [];

    [JsonPropertyName("rotation")]
    public int Rotation { get; set; }

    [JsonIgnore]
    public int[,] Grid { get; private set; }

    [JsonIgnore]
    public int Height => Grid.GetLength(0);

    [JsonIgnore]
    public int Width => Grid.GetLength(1);

    [JsonPropertyName("cells")]
    public List<List<int>> Cells
    {
        get => _cells;
        set
        {
            _cells = value;
            Grid = _cells.To2DArray();
        }
    }
}

public class PlacedResource
{
    public required Resource Resource;
    public required int Orientation;
    public required int Row;
    public required int Col;
    public required int Width;
    public required int Height;
    public int Index;

    public int[,] Grid => Resource.GridForOrientation(Orientation);
}