using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CompanyCup2025;

public class Zoo
{
    private Random _rng;
    private readonly int[,] _grid;
    private readonly int _size;
    private readonly List<Resource> _resources;
    private readonly bool _enableCompatibility;
    private readonly bool _enableInterestFactor;
    private readonly bool _enableBudget;
    private readonly bool _allowEmptyCells;
    private List<PlacedResource> _placedResources = [];

    [JsonPropertyName("zoo")]
    public List<List<int>> Output
    {
        get
        {
            return _grid.ToListOfLists();
        }
    }

    public Zoo(
        int size,
        List<Resource> availableResources,
        bool allowEmptyCells = false,
        bool enableCompatibility = false,
        bool enableInterestFactor = false,
        bool enableBudget = false)
    {
        _rng = new Random(123);

        _size = size;
        _grid = new int[size, size];

        _resources = availableResources;
        _allowEmptyCells = allowEmptyCells;
        _enableCompatibility = enableCompatibility;
        _enableInterestFactor = enableInterestFactor;
        _enableBudget = enableBudget;
    }

    public void Solve(int timeout)
    {
        var stopWatch = Stopwatch.StartNew();
        var nextCol = 0;
        var nextRow = 0;

        do
        {
            var lastPlacedResource = _placedResources.LastOrDefault();
            nextCol = lastPlacedResource is null
                ? 0
                : lastPlacedResource.Col + lastPlacedResource.Width;
            //nextRow = lastPlacedResource is null
            //    ? _size - 1
            //    : lastPlacedResource.Row + lastPlacedResource.Height;
            nextRow = _size - 1;

            if (nextCol >= _size)
            {
                // No more room for another resource, go back to first column
                nextCol = 0;
                nextRow = _size - 1;
            }

            PlacedResource? nextResource = null;

            do
            {
                nextResource = FindBestResource(nextRow, nextCol);

                if (nextResource is not null)
                {
                    PlaceResource(
                        nextResource.Resource,
                        nextResource.Orientation,
                        nextResource.Row,
                        nextResource.Col);
                }
                else
                {
                    nextCol++;
                }
            } while (nextCol < _size && nextResource is null);

            if (nextResource is not null)
                continue;
        } while (
            (nextCol < _size || nextRow < _size - 1)
            && (timeout == 0 || stopWatch.ElapsedMilliseconds < timeout));

        if (!_allowEmptyCells)
        {
            for (int i = 0; i < _size; i++)
            {
                for (int j = 0; j < _size; j++)
                {
                    if (_grid[i, j] == 0)
                    {
                        _grid[i, j] = 1;
                    }
                }
            }
        }

        Console.WriteLine($"Solved {_size}x{_size} zoo in {stopWatch.Elapsed}");
        Console.WriteLine($"Placed {_placedResources.Count}");
    }

    public string ToJsonString(bool custom)
    {
        var jsonString = "";

        if (custom)
        {
            jsonString = $"{{ \"zoo\":[\r\n{this.Output.FormatGrid()}\r\n]}}";
        }
        else
        {
            jsonString = JsonSerializer.Serialize(this, new JsonSerializerOptions
            {
                WriteIndented = true
            });
        }

        return jsonString;
    }

    private PlacedResource? FindBestResource(int row, int col)
    {
        var maxScore = 0L;
        PlacedResource? placedResource = null;

        for (int i = 0; i < _resources.Count; i++)
        {
            for (int orientation = 0; orientation < 4; orientation++)
            {
                // Check that resources can fit into remaining horizontal space
                if (col + _resources[i].Orientations[orientation].Width > _size)
                    continue;

                // Check that resource can fit into remaining vertical space
                var tryRow = row;
                while (tryRow + _resources[i].Orientations[orientation].Height > _size)
                {
                    tryRow--;
                }
                if (!CanPlaceResource(_resources[i], orientation, tryRow, col))
                    continue;

                // Start resource at height of last placed resource and drop it down until it
                // can go down no further before overlapping with another resource or going
                // out of bounds
                while (CanPlaceResource(_resources[i], orientation, tryRow, col))
                {
                    tryRow--;
                }

                // We tried lowering the resource until it could no longer be placed. So
                // raise it again by one row.
                tryRow++;

                var newPlacedResource = new PlacedResource
                {
                    Resource = _resources[i],
                    Orientation = orientation,
                    Row = tryRow,
                    Col = col,
                    Width = _resources[i].Orientations[orientation].Width,
                    Height = _resources[i].Orientations[orientation].Height,
                };

                var score = EvaluateScore(newPlacedResource);
                if (score > maxScore)
                {
                    placedResource = newPlacedResource;
                    maxScore = score;
                }
            }
        }

        return placedResource;
    }

    private long EvaluateScore(PlacedResource placedResource)
    {
        // Check if resource is directly adjacent to another resource of the same type
        if (placedResource.Resource.ResourceId != 1 && ViolatesIncompatibilityConstraint(placedResource.Resource, placedResource.Orientation, placedResource.Row, placedResource.Col, new List<int> { placedResource.Resource.ResourceId }, 1))
        {
            return -1;
        }

        // TODO: Write a proper heuristic
        return _rng.Next(0, 100);
    }

    public bool CanPlaceResource(
        Resource resource,
        int orientation,
        int row,
        int col)
    {
        var resourceGrid = resource.GridForOrientation(orientation);
        int resourceHeight = resource.Orientations[orientation].Height;
        int resourceWidth = resource.Orientations[orientation].Width;
        int zooHeight = _grid.GetLength(0);
        int zooWidth = _grid.GetLength(1);

        // Validate boundaries
        if (row < 0 || col < 0 || row + resourceHeight > zooHeight || col + resourceWidth > zooWidth)
        {
            return false;
        }

        // Ensure resource doesn't overlap with another resource
        for (int i = 0; i < resourceHeight; i++)
        {
            for (int j = 0; j < resourceWidth; j++)
            {
                int targetRow = row + i;
                int targetCol = col + j;

                if (resourceGrid[i, j] != 0 && _grid[targetRow, targetCol] != 0)
                {
                    return false; // would overlap with an existing resource
                }
            }
        }

        return true;
    }

    public bool ViolatesIncompatibilityConstraint(
        Resource resource,
        int orientation,
        int row,
        int col,
        List<int> incompatibleResources,
        int distance)
    {
        var resourceGrid = resource.GridForOrientation(orientation);
        int resourceHeight = resourceGrid.GetLength(0);
        int resourceWidth = resourceGrid.GetLength(1);
        int zooHeight = _grid.GetLength(0);
        int zooWidth = _grid.GetLength(1);

        // Validate boundaries
        if (row < 0 || col < 0 || row + resourceHeight > zooHeight || col + resourceWidth > zooWidth)
        {
            return true;
        }

        for (int i = 0; i < resourceHeight; i++)
        {
            for (int j = 0; j < resourceWidth; j++)
            {
                if (resourceGrid[i, j] == 0) continue;

                int centerRow = row + i;
                int centerCol = col + j;

                // Check Chebyshev radius around resource
                for (int dr = -distance; dr <= distance; dr++)
                {
                    for (int dc = -distance; dc <= distance; dc++)
                    {
                        int r = centerRow + dr;
                        int c = centerCol + dc;

                        if (r < 0 || r >= zooHeight || c < 0 || c >= zooWidth)
                            continue;

                        if (incompatibleResources.Contains(_grid[r, c]))
                            return true; // Too close to an incompatible resource
                    }
                }
            }
        }

        return false;
    }

    private void PlaceResource(
        Resource resource,
        int orientation,
        int row,
        int col)
    {
        var resourceGrid = resource.GridForOrientation(orientation);
        int resourceHeight = resource.Orientations[orientation].Height;
        int resourceWidth = resource.Orientations[orientation].Width;
        int zooHeight = _grid.GetLength(0);
        int zooWidth = _grid.GetLength(1);

        if (row < 0 || col < 0 || row + resourceHeight > zooHeight || col + resourceWidth > zooWidth)
        {
            throw new ArgumentException("Resource does not fit in the zoo at the specified position.");
        }

        // Place resource into the zoo
        for (int i = 0; i < resourceHeight; i++)
        {
            for (int j = 0; j < resourceWidth; j++)
            {
                if (resourceGrid[i, j] != 0)
                    _grid[row + i, col + j] = resourceGrid[i, j];
            }
        }

        _placedResources.Add(new PlacedResource
            {
                Resource = resource,
                Orientation = orientation,
                Row = row,
                Col = col,
                Width = resource.Orientations[orientation].Width,
                Height = resource.Orientations[orientation].Height,
                Index = _placedResources.Count,
            });

        Console.WriteLine($"{DateTime.Now.ToString("HH:mm:ss.fff")}: Placed resource {resource.ResourceId} at [{row},{col}]");
    }
}