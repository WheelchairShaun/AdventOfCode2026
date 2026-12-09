#!/usr/bin/env -S dotnet --
#:include helpers/startup.cs
#:include helpers/input.cs

var input = Helpers.Startup.Run("""
7-8
6-9,8
1-4,6
5-7,6,2
9-2,4
3-1
8-3
""");

Dictionary<int, HashSet<int>> lights = ParseLights(input);

int c = FindCenter(lights);

System.Console.WriteLine(c);

int FindCenter(Dictionary<int, HashSet<int>> lights)
{
	int center = 0;
	int bestMaxDistance = int.MaxValue;

	double n = lights.Count;
	int height = (int)Math.Sqrt(n);

	var corners = lights.Where(l => l.Value.Count == 2).Select(l => l.Key).ToList();
	var cornerDistances = corners.Select(corner => GetDistances(lights, corner)).ToList();

	foreach (int light in lights.Keys)
	{
		int maxDistance = cornerDistances.Max(d => d[light]);

		if (maxDistance < bestMaxDistance)
		{
			bestMaxDistance = maxDistance;
			center = light;
		}
	}

	return center;
}

Dictionary<int, int> GetDistances(
    Dictionary<int, HashSet<int>> graph,
    int start)
{
    var distances = new Dictionary<int, int>();
    var queue = new Queue<int>();

    distances[start] = 0;
    queue.Enqueue(start);

    while (queue.Count > 0)
    {
        int current = queue.Dequeue();

        foreach (int neighbor in graph[current])
        {
            if (distances.ContainsKey(neighbor))
                continue;

            distances[neighbor] = distances[current] + 1;
            queue.Enqueue(neighbor);
        }
    }

    return distances;
}

Dictionary<int, HashSet<int>> ParseLights(string[] input)
{
	Dictionary<int, HashSet<int>> grid = new();

	foreach(var line in input)
	{
		 var parts = line.Split('-', 2);

		 int light = int.Parse(parts[0]);
		 int[] wires = parts[1].Split(',').Select(int.Parse).ToArray();

		if (grid.ContainsKey(light) == false)
			grid.Add(light, new HashSet<int>());

		foreach (var w in wires)
		{
			grid[light].Add(w);

			if (grid.ContainsKey(w) == false)
				grid.Add(w, new HashSet<int>());
			grid[w].Add(light);
		}
	}

	return grid;
}

record Node(int Light, HashSet<int> Connections);