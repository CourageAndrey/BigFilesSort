namespace TestAssignment.Core;

public interface IFileGenerator
{
	Task GenerateAsync(string filePath, long fileSize);

	event ProgressChangedDelegate? OnProgressChanged;
}