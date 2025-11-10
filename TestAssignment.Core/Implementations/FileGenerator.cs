namespace TestAssignment.Core
{
	public class FileGenerator : IFileGenerator
	{
		#region Generation settings

		public const int MaxNumber = 123456;

		public const int MinWordsInLine = 1;
		public const int MaxWordsInLine = 10;
		public const int MinLettersInWord = 1;
		public const int MaxLettersInWord = 10;

		public static readonly List<char> AllowedChars;

		static FileGenerator()
		{
			AllowedChars = new List<char>();
			char c = 'a';
			while (c <= 'z')
			{
				AllowedChars.Add(c);
				c++;
			}
		}

		#endregion

		private readonly IFileSystem _fileSystem;

		public event ProgressChangedDelegate? OnProgressChanged;

		public FileGenerator(IFileSystem fileSystem)
		{
			_fileSystem = fileSystem ?? throw new ArgumentNullException(nameof(fileSystem));
		}

		public async Task GenerateAsync(string filePath, long fileSize)
		{
			if (string.IsNullOrEmpty(filePath))
			{
				throw new ArgumentNullException(nameof(filePath));
			}

			/*if (fileSize < ????) // any value looks OK here, even zero
			{
				throw new ArgumentNullException(nameof(filePath));
			}*/

			var seed = new Random(DateTime.Now.Millisecond);

			byte currentProgress = 0;
			using (var writer = _fileSystem.OpenWriter(filePath))
			{
				var fileStream = (FileStream) writer.BaseStream;
				while (fileStream.Length < fileSize)
				{
					int randomNumber = seed.Next(1, MaxNumber);
					var randomLine = GenerateRandomLine(seed);
					await writer.WriteLineAsync($"{randomNumber}.{randomLine}").ConfigureAwait(false);

					byte progress = (byte)(fileStream.Length * 100 / fileSize);
					if (progress > currentProgress)
					{
						RaiseProgressChanged(filePath, progress);
						currentProgress = progress;
					}
				}
			}
		}

		private static string GenerateRandomLine(Random seed)
		{
			string line = string.Empty;

			int words = seed.Next(MinWordsInLine, MaxWordsInLine);
			for (int w = 0; w < words; w++)
			{
				line += GenerateRandomWord(seed, w == 0);
			}

			return line;
		}

		private static string GenerateRandomWord(Random seed, bool isFirst)
		{
			string line = " ";

			int length = seed.Next(MinLettersInWord, MaxLettersInWord);
			for (int l = 0; l < length; l++)
			{
				char symbol = AllowedChars[seed.Next(AllowedChars.Count)];
				line += isFirst && l == 0 ? Capitalize(symbol) : symbol;
			}

			return line;
		}

		private static char Capitalize(char symbol)
		{
			return symbol.ToString().ToUpperInvariant()[0];
		}

		private void RaiseProgressChanged(string filePath, byte percent)
		{
			var handler = Volatile.Read(ref OnProgressChanged);
			if (handler != null)
			{
				handler(this, new ProgressEventArgs(filePath, percent));
			}
		}
	}
}
