using System;
using System.IO;
using SocialNetworkProject;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("--- Social Network Influencer Analysis ---\n");

        //process unweighted network
        ProcessNetwork("unweighted_network.csv", isWeighted: false);

        //process weighted network
        ProcessNetwork("weighted_network.csv", isWeighted: true);

        Console.WriteLine("\nAnalysis Complete. Press any key to exit.");
        Console.ReadKey();
    }

    static void ProcessNetwork(string filePath, bool isWeighted)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: {filePath} not found.");
            return;
        }

        var graph = new Graph<string>();
        string[] lines = File.ReadAllLines(filePath);

        if (lines.Length == 0) return;

        //check if line starts with "node" to skip header
        int startLine = lines[0].ToLower().Contains("node") ? 1 : 0;

        for (int i = startLine; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i])) continue;

            var parts = lines[i].Split(',');
            if (parts.Length < 2) continue;

            string u = parts[0].Trim('"').Trim();
            string v = parts[1].Trim('"').Trim();

            double w = 1.0;
            
            if (isWeighted && parts.Length >= 3)
            {
                double.TryParse(parts[2].Trim('"').Trim(), out w);
            }

            graph.AddEdge(u, v, w);
        }

        Console.WriteLine($"Results for {filePath}:");
        var strategy = isWeighted ? (IPathfindingStrategy<string>)new DijkstraStrategy<string>()
                                  : new BFSStrategy<string>();

        foreach (var node in graph.GetAllNodes())
        {
            double score = graph.CalculateInfluenceScore(node, strategy);
            Console.WriteLine($"Node: {node.PadRight(10)} | Influence Score: {score:F4}");
        }
        Console.WriteLine("------------------------------------------");
    }
}