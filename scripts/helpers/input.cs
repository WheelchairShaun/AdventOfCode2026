namespace Helpers;

public static class Input
{
	/// <summary>
	/// Reads the input from a file if it exists, otherwise uses the provided test input.
	/// </summary>
	/// <param name="testInput">The test input to use if the file does not exist.</param>
	/// <param name="path">The path to the input file.</param>
	/// <returns>The input lines as an array of strings.</returns>
	public static string[] ReadInputFromFile(string testInput, string path = "")
	{
		if (File.Exists(path))
		{
			return File.ReadAllLines(path);
		}

		var lines = testInput.Split(System.Environment.NewLine);
		return lines;
	}

	/// <summary>
	/// Reads the input from a file if it exists, otherwise uses the provided test input.
	/// </summary>
	/// <param name="testInput">The test input to use if the file does not exist.</param>
	/// <param name="path">The path to the input file.</param>
	/// <returns>The input as a single string.</returns>
	public static string GetInputFromFileAsString(string testInput, string path = "")
	{
		if (File.Exists(path))
		{
			return File.ReadAllText(path);
		}

		return testInput;
	}
}