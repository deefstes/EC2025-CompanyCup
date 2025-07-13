namespace CompanyCup2025;

public static class Helpers
{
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


}