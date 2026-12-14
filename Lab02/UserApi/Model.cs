using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace UserApi;

public class User
{
    public int Id { get; set; }
    public string Login { get; set; } = "";
    [JsonIgnore]
    public string PassHash { get; set; } = "";
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public record UserInput(string? Login, string? PassHash);
public record UserInfo(int Id, string Login);

public sealed class UserDb(DbContextOptions<UserDb> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        var user = model.Entity<User>();
        user.ToTable("User");
        user.Property(u => u.Login).UseCollation("NOCASE");
        user.HasIndex(u => u.Login).IsUnique();
    }
}
