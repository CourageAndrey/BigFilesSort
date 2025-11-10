using System.Globalization;
using NSubstitute;

using TestAssignment.Core;

namespace TestAssignment.Tests
{
	public class FileSorterTests
	{
		[Test]
		public void GivenNoFileSystem_WhenTryToCreate_ThenFailToCreateSorter()
		{
			Assert.Throws<ArgumentNullException>(() => new FileSorter(null));
		}

		[Test]
		[TestCase(null)]
		[TestCase("")]
		public void GivenNoFilePath_WhenTryToSort_ThenFail(string? noPath)
		{
			// arrange
			var sut = new FileSorter(Substitute.For<IFileSystem>());

			// act && assert
			Assert.ThrowsAsync<ArgumentNullException>(() => sut.SortAsync(noPath));
		}

		[Test]
		public void GivenNoFreeSpace_WhenTryToSort_ThenFail()
		{
			// arrange
			const int available = 100;

			var fileSystem = Substitute.For<IFileSystem>();
			fileSystem.GetTempFreeSpace().ReturnsForAnyArgs(available);

			string tempFileName = Path.GetTempFileName();
			File.WriteAllBytes(tempFileName, new byte[available * 2]);

			var sut = new FileSorter(fileSystem);

			// act && assert
			try
			{
				Assert.ThrowsAsync<InvalidOperationException>(() => sut.SortAsync(tempFileName));
			}
			finally
			{
				File.Delete(tempFileName);
			}
		}

		[Test]
		[TestCase(100 * 1024)]
		[TestCase(200 * 1024)]
		public async Task GivenFile_WhenSort_ThenSucceed(int fileSize)
		{
			// arrange
			var fileSystem = new LowMemoryFileSystem();

			var sut = new FileSorter(fileSystem);

			string tempFileName = Path.GetTempFileName();
			var generator = new FileGenerator(fileSystem);
			await generator.GenerateAsync(tempFileName, fileSize);

			try
			{
				// act
				await sut.SortAsync(tempFileName);

				// assert
				var lines = File.ReadAllLines(tempFileName);

				var buffer = lines[0].Split(FileSorter.Separator);
				var previous = new Tuple<int, string>(int.Parse(buffer[0]), buffer[1]);

				for (int l = 1; l < lines.Length; l++)
				{
					buffer = lines[l].Split(FileSorter.Separator);
					var current = new Tuple<int, string>(int.Parse(buffer[0]), buffer[1]);

					int compareStrings = String.Compare(current.Item2, previous.Item2, StringComparison.Ordinal);
					Assert.That(compareStrings > 0 || (compareStrings == 0 && current.Item1 >= previous.Item1), Is.True);

					previous = current;
				}
			}
			finally
			{
				File.Delete(tempFileName);
			}
		}

		private class LowMemoryFileSystem : IFileSystem
		{
			private readonly IFileSystem _fileSystem;

			public const int BigFileLimit = 128 * 1024;

			public LowMemoryFileSystem()
			{
				_fileSystem = new FileSystem();
			}

			public long GetMemorySize()
			{
				return BigFileLimit;
			}

			public long GetTempFreeSpace()
			{
				return _fileSystem.GetTempFreeSpace();
			}

			public StreamReader OpenReader(string filePath)
			{
				return _fileSystem.OpenReader(filePath);
			}

			public StreamWriter OpenWriter(string filePath)
			{
				return _fileSystem.OpenWriter(filePath);
			}

			public int FileBufferSize { get { return _fileSystem.FileBufferSize; } }

			public FileStream OpenFileForRead(string filePath)
			{
				return _fileSystem.OpenFileForRead(filePath);
			}

			public FileStream OpenFileForWrite(string filePath)
			{
				return _fileSystem.OpenFileForWrite(filePath);
			}
		}
	}
}