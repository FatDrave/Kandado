using Kandado_LoginSystem.Services.Interfaces;

namespace Kandado_LoginSystem
{
    public partial class App : Application
    {
        public App(ISettingsService settings)
        {
            InitializeComponent();
            ApplyTheme(settings.Theme);
        }

        public static void ApplyTheme(string theme)
        {
            if (Application.Current is null)
                return;

            Application.Current.UserAppTheme = theme == "dark" ? AppTheme.Dark : AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
