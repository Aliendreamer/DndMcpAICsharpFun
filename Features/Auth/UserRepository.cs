using DndMcpAICsharpFun.Domain;
using DndMcpAICsharpFun.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;

namespace DndMcpAICsharpFun.Features.Auth;

public sealed class UserRepository(IDbContextFactory<AppDbContext> dbf)
{
    public async Task<User?> FindByUsernameAsync(string username)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<bool> ExistsAsync(string username)
    {
        await using var db = await dbf.CreateDbContextAsync();
        return await db.Users.AnyAsync(u => u.Username == username);
    }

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
    /// </summary>
    public async Task<long> UpsertByKeycloakSubjectAsync(string subject, string username, string? email, CancellationToken ct)
    {
        await using var db = await dbf.CreateDbContextAsync(ct);
        var existing = await db.Users.FirstOrDefaultAsync(u => u.KeycloakSubject == subject, ct);
        if (existing is null)
        {
            var created = new User(0, username) { KeycloakSubject = subject, Email = email };
            db.Users.Add(created);
            try
            {
                await db.SaveChangesAsync(ct);
                return created.Id;
            }
            catch (DbUpdateException)
            {
                // Concurrent first sign-in for the same subject: the other request won; fall through to reuse it.
                db.Entry(created).State = EntityState.Detached;
                existing = await db.Users.FirstOrDefaultAsync(u => u.KeycloakSubject == subject, ct)
                    ?? throw new InvalidOperationException("Could not create or find the user for the Keycloak subject.");
            }
        }

        if (existing.Username != username || existing.Email != email)
        {
            await db.Users.Where(u => u.Id == existing.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(u => u.Username, username).SetProperty(u => u.Email, email), ct);
        }
        return existing.Id;
    }
}
