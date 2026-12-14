using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using UserApi;
using Xunit;
using Xunit.Abstractions;

namespace Lab02.Tests;

public class ApiTests(ITestOutputHelper log)
{
    [Fact]
    public async Task RealHttpCrudAndValidation()
    {
        var file = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.db");
        try
        {
            await using var app = UserServer.Create(file, 0);
            await app.StartAsync();
            using var client = new HttpClient(new HttpClientHandler { UseProxy = false }) { BaseAddress = new Uri(app.Urls.Single()) };

            async Task<JsonElement> Check(HttpResponseMessage response, int status)
            {
                var body = await response.Content.ReadAsStringAsync();
                var request = response.RequestMessage!;
                log.WriteLine($"{request.Method} {request.RequestUri!.AbsolutePath} " +
                              $"{(int)response.StatusCode} {body}");
                Assert.Equal(status, (int)response.StatusCode);
                Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
                Assert.DoesNotContain("passhash", body, StringComparison.OrdinalIgnoreCase);
                return JsonSerializer.Deserialize<JsonElement>(body);
            }

            var digest = Convert.ToHexString(SHA256.HashData(RandomNumberGenerator.GetBytes(32)));
            var first = new UserInput("reader", digest);
            var created = await Check(await client.PostAsJsonAsync("/user", first), 201);
            var id = created.GetProperty("id").GetInt32();
            var url = $"/user/{id}";
            var user = await Check(await client.GetAsync(url), 200);
            Assert.Equal("reader", user.GetProperty("login").GetString());

            await Check(await client.PostAsJsonAsync("/user", new UserInput("READER", digest)), 409);
            await Check(await client.PostAsJsonAsync("/user", new UserInput("ok1", "raw")), 400);
            await Check(await client.PostAsJsonAsync("/user", new UserInput("!", digest)), 400);
            await Check(await client.PostAsync("/user",
                new StringContent("{", Encoding.UTF8, "application/json")), 400);

            string stored;
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<UserDb>();
                var account = await db.Users.FindAsync(id);
                Assert.NotNull(account);
                stored = account.PassHash;
                Assert.NotEqual(digest.ToLowerInvariant(), stored);
                var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
                Assert.Equal(PasswordVerificationResult.Success,
                    hasher.VerifyHashedPassword(account, stored, digest.ToLowerInvariant()));
            }

            await Check(await client.PostAsJsonAsync("/user", new UserInput("other", digest)), 201);
            await Check(await client.PutAsJsonAsync(url, new UserInput("other", digest)), 409);
            var edited = new UserInput("reader_2", digest);
            await Check(await client.PutAsJsonAsync(url, edited), 200);
            var saved = await Check(await client.GetAsync(url), 200);
            Assert.Equal("reader_2", saved.GetProperty("login").GetString());
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<UserDb>();
                Assert.NotEqual(stored, (await db.Users.FindAsync(id))!.PassHash);
            }

            await Check(await client.DeleteAsync(url), 200);
            await Check(await client.GetAsync(url), 404);
            await Check(await client.PutAsJsonAsync(url, first), 404);
            await Check(await client.DeleteAsync(url), 404);
            await app.StopAsync();
        }
        finally { File.Delete(file); }
    }
}
