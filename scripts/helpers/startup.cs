namespace Helpers;

public static class Startup
{
	/// <summary>
    /// Initializes the solution by reading the input from a file or using the provided test input.
    /// </summary>
	public static string[] Run(string testInput)
	{
		var args = Environment.GetCommandLineArgs();
		string path = "";
		string puzzleFolder = "puzzles";

		if (args.Length == 1)
		{
			// Get the path to the input file from the command line arguments
			string filename = args[0];
			string day = Path.GetFileNameWithoutExtension(filename);
			path = Path.Combine(puzzleFolder, $"{day}.puzzle");

			return Input.ReadInputFromFile(testInput, path);
		}
		else
		{
			Console.WriteLine("No input file specified. Using test input.\n");
			return Input.ReadInputFromFile(testInput, path);
		}
	}
}