namespace TestAssignment.Core;

public interface IFileSystem
{
	long GetMemorySize();

	long GetTempFreeSpace();

	StreamReader OpenReader(string filePath);

	StreamWriter OpenWriter(string filePath);

	int FileBufferSize
	{ get; }

	FileStream OpenFileForRead(string filePath);

	FileStream OpenFileForWrite(string filePath);
}