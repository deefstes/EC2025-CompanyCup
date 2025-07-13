using System;

namespace CompanyCup2025;

public static class Helpers
{
    private static Dictionary<string, List<TimeSpan>> _timespans = [];

    public static List<List<int>> ToListOfLists(this int[,] array)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);

        var result = new List<List<int>>(rows);

        for (int i = 0; i < rows; i++)
        {
            var row = new List<int>(cols);
            for (int j = 0; j < cols; j++)
            {
                row.Add(array[i, j]);
            }
            result.Add(row);
        }

        return result;
    }

    public static int[,] To2DArray(this List<List<int>> list)
    {
        int rows = list.Select(c => c[0]).Max() + 1;
        int cols = list.Select(c => c[1]).Max() + 1;

        int[,] result = new int[rows, cols];

        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (list.Any(c => c[0] == row && c[1] == col))
                    result[row, col] = 1;
                else
                    result[row, col] = 0;
            }
        }

        return result;
    }

    public static int[,] MultiplyGrid(this int[,] array, int factor)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);

        int[,] result = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[i, j] = array[i, j] * factor;
            }
        }

        return result;
    }

    public static string FormatGrid(this List<List<int>> grid)
    {
        var lines = grid.Select(row =>
            "[ " + string.Join(", ", row.Select(val => val.ToString().PadLeft(2))) + " ]");
        return string.Join(",\r\n", lines);
    }

    public static int[,] MirrorExpand(this int[,] original)
    {
        int height = original.GetLength(0);
        int width = original.GetLength(1);

        int[,] result = new int[2 * height, 2 * width];

        for (int r = 0; r < height; r++)
        {
            for (int c = 0; c < width; c++)
            {
                int val = original[r, c];

                // Top-left: original
                result[r, c] = val;

                // Top-right: horizontal mirror
                result[r, 2 * width - 1 - c] = val;

                // Bottom-left: vertical mirror
                result[2 * height - 1 - r, c] = val;

                // Bottom-right: both mirrors
                result[2 * height - 1 - r, 2 * width - 1 - c] = val;
            }
        }

        return result;
    }

    public static int[,] DuplicateExpand(this int[,] original)
    {
        int height = original.GetLength(0);
        int width = original.GetLength(1);

        int[,] result = new int[2 * height, 2 * width];

        for (int r = 0; r < height; r++)
        {
            for (int c = 0; c < width; c++)
            {
                int val = original[r, c];

                // Top-lef
                result[r, c] = val;

                // Top-right
                result[r, c + width] = val;

                // Bottom-left
                result[r + height, c] = val;

                // Bottom-right
                result[r + height, c + width] = val;
            }
        }

        return result;
    }

    public static T TrackExecutionTime<T>(string captureGroup, Func<T> func, out TimeSpan elapsed)
    {
        if (!_timespans.ContainsKey(captureGroup))
            _timespans.Add(captureGroup, []);

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        T result = func();
        stopwatch.Stop();
        elapsed = stopwatch.Elapsed;
        _timespans[captureGroup].Add(stopwatch.Elapsed);

        return result;
    }

    public static void TrackExecutionTime(string captureGroup, Action action, out TimeSpan elapsed)
    {
        if (!_timespans.ContainsKey(captureGroup))
            _timespans.Add(captureGroup, []);

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        action();
        stopwatch.Stop();
        elapsed = stopwatch.Elapsed;
        _timespans[captureGroup].Add(stopwatch.Elapsed);
    }

    public static Dictionary<string, (double Max, double Min, double Avg)> TrackedExecutionTimes()
    {
        Dictionary<string, (double, double, double)> retval = [];

        foreach (var (key, value) in _timespans)
            retval.Add(
                key,
                (
                    value.Max(x => x.TotalMilliseconds),
                    value.Min(x => x.TotalMilliseconds),
                    value.Average(x => x.TotalMilliseconds)
                )
            );

        return retval;
    }
}