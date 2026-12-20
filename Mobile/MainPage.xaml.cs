using System.Reflection;
using Numbers_Core;
using Numbers_Core.Resources;

namespace Numbers_Mobile
{
    public partial class MainPage : ContentPage, IPlatform
    {
        private const int MaxOutputChars = 200_000;
        private readonly TerminalSession _session;

        public MainPage()
        {
            InitializeComponent();
            TerminalInput.Placeholder = Strings.EnterNumberAgainPrompt;

            _session = new TerminalSession(this);
            _session.Start();
        }

        private async void OnInputSubmitted(object? sender, EventArgs e)
        {
            if (_session.IsBusy) return;

            string text = TerminalInput.Text?.Trim() ?? "";
            TerminalInput.Text = string.Empty;
            WriteLine($"> {text}");

            try { await _session.HandleInputAsync(text); }
            catch (Exception ex) { WriteLine(ex.Message); }
        }

        // ---- IPlatform (Android) ----
        public Assembly AppAssembly => typeof(MainPage).Assembly;
        public string FilePrefix => "Numbers-Mobile";
        public string SaveDirectory => AndroidStorage.SaveDirectory;

        public int SeparatorWidth
        {
            get
            {
                var display = DeviceDisplay.Current.MainDisplayInfo;
                return (int)((display.Width / display.Density - 20) / 5.0);
            }
        }

        public void Write(string text) => Append(text);
        public void WriteLine(string text = "") => Append(text + Environment.NewLine);
        public void Prompt(string text) => WriteLine(text);

        public void SetInputEnabled(bool enabled) => MainThread.BeginInvokeOnMainThread(() =>
        {
            TerminalInput.IsEnabled = enabled;
            if (enabled) TerminalInput.Focus();
        });

        public Task<bool> EnsureWriteAccessAsync() => AndroidStorage.EnsureAccessAsync();

        public async Task<SaveChoice> AskSaveAsync(SaveOffer offer)
        {
            bool yes = await MainThread.InvokeOnMainThreadAsync(() => DisplayAlertAsync(
                Strings.SaveFilePrompt,
                string.Join(Environment.NewLine, offer.SizeText, offer.DirectoryText, offer.ChoiceText),
                Strings.YesPrompt,
                Strings.NoPrompt));
            return yes ? SaveChoice.Yes : SaveChoice.No;
        }

        public void Exit() => Application.Current?.Quit();

        private void Append(string text) => MainThread.BeginInvokeOnMainThread(() =>
        {
            string all = TerminalOutput.Text + text;
            TerminalOutput.Text = all.Length > MaxOutputChars ? all[^MaxOutputChars..] : all;
            _ = TerminalScroll.ScrollToAsync(TerminalOutput, ScrollToPosition.End, false);
        });
    }
}
