using Microsoft.EntityFrameworkCore;

namespace Library;

public class Book
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public List<Author> Authors { get; } = [];
}

public class Author
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Book> Books { get; } = [];
}

public sealed class LibraryDb(DbContextOptions<LibraryDb> options)
    : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Book>().HasMany(b => b.Authors)
            .WithMany(a => a.Books)
            .UsingEntity("BookAuthors",
                r => r.HasOne(typeof(Author)).WithMany().HasForeignKey("AuthorId"),
                l => l.HasOne(typeof(Book)).WithMany().HasForeignKey("BookId"),
                j => j.HasKey("BookId", "AuthorId"));
    }
}
