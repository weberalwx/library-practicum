using System.Net;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace UserApi;

public static class UserServer
{
    public static WebApplication Create(string path, int port)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.ConfigureKestrel(k => k.Listen(IPAddress.Loopback, port));
        var connection = new SqliteConnectionStringBuilder
        {
            DataSource = path, Pooling = false
        };
        builder.Services.AddDbContext<UserDb>(o => o.UseSqlite(connection.ToString()));
        builder.Services.Configure<PasswordHasherOptions>(o => o.IterationCount = 210000);
        builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        builder.Services.Configure<RouteHandlerOptions>(
            o => o.ThrowOnBadRequest = false);

        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
            scope.ServiceProvider.GetRequiredService<UserDb>().Database.EnsureCreated();

        app.UseStatusCodePages(ctx => ctx.HttpContext.Response
            .WriteAsJsonAsync(new { error = "Проверьте адрес и формат запроса." }));
        app.MapPost("/user", (UserInput input, UserDb db, IPasswordHasher<User> hash)
            => Handlers.Save(null, input, db, hash));
        app.MapPut("/user/{id:int}", (int id, UserInput input, UserDb db,
            IPasswordHasher<User> hash) => Handlers.Save(id, input, db, hash));
        app.MapGet("/user/{id:int}", Handlers.Read);
        app.MapDelete("/user/{id:int}", Handlers.Delete);
        return app;
    }
}
