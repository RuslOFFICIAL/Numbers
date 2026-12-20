using System.Globalization;
using Numbers_Core.Resources;
using static Numbers_Core.AppText;

namespace Numbers_Core;

public sealed class TerminalSession(IPlatform p)
{
    private enum Step { Language, Method, Number }

    private Step _step = Step.Language;
    private Method _method;

    public bool IsBusy { get; private set; }
    public bool IsExited { get; private set; }

    public void Start()
    {
        p.WriteLine(T(Strings.VersionPrompt, ("{version}", GetVersion(p.AppAssembly))));
        p.WriteLine(T(Strings.InfoPrompt));
        PromptLanguage();
    }

    // null = input stream ended (Ctrl+D / Ctrl+Z).
    public async Task HandleInputAsync(string? raw)
    {
        if (IsExited || IsBusy) return;

        string input = raw?.Trim() ?? "";
        if (raw is null || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            Quit();
            return;
        }

        switch (_step)
        {
            case Step.Language:
                bool known = TrySetLanguage(input);
                p.WriteLine(T(known ? Strings.LanguageSettingPrompt : Strings.LanguageNeutralPrompt, ("{lang}", input)));
                _step = Step.Method;
                p.Prompt(T(Strings.MethodChoicePrompt));
                break;

            case Step.Method:
                if (TryParse(input, out int m) && m is >= 1 and <= 2)
                {
                    _method = (Method)m;
                    _step = Step.Number;
                    p.Prompt(T(Strings.EnterNumberPrompt, MaxArg()));
                }
                else p.Prompt(T(Strings.MethodChoiceWrongPrompt));
                break;

            case Step.Number:
                if (TryParse(input, out int n) && n is >= 1 and <= NumbersEngine.MaxNumber)
                {
                    await RunAsync(n);
                }
                else
                {
                    p.WriteLine(T(Strings.WrongNumberPrompt, MaxArg()));
                    p.Prompt(Strings.EnterNumberAgainPrompt);
                }
                break;
        }
    }

    private async Task RunAsync(int n)
    {
        IsBusy = true;
        p.SetInputEnabled(false);
        try
        {
            p.WriteLine(T(Strings.GenerationAndOutputPrompt));
            var (text, truncated) = await Task.Run(() => NumbersEngine.BuildPreview(n, _method));
            p.Write(text);
            if (truncated) p.Write(" " + Strings.OutputTruncatedPrompt);
            p.WriteLine();
            p.WriteLine(new string('-', Math.Max(0, p.SeparatorWidth)));

            await OfferSaveAsync(n);
            if (IsExited) return;

            p.WriteLine(T(Strings.NewCyclePrompt));
            PromptLanguage();
        }
        finally
        {
            IsBusy = false;
            p.SetInputEnabled(true);
        }
    }

    private async Task OfferSaveAsync(int n)
    {
        CultureInfo c = Culture;
        string stamp = DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss", CultureInfo.InvariantCulture);
        string dir = p.SaveDirectory;
        string file = $"{p.FilePrefix}_Result_{n}-{_method}_{stamp}.txt";
        string path = Path.Combine(dir, file);

        long bytes = NumbersEngine.ExpectedFileSize(n);
        var offer = new SaveOffer(
            T(Strings.FileSizePrompt,
                ("{fileSizeInBytes:N0}", bytes.ToString("N0", c)),
                ("{fileSizeInMB:F2}", (bytes / (1024.0 * 1024.0)).ToString("F2", c))),
            T(Strings.FileDirectoryPrompt, ("{targetDir}", dir)),
            T(Strings.SaveFileChoicePrompt, ("{fileName}", file)));

        switch (await p.AskSaveAsync(offer))
        {
            case SaveChoice.Exit: Quit(); return;
            case SaveChoice.No: p.WriteLine(Strings.SaveFileCancelledPrompt); return;
        }

        try
        {
            if (!await p.EnsureWriteAccessAsync())
            {
                p.WriteLine(Strings.ErrorPermissionPrompt);
                p.WriteLine(Strings.ErrorAccessPrompt);
                return;
            }
            if (!Directory.Exists(dir))
            {
                p.WriteLine(T(Strings.CreatingDirectoryPrompt, ("{targetDir}", dir)));
                Directory.CreateDirectory(dir);
                p.Write(Strings.CreatingDirectorySuccessPrompt);
            }
            p.WriteLine(Strings.SaveFileProcessPrompt);
            await Task.Run(() => NumbersEngine.WriteFileAsync(path, n, _method));
            p.WriteLine(T(Strings.FilePathPrompt, ("{filePath}", path)));
        }
        catch (Exception ex)
        {
            p.WriteLine(T(Strings.CreatingDirectoryErrorPrompt, ("{ex.Message}", ex.Message)));
            if (ex is UnauthorizedAccessException) p.WriteLine(Strings.ErrorAccessPrompt);
        }
    }

    private void PromptLanguage()
    {
        _step = Step.Language;
        p.WriteLine(T(Strings.LanguageOptionsPrompt));
        p.Prompt(Strings.LanguagePrompt);
    }

    private void Quit()
    {
        p.WriteLine(T(Strings.ExitPrompt));
        IsExited = true;
        p.Exit();
    }

    private static bool TryParse(string s, out int value) =>
        int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out value);

    private static (string, string) MaxArg() =>
        ("{maxNumber:N0}", NumbersEngine.MaxNumber.ToString("N0", Culture));
}
