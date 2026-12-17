# Kandado

Kandado is an offline/cloud login app for Android. It uses email sign-up with a 6-digit code, two-step sign-in, a one-time backup code, and password reset. It is built with .NET 9 MAUI and Supabase.

## Features

- Splash and 3-slide Welcome (first run only)
- Register with live password rules and a strength label
- 6-digit email code verification
- Account Created screen with a one-time 8-character backup code
- Login with 2FA: 6-digit email code or backup code
- Same error message for a wrong email and a wrong password: "Incorrect email or password."
- Lockout after 5 failed logins for 1 minute, with a countdown
- Forgot Password -> 6-digit code -> Set New Password -> Reset Done
- Home with greeting, placeholder card, dark/light theme switch, sign out
- Terms and Conditions screen
- Green theme (#16A34A), Poppins font, arc glow on Login and Register
- Light and dark theme. Theme and remembered email are saved in Preferences.
- No session is kept on the device after login or sign out.
- Clear messages for no internet and Supabase errors

Social login is not included.

## Project layout

```
FatDrave/Kandado/
  Kandado_LoginSystem/            Visual Studio solution (.NET 9 MAUI, Android only)
    Kandado_LoginSystem/
      Models/                     Data models
      Helpers/                    Validation, backup code, shake behavior, arc glow drawable
      Services/                   Supabase auth, profile, settings, navigation, dialogs
      Services/Interfaces/        Service contracts
      ViewModels/                 Screen logic (CommunityToolkit.Mvvm)
      Views/                      XAML pages (no logic in code-behind)
      Controls/                   ArcGlowView
      Resources/                  Colors, styles, fonts, icon, splash, logo
  Kandado.Tests/                  xUnit logic tests
  supabase/profiles.sql           Profiles table + Row Level Security
  signing/                        Release keystore and passwords (ignored by Git)
  LocalSecrets.cs                 Local Supabase URL + publishable key (ignored by Git)
```

## App settings

| Setting | Value |
| --- | --- |
| Display name | Kandado |
| App ID | com.kandado.login |
| Platform | Android only |
| allowBackup | false |
| INTERNET permission | on |
| Max content width | 480, centered, inside ScrollView |
| Touch targets | 48dp or more |

## Secret key setup (local only)

1. Copy `Kandado_LoginSystem/Kandado_LoginSystem/LocalSecrets.example.txt` to `LocalSecrets.cs` in the same folder.
2. Fill in the Supabase URL and the **publishable** key.
3. Never commit `LocalSecrets.cs` and never use the secret key. It is in `.gitignore` (`LocalSecrets.*`).

## Supabase setup

The app calls Supabase Auth and the `profiles` table with the publishable key.

1. Run `supabase/profiles.sql` in the Supabase SQL Editor. It creates the `profiles` table with Row Level Security so each user can read and write only their own row.
2. Email provider: ON.
3. Confirm signup email template: include the 6-digit code `{{ .Token }}`. The app checks the code with the `signup` verify type.
4. Forgot Password: the Reset Password email template must include `{{ .Token }}` (6-digit code). The app checks it with the `recovery` verify type.
5. Login 2FA email code: the app requests an email OTP (`/auth/v1/otp`). The Magic Link email template must include `{{ .Token }}` (6-digit code), not only a link. The backup code works even if the email code is not available.
6. If "Confirm email" is ON, sign-up returns no session until the code is verified. This is what the app expects.

## Build and run

Debug build:

```
dotnet build Kandado_LoginSystem/Kandado_LoginSystem/Kandado_LoginSystem.csproj -f net9.0-android -c Debug
```

Debug APK (signed with the debug key):

```
dotnet build Kandado_LoginSystem/Kandado_LoginSystem/Kandado_LoginSystem.csproj -f net9.0-android -c Debug -t:SignAndroidPackage -p:EmbedAssembliesIntoApk=true -p:AndroidUseFastDeployment=false
```

To install this APK on a phone, the flags above are required. Without them, the Debug APK uses fast deployment and closes at launch.

APK path: `Kandado_LoginSystem/Kandado_LoginSystem/bin/Debug/net9.0-android/com.kandado.login-Signed.apk`

Run logic tests:

```
dotnet test Kandado.Tests/Kandado.Tests.csproj
```

Release build: see `RELEASE.md`.

## Git branches

- `member1-ui`: Views, ViewModels, controls, resources, styles
- `member2-backend`: auth and profile services, models, validation helpers
- `member3-storage`: settings, app state, .gitignore, secrets template, Supabase SQL

See `TEST_CHECKLIST.md` for the real phone test.
