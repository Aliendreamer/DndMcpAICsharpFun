using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Auth;

public sealed class UserRepository(IDbContextFactory<AppDbContext> dbf, TimeProvider clock)
{
    private static readonly TimeSpan SignInStampInterval = TimeSpan.FromMinutes(5);

    private readonly TimeProvider _clock = clock;

    /// <summary>Finds a local service user (e.g. <c>eval</c>): only rows with NO Keycloak subject match, so a Keycloak account sharing the name is never picked.</summary>
    public async Task<User?> FindServiceUserAsync(string username, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Users.AsNoTracking()
            .Where(u => u.Username == username && u.KeycloakSubject == null)
            .OrderBy(u => u.Id)
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>Returns the service user's id, creating the subject-less row if it does not exist yet.</summary>
    public async Task<long> EnsureServiceUserAsync(string username, CancellationToken ct) =>
        (await FindServiceUserAsync(username, ct))?.Id ?? await CreateAsync(username, ct);

    /// <summary>Creates a user with no Keycloak subject (the eval seed, tests).</summary>
    public async Task<long> CreateAsync(string username, CancellationToken ct = default)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var user = new User(0, username);
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return user.Id;
    }

    /// <summary>
    /// Creates the local row for a Keycloak account on first sight and refreshes its username/email after.
    /// Matches by <paramref name="subject"/> only — a same-named local user (e.g. <c>eval</c>) is never taken over.
    /// A null <paramref name="email"/> means "no confirmed address": the stored one stays.
    /// </summary>
    public async Task<UpsertResult> UpsertByKeycloakSubjectAsync(string subject, string username, string? email, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var now = _clock.GetUtcNow();
        var existing = await db.Users.FirstOrDefaultAsync(u => u.KeycloakSubject == subject, ct);
        if (existing is null)
        {
            var created = new User(0, username) { KeycloakSubject = subject, Email = email, CreatedAt = now, LastSignInAt = now };
            db.Users.Add(created);
            try
            {
                await db.SaveChangesAsync(ct);
                return new UpsertResult(created.Id, UserStatus.Active);
            }
            catch (DbUpdateException)
            {
                // Concurrent first sign-in for the same subject: the other request won; fall through to reuse it.
                db.Entry(created).State = EntityState.Detached;
                existing = await db.Users.FirstOrDefaultAsync(u => u.KeycloakSubject == subject, ct)
                    ?? throw new InvalidOperationException("Could not create or find the user for the Keycloak subject.");
            }
        }

        // Refused (non-Active) accounts are never stamped; active ones are written at most every SignInStampInterval
        // unless the profile changed, so a busy MCP client does not cost one UPDATE per request.
        var stale = existing.LastSignInAt is not { } last || now - last >= SignInStampInterval;
        email ??= existing.Email;
        var profileChanged = existing.Username != username || existing.Email != email;
        if (existing.Status == UserStatus.Active && (stale || profileChanged))
        {
            await db.Users.Where(u => u.Id == existing.Id)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(u => u.Username, username)
                    .SetProperty(u => u.Email, email)
                    .SetProperty(u => u.LastSignInAt, now), ct);
        }
        return new UpsertResult(existing.Id, existing.Status);
    }

    /// <summary>
    /// One page of the Keycloak-linked accounts (service users such as <c>eval</c> have no subject and are excluded),
    /// by username, with the total that match the filters. Paging and filtering run in SQL.
    /// </summary>
    public async Task<UserAccountPage> ListAccountsPageAsync(UserListQuery query, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var accounts = db.Users.AsNoTracking().Where(u => u.KeycloakSubject != null);
        accounts = query.Status switch
        {
            UserStatusFilter.ActiveAndDisabled => accounts.Where(u => u.Status != UserStatus.Deleted),
            UserStatusFilter.Active => accounts.Where(u => u.Status == UserStatus.Active),
            UserStatusFilter.Disabled => accounts.Where(u => u.Status == UserStatus.Disabled),
            UserStatusFilter.Deleted => accounts.Where(u => u.Status == UserStatus.Deleted),
            _ => accounts,
        };
        if (query.Search?.Trim() is { Length: > 0 } search)
        {
            var pattern = LikePattern.Contains(search);
            accounts = accounts.Where(u =>
                EF.Functions.ILike(u.Username, pattern, LikePattern.Escape)
                || (u.Email != null && EF.Functions.ILike(u.Email, pattern, LikePattern.Escape)));
        }
        if (query.OnlySubjects is { } subjects)
        {
            var list = subjects.ToList();
            accounts = accounts.Where(u => list.Contains(u.KeycloakSubject!));
        }

        var total = await accounts.CountAsync(ct);
        var pageSize = Math.Max(1, query.PageSize);
        var items = await accounts
            .OrderBy(u => u.Username).ThenBy(u => u.Id)
            .Skip((Math.Max(1, query.Page) - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);
        return new UserAccountPage(items, total);
    }

    public async Task<User?> GetAsync(long id, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);
    }

    public async Task<User?> FindBySubjectAsync(string subject, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.KeycloakSubject == subject, ct);
    }

    /// <summary>Creates the local row for a Keycloak account an admin just created (no sign-in yet).</summary>
    public async Task<long> CreateLinkedAsync(string subject, string username, string? email, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var user = new User(0, username) { KeycloakSubject = subject, Email = email, CreatedAt = _clock.GetUtcNow() };
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return user.Id;
    }

    /// <summary>Returns the number of rows updated (0 when the user no longer exists).</summary>
    public async Task<int> SetStatusAsync(long id, UserStatus status, DateTimeOffset? deletedAt, DateTimeOffset? purgeAfter, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Users.Where(u => u.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(u => u.Status, status)
                .SetProperty(u => u.DeletedAt, deletedAt)
                .SetProperty(u => u.PurgeAfter, purgeAfter), ct);
    }

    public async Task<UserStatus?> GetStatusAsync(long id, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Users.AsNoTracking().Where(u => u.Id == id).Select(u => (UserStatus?)u.Status).FirstOrDefaultAsync(ct);
    }

    /// <summary>Soft-deleted accounts whose purge date has arrived.</summary>
    public async Task<IReadOnlyList<User>> ListPurgeDueAsync(DateTimeOffset now, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        return await db.Users.AsNoTracking()
            .Where(u => u.Status == UserStatus.Deleted && u.PurgeAfter != null && u.PurgeAfter <= now)
            .OrderBy(u => u.PurgeAfter)
            .ToListAsync(ct);
    }
}

/// <summary>Outcome of a sign-in upsert: the local id and the account's current status (never changed by the upsert).</summary>
public sealed record UpsertResult(long UserId, UserStatus Status);