#!/usr/bin/env -S dotnet --
#:include helpers/startup.cs
#:include helpers/input.cs
#:include helpers/grid.cs

using System.Reflection.Metadata;

var input = Helpers.Startup.Run("""
#.###
.##.#
##.##
.#.#.
.##.#
""");

var map = Helpers.Grid.CreateGrid(input);

// Find all trees
HashSet<(int x, int y)> trees = FindAllTrees(map);

//trees.ToList().ForEach(t => Console.WriteLine($"{t.x}, {t.y}"));

int squares = FindTreeSquares(map, trees);

System.Console.WriteLine($"This map contains {squares} squares.\n\n");

int rotated = FindRotatedSquares(trees);

System.Console.WriteLine($"This map contains {rotated} rotated squares.\n");

int FindTreeSquares(char[,] map, HashSet<(int x, int y)> trees)
{
	int count = 0;

	var t = trees.ToList();

	for (int i = 0; i < t.Count; i++)
	{
		for (int j = i + 1; j < t.Count; j++)
		{
			var tl = t[i];
			var tr = t[j];

			// same row?
			if (tl.y != tr.y)
				continue;
			
			//Console.WriteLine($"Potential top edge: ({tl.x},{tl.y}) -> ({tr.x},{tr.y})");

			if (DoesTopEdgeCompleteSquare(tl, tr, trees))
				count++;
		}
	}

	return count;
}

int FindRotatedSquares(HashSet<(int x, int y)> trees)
{
	int count = 0;

	var t = trees.ToList();

	for (int i = 0; i < t.Count; i++)
	{
		for (int j = i + 1; j < t.Count; j++)
		{
			var p1 = t[i];
			var p2 = t[j];

			if (((p1.x + p2.x) & 1) != ((p1.y + p2.y) & 1))
				continue;
			
			if (DoesCompleteRotatedSquare(p1, p2, trees))
				count++;
		}
	}

	return count / 2;
}

bool DoesTopEdgeCompleteSquare((int x, int y) topLeft, (int x, int y) topRight, HashSet<(int x, int y)> trees)
{
	int s = Math.Abs(topRight.x - topLeft.x);

	var bottomLeft  = (topLeft.x, topLeft.y + s);
	var bottomRight = (topRight.x, topRight.y + s);

	return (trees.Contains(bottomLeft) && trees.Contains(bottomRight));
}

bool DoesCompleteRotatedSquare((int x, int y) p1, (int x, int y) p2, HashSet<(int x, int y)> trees)
{
	var p3 = ((p1.x + p2.x - (p1.y - p2.y)) / 2, (p1.y + p2.y + (p1.x - p2.x)) / 2);
	var p4 = ((p1.x + p2.x + (p1.y - p2.y)) / 2, (p1.y + p2.y - (p1.x - p2.x)) / 2);

	return (trees.Contains(p3) && trees.Contains(p4));
}

HashSet<(int x, int y)> FindAllTrees(char[,] map)
{
	var result = new HashSet<(int x, int y)>();

	int width  = map.GetLength(0); // x dimension
	int height = map.GetLength(1); // y dimension

	for (int x = 0; x < width; x++)
	{
		for (int y = 0; y < height; y++)
		{
			if (map[x, y].Equals('#'))
				result.Add((x, y));
		}
	}

	return result;
}