using Library;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Lab02.Tests;

public class LibraryTests
{
    [Fact]
    public async Task ChangingAndDeletingBookPreservesCoauthors()
    {
        await using var db = CreateDatabase();
        var work = new UnitOfWork(db);
        var catalog = new Catalog(work);
        var author = new Author { Name = "Илья Ильф" };
        var other = new Author { Name = "Евгений Петров" };
        var book = await catalog.RegisterAsync("12 стульев", author, other);
        db.ChangeTracker.Clear();

        var saved = Assert.Single(await work.Books.ByAuthorAsync(other.Id));
        Assert.Equal(book.Id, saved.Id);
        Assert.Single(await work.Authors.FindByNameAsync("Ильф"));
        saved.Title = "Двенадцать стульев";
        await work.Books.UpdateAsync(saved);
        await work.SaveAsync();
        db.ChangeTracker.Clear();
        Assert.Equal(saved.Title, (await work.Books.GetByIdAsync(saved.Id))?.Title);

        await work.Books.DeleteAsync(saved.Id);
        await work.SaveAsync();
        db.ChangeTracker.Clear();
        Assert.Empty(await work.Books.GetAllAsync());
        Assert.Equal(2, work.Authors.GetAll().Count());
        Assert.Empty(await db.Set<Dictionary<string, object>>("BookAuthors").ToListAsync());
    }

    [Fact]
    public async Task ExistingAuthorDoesNotGetDuplicated()
    {
        await using var db = CreateDatabase();
        var work = new UnitOfWork(db);
        var author = new Author { Name = "Максим Горький" };
        work.Authors.Add(author);
        work.Save();
        db.ChangeTracker.Clear();
        var catalog = new Catalog(work);
        await catalog.RegisterAsync("Детство", author);
        await catalog.RegisterAsync("В людях", author);
        Assert.Single(work.Authors.GetAll());
        Assert.Equal(2, (await work.Books.ByAuthorAsync(author.Id)).Count);
    }

    [Fact]
    public void SaveControlsWhenChangesReachSqlite()
    {
        using var db = CreateDatabase();
        var work = new UnitOfWork(db);
        var author = new Author { Name = "Тест" };
        work.Authors.Add(author);
        Assert.Empty(work.Authors.GetAll());
        work.Save();
        author.Name = "Автор";
        work.Authors.Update(author);
        work.Save();
        db.ChangeTracker.Clear();
        Assert.Equal("Автор", work.Authors.GetById(author.Id)?.Name);
        work.Authors.Delete(author.Id);
        work.Save();
        Assert.Null(work.Authors.GetById(author.Id));
    }

    private static LibraryDb CreateDatabase()
    {
        var db = new LibraryDb(new DbContextOptionsBuilder<LibraryDb>()
            .UseSqlite("Data Source=:memory:").Options);
        db.Database.OpenConnection();
        db.Database.EnsureCreated();
        return db;
    }
}
