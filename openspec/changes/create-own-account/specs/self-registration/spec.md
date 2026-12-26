# self-registration

## ADDED Requirements

### Requirement: An own account from the sign-in page

The sign-in page SHALL offer to create an account with a user name, an email and a password. A new account SHALL have no
admin rights.

#### Scenario: A new player

- **WHEN** someone creates an account, opens the link in the mail and signs in
- **THEN** they are in the app as a normal user with no campaigns

### Requirement: The email is confirmed first

An account made this way SHALL NOT get into the app before its email is confirmed.

#### Scenario: Somebody else's email

- **WHEN** someone creates an account with the email of an invited person and can't open its mail
- **THEN** they can't sign in and see no invite

### Requirement: No account takes over another

A new account SHALL NOT become an existing app user because of an equal name or email.

#### Scenario: The name of a service user

- **WHEN** someone creates an account named like a service user of the app
- **THEN** the service user's data stays out of their reach
