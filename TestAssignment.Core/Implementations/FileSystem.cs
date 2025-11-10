namespace TestAssignment.Core
{
	public class FileSystem : IFileSystem
	{
		public long GetMemorySize()
		{
			var info = GC.GetGCMemoryInfo();
			return info.TotalAvailableMemoryBytes;
		}

		public long GetTempFreeSpace()
		{
			var folder = new DirectoryInfo(Path.GetTempPath());
			var drive = new DriveInfo(folder.Root.FullName);
			return drive.AvailableFreeSpace;
		}

		public StreamReader OpenReader(string filePath)
		{
			return new StreamReader(File.OpenRead(filePath));
		}

		public StreamWriter OpenWriter(string filePath)
		{
			return new StreamWriter(File.OpenWrite(filePath));
		}

		public int FileBufferSize
		{ get { return 128 * 1024 * 1024; } }

		public FileStream OpenFileForRead(string filePath)
		{
			return new FileStream(
				filePath,
				FileMode.Open,
				FileAccess.Read,
				FileShare.Read,
				FileBufferSize,
				FileOptions.Asynchronous | FileOptions.SequentialScan);
		}

		public FileStream OpenFileForWrite(string filePath)
		{
			return new FileStream(
				filePath,
				FileMode.Create,
				FileAccess.Write,
				FileShare.None,
				FileBufferSize,
				FileOptions.Asynchronous);
		}
	}
}
