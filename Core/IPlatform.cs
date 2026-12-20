using System.Reflection;

namespace Numbers_Core;

public enum SaveChoice { Yes, No, Exit }
public sealed record SaveOffer(string SizeText, string DirectoryText, string ChoiceText);

public interface IPlatform
{
    Assembly AppAssembly { get; }
    string FilePrefix { get; }
    string SaveDirectory { get; }
    int SeparatorWidth { get; }

    void Write(string text);
    void WriteLine(string text = "");
    void Prompt(string text);          // Desktop: Write, Android: WriteLine.

    Task<SaveChoice> AskSaveAsync(SaveOffer offer);

    void SetInputEnabled(bool enabled) { }
    Task<bool> EnsureWriteAccessAsync() => Task.FromResult(true);
    void Exit() { }
}
