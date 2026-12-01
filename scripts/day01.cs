#!/usr/bin/env -S dotnet --
#:include helpers/startup.cs
#:include helpers/input.cs

using System;

var input = Helpers.Startup.Run("""
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
""");

// Count occurrences of each ID
var containers = new Dictionary<int, int>();

foreach (var line in input)
{
	var id = int.Parse(line);
	if (containers.ContainsKey(id) == false)
	{
		containers.Add(id, 0);
	}
	containers[id]++;
}

Console.WriteLine($"The product of the three most often occurring container IDs is {MultiplyThreeMostOftenIds(containers)}.\n");
Console.WriteLine($"The product of the three least often occurring container IDs is {MultiplyThreeLeastOftenIds(containers)}.\n");

// Part 1
int MultiplyThreeMostOftenIds(Dictionary<int, int> counts)
{
	var topThree = counts.OrderByDescending(c => c.Value).Take(3);

	int product = 1;
	foreach (var c in topThree)
	{
		product *= c.Key;
	}

	return product;
}

// Part 2
int MultiplyThreeLeastOftenIds(Dictionary<int, int> counts)
{
	var topThree = counts.OrderBy(c => c.Value).Take(3);

	int product = 1;
	foreach (var c in topThree)
	{
		product *= c.Key;
	}

	return product;
}