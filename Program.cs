namespace CompanyCup2025;

internal class Program
{
    static void Main(string[] args)
    {
        var resources = Resource.FromFile("resources.json");

        var level1 = new Zoo(
            size: 50,
            availableResources: [.. resources.Where(r => new List<int> { 1, 3, 4, 6, 9, 10, 11, 14, 15, 20, 21 }.Contains(r.ResourceId))],
            allowEmptyCells: false);
        //level1.Solve(TimeSpan.FromSeconds(1));
        //File.WriteAllText("level1.txt", level1.ToJsonString(true));

        var level2 = new Zoo(
            size: 100,
            availableResources: [.. resources.Where(r => new List<int> { 1, 4, 6, 9, 10, 11, 21, 20, 2, 3, 5, 7, 8, 12, 13, 14, 15, 16, 17, 18, 19, 22 }.Contains(r.ResourceId))],
            enableCompatibility: true,
            allowEmptyCells: false);
        //level2.Solve(TimeSpan.FromSeconds(5));
        //File.WriteAllText("level2.txt", level2.ToJsonString(true));

        var level3 = new Zoo(
            size: 300,
            availableResources: resources,
            enableCompatibility: true,
            enableInterestFactor: true,
            allowEmptyCells: false);
        //level3.Solve(TimeSpan.FromMinutes(10));
        //File.WriteAllText("level3.txt", level3.ToJsonString(true));

        // For level 4, let's just solve a 200x200 zoo and then mirror it twice along the x and y axes 
        var level4 = new Zoo(
            size: 200,
            availableResources: resources,
            enableCompatibility: true,
            enableInterestFactor: true,
            enableBudget: true,
            allowEmptyCells: false);
        level4.Solve(TimeSpan.FromMinutes(10));
        level4.DoubleQuadrupleThatThang();
        File.WriteAllText("level4.txt", level4.ToJsonString(true));

        foreach (var (captureGroup, value) in Helpers.TrackedExecutionTimes())
        {
            Console.WriteLine(
                $"Execution time for {captureGroup} (max/min/avg): {value.Max:F2}ms / {value.Min:F2}ms / {value.Avg:F2}ms",
                captureGroup,
                value.Max,
                value.Min,
                value.Avg
            );
        }
    }
}
