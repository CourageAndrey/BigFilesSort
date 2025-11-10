namespace TestAssignment.Core;

public interface IFileSorter
{
	Task SortAsync(string filePath);
}