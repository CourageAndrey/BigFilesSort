namespace TestAssignment.Core
{
	public class FileSorter : IFileSorter
	{
		public const string Separator = ". ";

		private readonly IFileSystem _fileSystem;

		public FileSorter(IFileSystem fileSystem)
		{
			_fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
		}

		public Task SortAsync(string filePath)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				throw new ArgumentNullException(nameof(filePath));
			}

			const float padding = 1.1f;
			if (new FileInfo(filePath).Length * padding > _fileSystem.GetTempFreeSpace())
			{
				throw new InvalidOperationException("There is no available free space on disk with Temp folder.");
			}

			return SortAsync(filePath, string.Empty);
		}

		private async Task SortAsync(string filePath, string parentKey)
		{
			var sortingTask = CanBeSortedWithoutSplit(filePath)
				? QuickSortFileAsync(filePath)
				: SplitAndSortAsync(filePath, parentKey);
			await sortingTask.ConfigureAwait(false);
		}

		private bool CanBeSortedWithoutSplit(string filePath)
		{
			return new FileInfo(filePath).Length < _fileSystem.GetMemorySize() / 2;
		}

		private async Task QuickSortFileAsync(string filePath)
		{
			var lines = new SortedDictionary<string, List<int>>();

			using (var reader = _fileSystem.OpenReader(filePath))
			{
				while (!reader.EndOfStream)
				{
					string line = await reader.ReadLineAsync().ConfigureAwait(false)!;
					(string text, int number) = Split(line);

					if (lines.TryGetValue(text, out var numbers))
					{
						numbers.Add(number);
					}
					else
					{
						lines[text] = new List<int> { number };
					}
				}
			}

			await using (var writer = _fileSystem.OpenWriter(filePath))
			{
				foreach (var line in lines)
				{
					foreach (var number in line.Value.OrderBy(i => i))
					{
						await writer.WriteLineAsync($"{number}. {line.Key}").ConfigureAwait(false);
					}
				}
			}
		}

		private async Task SplitAndSortAsync(string filePath, string parentKey)
		{
			string _tempFolder = Path.Combine(
				Path.GetTempPath(),
				"_" + Path.GetFileName(filePath));
			if (!Directory.Exists(_tempFolder))
			{
				Directory.CreateDirectory(_tempFolder);
			}

			var parts = await SplitIntoParts(filePath, parentKey, _tempFolder);

			foreach (var part in parts.Values)
			{
				await SortAsync(part.FileFullPath, part.FileName).ConfigureAwait(false);
			}

			await MergeParts(filePath, parts);
		}

		private async Task<SortedDictionary<string, PartFile>> SplitIntoParts(string filePath, string parentKey, string _tempFolder)
		{
			var parts = new SortedDictionary<string, PartFile>();

			try
			{
				using (var reader = _fileSystem.OpenReader(filePath))
				{
					while (!reader.EndOfStream)
					{
						string line = await reader.ReadLineAsync().ConfigureAwait(false)!;
						string text = line.Split(Separator)[1];

						string key = text.Remove(parentKey.Length + 1);

						PartFile part;
						if (!parts.TryGetValue(key, out part))
						{
							part = parts[key] = new PartFile(_fileSystem, _tempFolder, key);
						}

						await part.Writer.WriteLineAsync(line).ConfigureAwait(false);
					}
				}
			}
			finally
			{
				foreach (var pair in parts.Values)
				{
					await pair.DisposeAsync().ConfigureAwait(false);
				}
			}

			return parts;
		}

		private async Task MergeParts(string filePath, SortedDictionary<string, PartFile> parts)
		{
			await using (var resultFile = _fileSystem.OpenFileForWrite(filePath))
			{
				foreach (var part in parts.Values)
				{
					await using (var partFile = _fileSystem.OpenFileForRead(part.FileFullPath))
					{
						await partFile.CopyToAsync(resultFile, _fileSystem.FileBufferSize).ConfigureAwait(false);
					}

					File.Delete(part.FileFullPath);
				}
			}
		}

		private static (string text, int number) Split(string line)
		{
			var parts = line.Split(Separator);
			return (parts[1], int.Parse(parts[0]));
		}

		private class PartFile : IAsyncDisposable
		{
			public readonly string FileName;
			public readonly string FileFullPath;
			public readonly StreamWriter Writer;

			public PartFile(IFileSystem fileSystem, string folder, string name)
			{
				FileName = name;
				FileFullPath = Path.Combine(folder, name);
				Writer = fileSystem.OpenWriter(FileFullPath);
			}

			public async ValueTask DisposeAsync()
			{
				await Writer.DisposeAsync().ConfigureAwait(false);
			}
		}
	}
}
