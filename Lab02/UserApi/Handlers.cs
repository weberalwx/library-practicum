using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace UserApi;

public static class Handlers
{
    private static IResult Missing() =>
        Results.NotFound(new { error = "Пользователь не найден." });

    private static IResult Duplicate() =>
        Results.Conflict(new { error = "Логин занят." });

    public static async Task<IResult> Save(int? id, UserInput input, UserDb db,
        IPasswordHasher<User> hasher)
    {
        var login = input.Login?.Trim();
        if (login is not { Length: >= 3 and <= 32 } ||
            !login.All(c => char.IsAsciiLetterOrDigit(c) || c == '_'))
            return Results.BadRequest(new { error = "Недопустимый логин." });
        if (input.PassHash is not { Length: 64 } || !input.PassHash.All(Uri.IsHexDigit))
            return Results.BadRequest(new { error = "Ожидается SHA-256 в hex." });

        var user = id.HasValue ? await db.Users.FindAsync(id.Value) : new User();
        if (user is null) return Missing();
        if (await db.Users.AnyAsync(u => u.Login == login && u.Id != id))
            return Duplicate();

        user.Login = login;
        user.PassHash = hasher.HashPassword(user, input.PassHash.ToLowerInvariant());
        if (!id.HasValue) db.Users.Add(user);
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException e) when (
            e.InnerException is SqliteException { SqliteExtendedErrorCode: 2067 })
        {
            // Другой запрос мог занять логин после проверки.
            return Duplicate();
        }
        catch (DbUpdateConcurrencyException) { return Missing(); }

        var info = new UserInfo(user.Id, user.Login);
        return id.HasValue ? Results.Ok(info) : Results.Created($"/user/{user.Id}", info);
    }

    public static async Task<IResult> Read(int id, UserDb db)
    {
        var info = await db.Users.Where(u => u.Id == id)
            .Select(u => new UserInfo(u.Id, u.Login)).SingleOrDefaultAsync();
        return info is null ? Missing() : Results.Ok(info);
    }

    public static async Task<IResult> Delete(int id, UserDb db)
    {
        var rows = await db.Users.Where(u => u.Id == id).ExecuteDeleteAsync();
        return rows == 0 ? Missing() : Results.Ok(new { deleted = id });
    }
}
