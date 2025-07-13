using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CompanyCup2025;

public class Zoo
{
    private Random _rng;
    private int[,] _grid;
    private int _size;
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

    public void Solve(TimeSpan? timeout)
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
                //var baseUtilization = UtilizationHeuristic(_grid);
                var baseUtilization = Helpers.TrackExecutionTime(
                    "UtilizationHeuristic",
                    () => UtilizationHeuristic(_grid),
                    out var _);

                //nextResource = FindBestResource(nextRow, nextCol, baseUtilization);
                nextResource = Helpers.TrackExecutionTime(
                    "FindBestResource",
                    () => FindBestResource(nextRow, nextCol, baseUtilization),
                    out var _);

                if (nextResource is not null)
                {
                    //_grid = PlaceResource(
                    //    nextResource.Resource,
                    //    nextResource.Orientation,
                    //    nextResource.Row,
                    //    nextResource.Col,
                    //    false);

                    _grid = Helpers.TrackExecutionTime(
                        "PlaceResource",
                        () => PlaceResource(
                            nextResource.Resource,
                            nextResource.Orientation,
                            nextResource.Row,
                            nextResource.Col,
                            false),
                        out var _);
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
            && (timeout is null || stopWatch.Elapsed < timeout));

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

    public void DoubleQuadrupleThatThang()
    {
        //_grid = _grid.MirrorExpand().MirrorExpand();
        _grid = _grid.DuplicateExpand().DuplicateExpand();
        _size = 4 * _size;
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

    private PlacedResource? FindBestResource(int row, int col, double baseUtilizationScore = 0)
    {
        var maxScore = 0.0;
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

                var canPlaceResource = Helpers.TrackExecutionTime(
                    "CanPlaceResource",
                    () => CanPlaceResource(_resources[i], orientation, tryRow, col),
                    out var _);

                if (!canPlaceResource)
                    continue;

                // Start resource at height of last placed resource and drop it down until it
                // can go down no further before overlapping with another resource or going
                // out of bounds
                //while (CanPlaceResource(_resources[i], orientation, tryRow, col))
                while (Helpers.TrackExecutionTime(
                    "CanPlaceResource",
                    () => CanPlaceResource(_resources[i], orientation, tryRow, col),
                    out var _))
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

                //var score = ScoreHeuristic(baseUtilizationScore, newPlacedResource);
                var score = Helpers.TrackExecutionTime(
                    "ScoreHeuristic",
                    () => ScoreHeuristic(baseUtilizationScore, newPlacedResource),
                    out var _);

                if (score > maxScore)
                {
                    placedResource = newPlacedResource;
                    maxScore = score;
                }
            }
        }

        return placedResource;
    }

    private double CalcScore()
    {
        var utilizationHeuristic = Helpers.TrackExecutionTime(
            "UtilizationHeuristic",
            () => UtilizationHeuristic(_grid),
            out var _);

        var resourceBalanceMultiplier = Helpers.TrackExecutionTime(
            "ResourceBalanceMultiplier",
            () => ResourceBalanceMultiplier(null),
            out var _);

        var baseScore = utilizationHeuristic * resourceBalanceMultiplier;

        return baseScore;
    }

    private double ScoreHeuristic(double utilisationScore, PlacedResource placedResource)
    {
        // Check if resource is directly adjacent to another resource of the same type
        if (Helpers.TrackExecutionTime(
            "ViolatesIncompatibilityConstraint",
            () => ViolatesIncompatibilityConstraint(placedResource.Resource, placedResource.Orientation, placedResource.Row, placedResource.Col, new List<int> { placedResource.Resource.ResourceId }, 1),
            out var _))
        {
            return -1;
        }

        // Check if resource is within exclusion radius of incompatible resource
        if (_enableCompatibility
            && Helpers.TrackExecutionTime(
                "ViolatesIncompatibilityConstraint",
                () => ViolatesIncompatibilityConstraint(placedResource.Resource, placedResource.Orientation, placedResource.Row, placedResource.Col, placedResource.Resource.IncompatibleWith, 5),
                out var _))
        {
            return -1;
        }

        //return _rng.Next(0, 100);

        //var extraUtilisation = UtilizationHeuristic(placedResource.Grid);
        var extraUtilisation = Helpers.TrackExecutionTime(
            "UtilizationHeuristic",
            () => UtilizationHeuristic(placedResource.Grid),
            out var _);

        var resourceBalanceMultiplier = Helpers.TrackExecutionTime(
            "ResourceBalanceMultiplier",
            () => ResourceBalanceMultiplier(placedResource),
            out var _);

        var grossScore = (utilisationScore + extraUtilisation) * resourceBalanceMultiplier;

        if (_enableInterestFactor)
        {
            //var interestScore = InterestFactorHeuristic(placedResource);
            var interestScore = Helpers.TrackExecutionTime(
                "InterestFactorHeuristic",
                () => InterestFactorHeuristic(placedResource),
                out var _);

            grossScore = (long)(interestScore * grossScore / 10000);
        }

        if (_enableBudget)
        {
            grossScore = grossScore / (1 + (placedResource.Resource.Cost / 10000000.0));
        }
        return grossScore;
    }

    private double InterestFactorHeuristic(PlacedResource placedResource)
    {
        var minR = placedResource.Row - 10;
        var maxR = placedResource.Row + placedResource.Height + 10;
        var minC = placedResource.Col - 10;
        var maxC = placedResource.Col + placedResource.Width + 10;

        var neighbours = _placedResources
            .Where(r => r.Row >= minR && r.Row <= maxR & r.Col >= minC && r.Col <= maxC)
            .Select(r => r.Resource);

        return neighbours.Select(n => n.InterestFactor * 0.1).Sum();
    }

    private static double UtilizationHeuristic(int[,] grid)
    {
        var populated = 0.0;

        for (int r = 0; r < grid.GetLength(0); r++)
            for (int c = 0; c < grid.GetLength(1); c++)
            {
                if (grid[r, c] > 1)
                    populated++;
            }

        return populated;
    }

    private double ResourceBalanceMultiplier(PlacedResource? evaluatedResource)
    {
        var resources = _placedResources;

        if (evaluatedResource is not null)
            resources.Add(evaluatedResource);

        var uniqueResources = resources
            .Select(r => r.Resource.ResourceId)
            .Distinct();

        var totalResources = resources.Count;
        var totalUniqueResources = uniqueResources.Count();

        var proportions = uniqueResources.Select(resourceId => resources.Where(r => r.Resource.ResourceId == resourceId).Count() / totalUniqueResources);

        var simpsons = proportions.Select(p => (double)p * (double)p).Sum();

        return (totalUniqueResources + (1 / simpsons)) / 2.0;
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

        // Pathways can't have incompatibilities
        if (resource.ResourceId == 1)
            return false;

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

    private int[,] PlaceResource(
        Resource resource,
        int orientation,
        int row,
        int col,
        bool dryRun)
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

        // Make a deep copy of the large array
        int[,] result = new int[zooHeight, zooWidth];
        for (int i = 0; i < zooHeight; i++)
        {
            for (int j = 0; j < zooWidth; j++)
            {
                result[i, j] = _grid[i, j];
            }
        }

        // Place resource into the copy
        for (int i = 0; i < resourceHeight; i++)
        {
            for (int j = 0; j < resourceWidth; j++)
            {
                if (resourceGrid[i, j] != 0)
                    result[row + i, col + j] = resourceGrid[i, j];
            }
        }

        if (!dryRun)
        {
            var index = _placedResources.Count;
            _placedResources.Add(new PlacedResource
            {
                Resource = resource,
                Orientation = orientation,
                Row = row,
                Col = col,
                Width = resource.Orientations[orientation].Width,
                Height = resource.Orientations[orientation].Height,
                Index = index,
            });

            Console.WriteLine($"{DateTime.Now.ToString("HH:mm:ss.fff")}: Placed resource {index} (id:{resource.ResourceId.ToString().PadLeft(2)}) at [{row},{col}]");
        }

        return result;
    }
}