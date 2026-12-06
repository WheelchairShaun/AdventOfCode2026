#!/usr/bin/env -S dotnet --
#:include helpers/startup.cs
#:include helpers/input.cs

var input = Helpers.Startup.Run("""
rgbrgbrgbr
?rv
o??v???y
??bg?v??
??b?????
???
""");

int instructions = 0;

foreach (string barcode in input)
{
	instructions += FindFewestInstructions(barcode);
}

System.Console.WriteLine($"The total number of required instructions is {instructions}\n");

instructions = FindFewestInstructions(string.Concat(input));

System.Console.WriteLine($"The total number of required instructions to reprint the single giant barcode is {instructions}\n");

int FindFewestInstructions(string barcode)
{
	char[] bc = [];
	int size = Math.Max(1, barcode.Where(c => c is not '?').Distinct().Count());

	while (size <= barcode.Length)
	{
		bool conflict = false;
		int r = barcode.Length % size;
		int padded = r is 0 ? barcode.Length : barcode.Length + (size - r);

		List<string> chunks = barcode.PadRight(padded, '?').Chunk(size).Select(c => new string(c)).ToList();
		bc = new char[size];

		for (int i = 0; i < size; i++)
		{
			List<char> columns = chunks.Select(c => c[i]).Where(c => c is not '?').Distinct().ToList();

			if (columns.Count > 1)
			{
				conflict = true;
				break;
			}

			bc[i] = columns.Count == 1 ? columns[0] : '?';
		}

		if (!conflict)
			break;
		size++;
	}

	return bc.Length;
}