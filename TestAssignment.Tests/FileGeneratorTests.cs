using NSubstitute;

using TestAssignment.Core;

namespace TestAssignment.Tests
{
	public class FileGeneratorTests
	{
		[Test]
		public void GivenNoFileSystem_WhenTryToCreate_ThenFailToCreateGenerator()
		{
			Assert.Throws<ArgumentNullException>(() => new FileGenerator(null));
		}

		[Test]
		[TestCase(null)]
		[TestCase("")]
		public void GivenNoFilePath_WhenTryToGenerate_ThenFail(string? noPath)
		{
			// arrange
			var sut = new FileGenerator(Substitute.For<IFileSystem>());

			// act && assert
			Assert.ThrowsAsync<ArgumentNullException>(() => sut.GenerateAsync(noPath, 0));
		}

		[Test]
		public async Task GivenFilePath_WhenGenerate_ThenSucceed()
		{
			// arrange
			const int expectedSize = 10 * 1024;
			const float maxError = 0.1f;

			var fileSystem = new FileSystem();
			var sut = new FileGenerator(fileSystem);

			string tempFileName = Path.GetTempFileName();

			var progress = new List<byte>();
			sut.OnProgressChanged += (sender, args) =>
			{
				Assert.That(sender, Is.SameAs(sut));
				Assert.That(args.FilePath, Is.EqualTo(tempFileName));
				progress.Add(args.Percent);
			};

			// act
			await sut.GenerateAsync(tempFileName, expectedSize);

			// assert
			bool fileExists = false;
			try
			{
				fileExists = File.Exists(tempFileName);
				Assert.That(fileExists, Is.True);

				long size = new FileInfo(tempFileName).Length;
				Assert.That(size, Is.GreaterThanOrEqualTo(expectedSize));
				Assert.That(size, Is.LessThanOrEqualTo((1 + maxError) *expectedSize));

				Assert.That(progress.Count, Is.GreaterThan(0));
				for (int p = 1; p < progress.Count; p++)
				{
					Assert.That(progress[p], Is.GreaterThan(progress[p - 1]));
				}
			}
			finally
			{
				if (fileExists)
				{
					File.Delete(tempFileName);
				}
			}
		}
	}
}