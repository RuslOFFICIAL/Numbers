using System.Reflection;
using Numbers_Core;
using Numbers_Core.Resources;

namespace Numbers_Desktop;

internal sealed class ConsolePlatform : IPlatform
{
	public Assembly AppAssembly => typeof(ConsolePlatform).Assembly;
	public string FilePrefix => "Numbers-Desktop";
	public string SaveDirectory => Path.Combine(OperatingSystem.IsWindows()
		? Path.GetTempPath()
		: Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData, Environment.SpecialFolderOption.DoNotVerify),
		"R&C", "Numbers");

	public int SeparatorWidth
	{
		get
		{
			try { return Console.WindowWidth > 1 ? Console.WindowWidth - 1 : 79; }
			catch (IOException) { return 79; }
		}
	}

	public void Write(string text) => Console.Write(text);
	public void WriteLine(string text = "") => Console.WriteLine(text);
	public void Prompt(string text) => Console.Write(text);

	public Task<SaveChoice> AskSaveAsync(SaveOffer offer)
	{
		Console.WriteLine(offer.SizeText);
		Console.WriteLine(offer.DirectoryText);
		Console.WriteLine(AppText.T(Strings.SaveFileOptionsPrompt));
		Console.Write(offer.ChoiceText);

		string? answer = Console.ReadLine()?.Trim().ToLowerInvariant();
		return Task.FromResult(answer switch
		{
			null or "exit" => SaveChoice.Exit,
			"y" or "yes" => SaveChoice.Yes,
			_ => SaveChoice.No
		});
	}
}
