# Design

## Decisions

**D1. Keycloak does it.** The realm gets `registrationAllowed` and `verifyEmail`; the form and the mail are Keycloak's, in the
`dnd` theme. The app keeps never seeing a password. *Other way:* a form of our own would handle passwords.

**D2. A confirmed email is required.** An invite is found by exact email, so an unconfirmed address would open somebody
else's invite. Accounts that exist when this is switched on were made by an admin: the script marks their email as confirmed
once, so nobody is locked out.

**D3. Nobody gets somebody else's account.** The first sign-in already matches by Keycloak's id only, never by name or email,
and a test keeps that. New: the app stores an email only when the token says it is confirmed (`email_verified`), for web and
MCP alike, so an address changed later in Keycloak opens no invite either.

**D4. Guarding the form.** Brute-force protection on, and a password policy (at least 10 characters, not the user name or
email). No captcha: the app is reached on this computer and the home network only.

**D5. Applying it.** `apply-dnd-realm.sh` changes the running realm and is safe to run again.

## Risks

- The mail goes to Mailpit on this computer. Somebody elsewhere can confirm an address only once real mail is set up.
- Anyone who reaches the sign-in page can make an account and use the chat. The chat's limits per user stay.
