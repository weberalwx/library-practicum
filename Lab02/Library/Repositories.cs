using Microsoft.EntityFrameworkCore;

namespace Library;

public class GenericRepository<T>(DbContext db) : IRepository<T> where T : class
{
    protected readonly DbSet<T> Items = db.Set<T>();

    public T? GetById(int id) => Items.Find(id);
    public IEnumerable<T> GetAll() => Items.ToList();
    public void Add(T entity) => Items.Add(entity);
    public void Update(T entity) => Items.Update(entity);
    public void Delete(int id)
    {
        if (GetById(id) is T entity) Items.Remove(entity);
    }

    public Task<T?> GetByIdAsync(int id) => Items.FindAsync(id).AsTask();
    public Task<List<T>> GetAllAsync() => Items.ToListAsync();
    public async Task AddAsync(T entity) => await Items.AddAsync(entity);
    public Task UpdateAsync(T entity)
    {
        // Меняется состояние в памяти. Запрос к БД выполняет SaveAsync.
        Update(entity);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(int id)
    {
        if (await GetByIdAsync(id) is T entity) Items.Remove(entity);
    }
}

public sealed class BookRepository(LibraryDb db)
    : GenericRepository<Book>(db), IBookRepository
{
    public Task<List<Book>> ByAuthorAsync(int authorId) =>
        Items.Where(b => b.Authors.Any(a => a.Id == authorId))
             .OrderBy(b => b.Title).ToListAsync();
}

public sealed class AuthorRepository(LibraryDb db)
    : GenericRepository<Author>(db), IAuthorRepository
{
    public Task<List<Author>> FindByNameAsync(string name) =>
        Items.Where(a => a.Name.Contains(name)).OrderBy(a => a.Name).ToListAsync();
}

public sealed class UnitOfWork(LibraryDb db) : IUnitOfWork
{
    public IBookRepository Books { get; } = new BookRepository(db);
    public IAuthorRepository Authors { get; } = new AuthorRepository(db);
    public int Save() => db.SaveChanges();
    public Task<int> SaveAsync() => db.SaveChangesAsync();
}
