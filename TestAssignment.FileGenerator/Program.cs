using TestAssignment.Core;

const long DefaultFileSize = 100 * 1024;
const string DefaultFileName = "Test data.txt";

long fileSize;
string fileName;

Console.WriteLine("=== TEST FILE GENERATOR ===");

Console.WriteLine($"Enter file size (ENTER = {DefaultFileSize} bytes):");
string? fileSizeInput = Console.ReadLine();
if (!long.TryParse(fileSizeInput, out fileSize))
{
	fileSize = DefaultFileSize;
}

Console.WriteLine($"Enter file name (ENTER = {DefaultFileName}):");
string? fileNameInput = Console.ReadLine();
fileName = !string.IsNullOrEmpty(fileNameInput)
	? fileNameInput
	: DefaultFileName;

var fileSystem = new FileSystem();
var generator = new FileGenerator(fileSystem);

generator.OnProgressChanged += (_, args) =>
{
	if (args.Percent % 10 == 0)
	{
		Console.Write($"{args.Percent}% ");
	}
};

Console.WriteLine("File is being generated: ");
await generator.GenerateAsync(Path.GetFullPath(fileName), fileSize);

Console.WriteLine();
Console.WriteLine("Completed. Press any key key to close...");
Console.ReadKey();
