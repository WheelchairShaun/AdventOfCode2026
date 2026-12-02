#!/usr/bin/env -S dotnet --
#:include helpers/startup.cs
#:include helpers/input.cs

using System;
using System.Collections;
using System.Text;

var input = Helpers.Startup.Run("""
rybryb
vrvbvg
groovyyoyo
roygbvroygbvroygbv
""");

string waypoints = "roygbv";

foreach (var program in input)
{
	var distance = RunProgram(waypoints, program);
	System.Console.WriteLine($"A robot with program {program} would travel a total distance of {distance}\n");

	(distance, string result) = RunMaxProgram(waypoints, program);
	System.Console.WriteLine($"The program {program} could be rearranged into {result}, a total distance of {distance}\n");
}

// Part 1
int RunProgram(string waypoints, string program)
{
	char position = 'r';
	int distance = 0;

	foreach (char wp in program)
	{
		distance += GetDistance(waypoints, position, wp);
		position = wp;
	}
	
	return distance;
}

// Part 2
(int, string) RunMaxProgram(string waypoints, string program)
{
	char position = 'r';
	int distance = 0;

	Dictionary<char, int> frequency = GetFrequencies(program);
	StringBuilder result = new();

	while (result.Length < program.Length)
        {
            char bestColor = '\0';
            int bestDistance = -1;

            foreach (var wp in frequency)
            {
                if (wp.Value == 0)
                    continue;

                int d = GetDistance(waypoints, position, wp.Key);

                if (d > bestDistance)
                {
                    bestDistance = d;
                    bestColor = wp.Key;
                }
            }
			result.Append(bestColor);
			distance+= bestDistance;
            frequency[bestColor]--;
            position = bestColor;
        }

        return (distance, result.ToString());

	
}

Dictionary<char, int> GetFrequencies(string program)
{
	Dictionary<char, int> f = new();

	foreach (char wp in program)
	{
		if (f.ContainsKey(wp) == false)
		{
			f.Add(wp, 0);
		}
		f[wp]++;
	}

	return f;
}

int GetDistance(string waypoints, char position, char wp)
{
	int d = 0;

	if (position.Equals(wp))
	{
		d = 6;
	}
	else
	{
		d = waypoints.IndexOf(wp) - waypoints.IndexOf(position);
		
		if (d < 0)
		{
			d = 6 + d;
		}
	}

	return d;
}