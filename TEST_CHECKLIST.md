# Kandado Test Checklist

## Setup before the phone test

1. Run `supabase/profiles.sql` in the Supabase SQL Editor. The `profiles` table must exist for backup codes.
2. In Supabase email templates, check that these contain `{{ .Token }}` (the 6-digit code):
   - Confirm signup
   - Reset Password
   - Magic Link
3. On the phone, turn on Install unknown apps for the file manager or browser you use.

## Install

1. Build the Debug APK, or use `com.kandado.login-Signed.apk`.
2. Copy the APK to the phone and install it.
3. Check the app name is **Kandado** and the icon is the green lock.

## Phone checks

| # | Step | Expected |
| --- | --- | --- |
| 1 | Open the app for the first time | Splash shows, then the 3-slide Welcome |
| 2 | Swipe slides, tap Next, tap Get Started | Login screen with arc glow and green theme |
| 3 | Close and open the app again | Welcome is skipped; goes to Login |
| 4 | Tap Login with empty fields | Shake animation and "Enter a valid email address." |
| 5 | Enter a wrong email or wrong password | Same message: "Incorrect email or password." |
| 6 | Fail 5 times | Lockout message with a 1-minute countdown; Login button is disabled |
| 7 | Wait 1 minute | Lockout message disappears; Login works again |
| 8 | Turn off internet, tap Login | "No internet connection. Check your connection and try again." |
| 9 | Register: type a password | Rules show green check marks live; strength label changes Weak -> Fair -> Strong |
| 10 | Register with mismatched passwords | "Passwords do not match." and shake |
| 11 | Register without accepting Terms | "You must accept the Terms and Conditions." |
| 12 | Register with a real email | Goes to Verify Your Email; 6-digit code arrives by email |
| 13 | Tap Resend code | Button is disabled with a 59s countdown |
| 14 | Enter a wrong code | Invalid code message and shake |
| 15 | Enter the correct code | Account Created with an 8-character backup code like `ABCD-2345` |
| 16 | Tap Copy Code | "Backup code copied." |
| 17 | Tap Continue | Home shows "Hello, <FirstName>!" and the placeholder card |
| 18 | Tap Sign Out | Back to Login; email stays if "Remember email" is checked |
| 19 | Login with the same email and password | Goes to Two-Step Verification; code arrives by email |
| 20 | Enter the wrong code | Invalid code message |
| 21 | Tap "Use backup code instead" and enter the backup code | Home screen |
| 22 | Sign out. Login again and use the email code | Home screen |
| 23 | Home: turn on Dark theme | App switches to dark; stays dark after restart |
| 24 | Forgot Password with a real email | Verify Code screen; 6-digit code arrives |
| 25 | Enter the code, set a new password | Reset Done screen, then Back to Login |
| 26 | Login with the new password | Works; old password gives "Incorrect email or password." |
| 27 | Open Terms and Conditions from Login and Register | Terms screen; Back returns to the same screen |
| 28 | Tap Register on the Login arc, then LOG IN on the Register arc | Screens open correctly |
| 29 | Lock screen rotation or small screen | Content scrolls; buttons are easy to tap (48dp or more) |

## Supabase checks

- In Supabase > Authentication > Users: the new user is confirmed.
- In Table Editor > profiles: the user row has `email`, `full_name` and a `backup_code_hash` (not the plain code).
- Row Level Security is on for `profiles`.

## Known limits

- Social login is not included.
- The login 2FA email code uses the Supabase Magic Link template. If that template has no `{{ .Token }}`, the email code will not arrive. The backup code still works.
- Forgot Password only sends a code for an existing account. The screen says "If ... is registered" to avoid showing which emails exist.
