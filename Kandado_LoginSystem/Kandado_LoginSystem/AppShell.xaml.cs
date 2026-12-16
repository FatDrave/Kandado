using Kandado_LoginSystem.Views;

namespace Kandado_LoginSystem
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("welcome", typeof(WelcomePage));
            Routing.RegisterRoute("register", typeof(RegisterPage));
            Routing.RegisterRoute("verifycode", typeof(VerifyCodePage));
            Routing.RegisterRoute("accountcreated", typeof(AccountCreatedPage));
            Routing.RegisterRoute("forgotpassword", typeof(ForgotPasswordPage));
            Routing.RegisterRoute("setnewpassword", typeof(SetNewPasswordPage));
            Routing.RegisterRoute("resetdone", typeof(ResetDonePage));
            Routing.RegisterRoute("terms", typeof(TermsPage));
        }
    }
}
