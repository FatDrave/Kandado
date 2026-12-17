using Kandado_LoginSystem.Services;
using Kandado_LoginSystem.Services.Interfaces;
using Kandado_LoginSystem.ViewModels;
using Kandado_LoginSystem.Views;
using Microsoft.Extensions.Logging;

namespace Kandado_LoginSystem
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("Poppins-Regular.ttf", "PoppinsRegular");
                    fonts.AddFont("Poppins-Medium.ttf", "PoppinsMedium");
                    fonts.AddFont("Poppins-SemiBold.ttf", "PoppinsSemiBold");
                    fonts.AddFont("Poppins-Bold.ttf", "PoppinsBold");
                });

#if ANDROID
            // Remove the default Android underline under Entry text (the field border is used instead).
            Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("NoUnderline", (handler, view) =>
            {
                handler.PlatformView.Background = null;
                handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
            });
#endif

            // Services
            builder.Services.AddSingleton(new HttpClient { Timeout = TimeSpan.FromSeconds(20) });
            builder.Services.AddSingleton<INetworkService, NetworkService>();
            builder.Services.AddSingleton<ISettingsService, SettingsService>();
            builder.Services.AddSingleton<INavigationService, NavigationService>();
            builder.Services.AddSingleton<IDialogService, DialogService>();
            builder.Services.AddSingleton<AppState>();
            builder.Services.AddSingleton<IAuthService, SupabaseAuthService>();
            builder.Services.AddSingleton<IProfileService, SupabaseProfileService>();

            // ViewModels
            builder.Services.AddTransient<SplashViewModel>();
            builder.Services.AddTransient<WelcomeViewModel>();
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<RegisterViewModel>();
            builder.Services.AddTransient<VerifyCodeViewModel>();
            builder.Services.AddTransient<AccountCreatedViewModel>();
            builder.Services.AddTransient<ForgotPasswordViewModel>();
            builder.Services.AddTransient<SetNewPasswordViewModel>();
            builder.Services.AddTransient<ResetDoneViewModel>();
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<TermsViewModel>();

            // Pages
            builder.Services.AddTransient<SplashPage>();
            builder.Services.AddTransient<WelcomePage>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<RegisterPage>();
            builder.Services.AddTransient<VerifyCodePage>();
            builder.Services.AddTransient<AccountCreatedPage>();
            builder.Services.AddTransient<ForgotPasswordPage>();
            builder.Services.AddTransient<SetNewPasswordPage>();
            builder.Services.AddTransient<ResetDonePage>();
            builder.Services.AddTransient<HomePage>();
            builder.Services.AddTransient<TermsPage>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
