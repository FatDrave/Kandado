using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem
{
    public partial class App : Application
    {
        private static readonly Color LightPageColor = Color.FromArgb("#FFFFFF");
        private static readonly Color DarkPageColor = Color.FromArgb("#0B1220");

        public App(ISettingsService settings)
        {
            InitializeComponent();
            RequestedThemeChanged += (_, _) => UpdatePageBackgrounds();
            ApplyTheme(settings.Theme);
        }

        public static void ApplyTheme(string theme)
        {
            if (Application.Current is null)
                return;

            Application.Current.UserAppTheme = theme == "dark" ? AppTheme.Dark : AppTheme.Light;
        }

        /// <summary>
        /// AppThemeBinding does not refresh a page's own background on Android when the
        /// user changes the theme at runtime. Set page backgrounds directly so every
        /// page updates at once.
        /// </summary>
        private static void UpdatePageBackgrounds()
        {
            var app = Application.Current;
            if (app?.Windows is null)
                return;

            var color = app.RequestedTheme == AppTheme.Dark ? DarkPageColor : LightPageColor;

            foreach (var window in app.Windows)
            {
                try
                {
                    var page = window.Page;
                    if (page is null)
                        continue;

                    TrySetBackground(page, color);

                    if (page is Shell shell)
                    {
                        TrySetBackground(shell, color);

                        try
                        {
                            if (shell.CurrentPage is not null)
                                TrySetBackground(shell.CurrentPage, color);
                        }
                        catch
                        {
                            // The shell may still be building its first page.
                        }

                        try
                        {
                            var stack = shell.Navigation?.NavigationStack;
                            if (stack is not null)
                            {
                                foreach (var pushed in stack)
                                {
                                    if (pushed is not null)
                                        TrySetBackground(pushed, color);
                                }
                            }
                        }
                        catch
                        {
                            // Ignore a navigation stack that is not ready yet.
                        }
                    }
                }
                catch
                {
                    // Ignore a window that is not ready yet.
                }
            }
        }

        private static void TrySetBackground(Page page, Color color)
        {
            try
            {
                if (page.BackgroundColor != color)
                    page.BackgroundColor = color;
            }
            catch
            {
                // Ignore pages that are being disposed.
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var shell = new AppShell();
            shell.Loaded += (_, _) => UpdatePageBackgrounds();
            shell.Navigated += (_, _) => Dispatcher.Dispatch(UpdatePageBackgrounds);

            var window = new Window(shell);
            Dispatcher.Dispatch(UpdatePageBackgrounds);
            return window;
        }
    }
}
