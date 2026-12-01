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

List<int> containerIDs = new();

foreach (var line in input)
{
	containerIDs.Add(int.Parse(line));
}

System.Console.WriteLine($"The product of the three most often occurring container IDs is {MultiplyThreeMostOftenIDs(containerIDs)}");

// Part 1
int MultiplyThreeMostOftenIDs(List<int> ids)
{
	var counts = new Dictionary<int, int>();

	foreach (var id in ids)
	{
		if (!counts.ContainsKey(id))
			counts[id] = 0;

		counts[id]++;
	}

	var topThree = counts.OrderByDescending(kvp => kvp.Value).Take(3);

	int product = 1;
	foreach (var id in topThree)
	{
		product *= id.Key;
	}

	return product;
}