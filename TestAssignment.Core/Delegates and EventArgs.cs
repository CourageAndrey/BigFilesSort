namespace TestAssignment.Core;

public class ProgressEventArgs
{
	public string FilePath
	{ get; }

	public byte Percent
	{ get; }

	public ProgressEventArgs(string filePath, byte percent)
	{
		FilePath = filePath;
		Percent = percent;
	}
}

public delegate void ProgressChangedDelegate(object sender, ProgressEventArgs progress);