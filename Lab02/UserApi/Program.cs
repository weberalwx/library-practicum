using UserApi;

await using var app = UserServer.Create("users.db", 5082);
await app.RunAsync();
