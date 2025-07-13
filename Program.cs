using System.Text.Json;
using System;

namespace CompanyCup2025;

internal class Program
{
    static void Main(string[] args)
    {
        var resources = Resource.FromFile("resources.json");

        var level1 = new Zoo(
            size: 50,
            availableResources: [.. resources.Where(r => new List<int> { 1, 3, 4, 6, 9, 10, 11, 14, 15, 20, 21 }.Contains(r.ResourceId))],
            allowEmptyCells: true);
        //level1.Solve(1000);
        //File.WriteAllText("level1.txt", level1.ToJsonString(true));

        var level2 = new Zoo(
            size: 100,
            availableResources: [.. resources.Where(r => new List<int> { 1, 4, 6, 9, 10, 11, 21, 20, 2, 3, 5, 7, 8, 12, 13, 14, 15, 16, 17, 18, 19, 22 }.Contains(r.ResourceId))],
            enableCompatibility: true,
            allowEmptyCells: true);
        level2.Solve(5000);
        File.WriteAllText("level2.txt", level2.ToJsonString(true));

        var level3 = new Zoo(
            size: 300,
            availableResources: resources,
            enableCompatibility: true,
            enableInterestFactor: true,
            allowEmptyCells: true);
        //level3.Solve(10000);
        //File.WriteAllText("level3.txt", level3.ToJsonString(true));

        var level4 = new Zoo(
            size: 800,
            availableResources: resources,
            enableCompatibility: true,
            enableInterestFactor: true,
            enableBudget: true,
            allowEmptyCells: true);
        //level4.Solve(10000);
        //File.WriteAllText("level4.txt", level4.ToJsonString(true));
    }
}
