# RFC 0001: Sign-in

- Author: Drafted with Claude Code for maintainer review
- Status: Draft
- Date: 2026-12-29

## Summary

People sign in with Google. The API runs the whole exchange and gives the browser a session cookie, so no password or token ever reaches our web code or database. On first sign-in we create a user, then ask them to complete their profile. Every endpoint requires a signed-in user unless it is explicitly made public.

## Problem and goals

Today anyone who can reach the API can create any number of profiles and read any profile by id. Friends, introductions, chat and points all need to know who is asking.

This is solved when:

- A new person can go from "Sign in with Google" to a saved profile, and gets the same profile when they return.
- One person can have only one profile, even if they submit the form twice at once.
- A request without a session gets `401` from every endpoint except health checks and sign-in itself.
- `docker compose up --build` still works with only Docker installed and no Google account setup.

## Non-goals

- Passwords, email links, passkeys, or a second provider. The data model leaves room for them.
- Admin roles and permissions.
- Editing a profile, and viewing a friend's. The rules for the second belong to the Circle module.
- Account deletion and signing out all devices. Both are needed before a public launch.

## Proposal

### Sequence

1. The web app calls `GET /api/me`. A `401` means signed out, so it shows "Sign in with Google".
2. The button navigates to `GET /api/auth/login`, which redirects to Google using OpenID Connect (code flow with PKCE).
3. Google returns to `/api/auth/callback`. The API validates the response, finds or creates the user, sets the session cookie and redirects to the web app.
4. The app calls `GET /api/me` again. If `profile` is `null`, it shows the profile form; otherwise it shows the app.

### API

| Endpoint | Access | Behaviour |
| --- | --- | --- |
| `GET /api/auth/login?returnUrl=/` | Public | Starts sign-in. Accepts only local paths in `returnUrl`; anything else becomes `/`. |
| `GET /api/auth/callback` | Public | Handled by the ASP.NET Core OpenID Connect handler. |
| `POST /api/auth/logout` | Signed in | Clears our cookie and returns `204`. It does not sign the person out of Google. |
| `GET /api/me` | Signed in | `{ "suggestedName": "...", "profile": { ... } or null }` |
| `POST /api/profiles` | Signed in | Creates **my** profile. The owner comes from the session, never the request body. `409` if I already have one. |
| `GET /api/profiles/{id}` | Signed in | My own profile only. Any other id returns `404`, until Circle defines who else may see it. |

### Data model

A new `Identity` module with its own schema, plus an owner on each profile:

```
identity.users      id uuid PK, issuer text, subject text, created_at timestamptz
                    UNIQUE (issuer, subject)
profiles.profiles   + user_id uuid NOT NULL, UNIQUE
```

- We identify people by Google's `sub` value, not their email, because [an account's email can change](https://developers.google.com/identity/openid-connect/reference?hl=en).
- We request only the `openid` and `profile` scopes, so we never receive an email address. The name pre-fills the form and is kept only in the session cookie.
- `user_id` has no foreign key, because ADR 0001 keeps modules out of each other's tables. The unique constraints are what guarantee one user per Google account and one profile per user.

### Where the code goes

- **Domain:** `Identity/User` and `UserId`. `Profile.Create` takes a `UserId`.
- **Application:** an `ICurrentUser` port, a `SignIn` command (find or create the user), a `GetMe` query, and changes to `CreateProfile` and `GetProfile`.
- **Infrastructure:** EF configuration, the user repository, and translation of unique-constraint violations into `Conflict`, which would otherwise be a `500`.
- **Api:** cookie and OpenID Connect setup, the auth endpoints, and `ICurrentUser` read from the session. A fallback authorization policy makes new endpoints private by default.
- **Web:** a `features/auth` folder, and the profile form shown only when `profile` is `null`.

### Session and request safety

- The cookie is `HttpOnly`, `SameSite=Strict`, and `Secure` everywhere except local HTTP. It holds our user id and the suggested name, encrypted. It lasts 14 days and renews with use.
- `Strict` works because the page itself loads without the cookie, then calls the API from our own origin. The short-lived cookies used during the Google redirect must be `Lax`, with `ResponseMode=query`, so they survive the return trip.
- Every `POST`, `PUT`, `PATCH` and `DELETE` must carry an `X-One-Degree` header, added once in `src/web/src/lib/api.ts`. Other sites cannot send it without a CORS preflight, which we do not allow. This follows [RFC 10017, section 6.1.3](https://www.rfc-editor.org/rfc/rfc10017.html).
- .NET 10 already returns `401` instead of a login redirect for [JSON endpoints](https://learn.microsoft.com/en-us/dotnet/core/compatibility/aspnet-core/10/cookie-authentication-api-endpoints). Endpoints it does not detect, such as logout, need `DisableCookieRedirect()`.
- The keys that encrypt the cookie are stored in PostgreSQL. Otherwise a new container could sign everyone out, and two replicas could not read each other's cookies. Anyone who can read those keys can forge a session, so database access and backups must be protected accordingly.

### Proxy changes this needs

The API builds the Google callback address from the host it sees, and both current proxies change that host:

- `nginx.conf` sends `$host`, which drops the port, so the callback would go to `http://localhost` instead of `http://localhost:3000`. Use `$http_host`.
- Vite's shorthand proxy setting replaces the host with the API's own. Use the long form with `changeOrigin: false`.
- Behind HTTPS in Kubernetes, the API must read `X-Forwarded-Proto`, and trust it only from the ingress.

### Local development and tests

`docker compose up` must work without Google credentials, so there is a development sign-in: a page listing two or three made-up people. It issues the same cookie through the same `SignIn` command, and having several people will help when testing introductions.

It is a deliberate way around real sign-in, so it needs its own setting (`Auth:DevSignIn`) **and** the Development environment. The API refuses to start if the setting is on anywhere else, and a test proves it. Compose runs in Development, so the compose stack must never be exposed publicly.

To use real Google sign-in, create an OAuth client in Google Cloud and supply `Auth__Google__ClientId` and `Auth__Google__ClientSecret` through user secrets or `.env`, and later a Kubernetes Secret. They are never committed.

### Failure modes

| Failure | Result |
| --- | --- |
| Person cancels, or the callback is invalid or expired | Back to the sign-in screen with a "try again" message. No user is created. |
| Google is unreachable | New sign-ins fail with the same message. Existing sessions keep working. |
| Two first sign-ins at once | The unique constraint stops the second insert; it reads the existing user and continues. |
| Two profile submissions at once | One succeeds and the other gets `409`. |
| A cookie is stolen | It works until it expires. Logout clears only that browser's copy, which is why signing out all devices is needed before launch. |

## Alternatives

| Option | Why not now |
| --- | --- |
| Tokens held in the browser | Any script injected into the page could take them. RFC 10017 strongly recommends the server-side approach for apps that handle personal data. |
| Our own passwords (ASP.NET Core Identity) | No Google account needed, but we take on password storage, resets, email delivery and abuse protection. |
| Keycloak | Good Kubernetes practice and supports many providers, but it is another stateful service to run, secure and upgrade before the product has users. |
| Hosted service (Auth0, Entra External ID) | Many sign-in methods quickly, but adds a vendor and more setup than one provider needs. |

Switching to Keycloak or a hosted service later mostly means changing OpenID Connect settings. Existing users would need linking, because their `issuer` and `subject` would change.

## Rollout, migration and rollback

Three pull requests, each leaving `main` working:

1. **Identity and session (L):** the users table, cookie, development sign-in, `/api/me`, logout and the header check.
2. **Owned profiles (M):** `user_id`, the private-by-default policy, the new profile rules, and the web sign-in and profile screens.
3. **Google (M):** OpenID Connect, proxy changes and setup notes in the README.

The app must not go online before all three are merged.

**Migration:** existing profiles have no owner, so the second migration deletes them before adding `user_id`. This is acceptable only because the app is not online and they are test data.

**Rollback:** revert the pull request and run the migration's `Down`, which drops the new column or table. Deleted test profiles do not come back.

**Tests:** domain and handler tests as usual. Integration tests cover `401` without a session, one profile per user, another person's profile returning `404`, a missing header being rejected, unsafe `returnUrl` values, and the development sign-in guard.

Once accepted, record "server-side sign-in with a session cookie" as ADR 0005.

## Open questions

1. Is Google alone enough for the first users? This draft assumes yes. Anyone without a Google account cannot join until a second method exists.
2. Is 14 days the right session length? It is a setting, so it is easy to change.
