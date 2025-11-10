using TestAssignment.Core;

const string DefaultFileName = "Test data.txt";

string fileName;

Console.WriteLine("=== TEST FILE SORTER ===");

Console.WriteLine($"Enter file name (ENTER = {DefaultFileName}):");
string? fileNameInput = Console.ReadLine();
fileName = !string.IsNullOrEmpty(fileNameInput)
	? fileNameInput
	: DefaultFileName;
fileName = Path.GetFullPath(fileName);

var fileSystem = new FileSystem();
var sorter = new FileSorter(fileSystem);

Console.WriteLine("File is being sorted...");
await sorter.SortAsync(Path.GetFullPath(fileName));

Console.WriteLine("Completed. Press any key key to close...");
Console.ReadKey();