# Kandado Release

## What is in the release

- Signed Android APK (`com.kandado.login`), display name Kandado
- Version 1.0 (version code 1)
- Android only, `allowBackup=false`, INTERNET permission on

## Files that must stay out of Git

`.gitignore` protects:

- `signing/` and any `*.keystore`, `*.jks`, `*.p12`, `*.pfx`, `*.pem`, `*.key`
- `key.properties`
- `LocalSecrets.*`, `secrets/`, `.env*`, `secrets.json`, `*.local.json`
- `bin/`, `obj/`, `*.apk`, `*.aab`

## Release keystore

The release keystore is in `signing/` (not in Git):

| Item | Value |
| --- | --- |
| Keystore | `signing/kandado-release.keystore` |
| Alias | `kandado` |
| Passwords | `signing/keystore-credentials.txt` (not in Git) |

Keep a safe backup of `signing/`. If the keystore is lost, you cannot update the app on Google Play.

## Build a signed release APK

Read the passwords from `signing/keystore-credentials.txt` and run:

```
dotnet publish Kandado_LoginSystem/Kandado_LoginSystem/Kandado_LoginSystem.csproj ^
  -f net9.0-android -c Release ^
  -p:AndroidKeyStore=true ^
  -p:AndroidSigningKeyStore=..\..\signing\kandado-release.keystore ^
  -p:AndroidSigningKeyAlias=kandado ^
  -p:AndroidSigningKeyPass=KEY_PASSWORD ^
  -p:AndroidSigningStorePass=STORE_PASSWORD
```

The signed APK is written to:

`Kandado_LoginSystem/Kandado_LoginSystem/bin/Release/net9.0-android/publish/com.kandado.login-Signed.apk`

The command above is for Windows `cmd.exe`. In Git Bash, use `/` and one line.

## Before you publish

- Run `supabase/profiles.sql` in Supabase.
- Check that these email templates contain `{{ .Token }}`:
  - Confirm signup (sign-up code)
  - Reset Password (forgot password code)
  - Magic Link (login 2FA code)
- Put your own publishable key in `LocalSecrets.cs`. It is not in Git.
- Test on a real phone with `TEST_CHECKLIST.md`.

## Version bump

In `Kandado_LoginSystem/Kandado_LoginSystem/Kandado_LoginSystem.csproj`:

- `ApplicationDisplayVersion`: user-visible version, for example `1.1`
- `ApplicationVersion`: integer build number, for example `2`
