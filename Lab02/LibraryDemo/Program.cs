using Library;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

await using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();
var options = new DbContextOptionsBuilder<LibraryDb>()
    .UseSqlite(connection).Options;
await using var db = new LibraryDb(options);
await db.Database.EnsureCreatedAsync();

var work = new UnitOfWork(db);
var catalog = new Catalog(work);
var first = new Author { Name = "Илья Ильф" };
var second = new Author { Name = "Евгений Петров" };
var book = await catalog.RegisterAsync("12 стульев", first, second);
Console.WriteLine($"Добавлена книга №{book.Id}: {book.Title}");
db.ChangeTracker.Clear();

var author = (await work.Authors.FindByNameAsync("Петров")).Single();
var found = (await work.Books.ByAuthorAsync(author.Id)).Single();
Console.WriteLine($"Поиск по автору {author.Name}: {found.Title}");
found.Title = "Двенадцать стульев";
await work.Books.UpdateAsync(found);
await work.SaveAsync();
db.ChangeTracker.Clear();
Console.WriteLine($"После правки: {work.Books.GetById(book.Id)?.Title}");

await work.Books.DeleteAsync(book.Id);
await work.SaveAsync();
Console.WriteLine($"Осталось книг: {work.Books.GetAll().Count()}");
Console.WriteLine($"Осталось авторов: {work.Authors.GetAll().Count()}");
