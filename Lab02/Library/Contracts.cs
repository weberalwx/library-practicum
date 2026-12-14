namespace Library;

public interface IRepository<T> where T : class
{
    T? GetById(int id);
    IEnumerable<T> GetAll();
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);

    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
}

public interface IBookRepository : IRepository<Book>
{
    Task<List<Book>> ByAuthorAsync(int authorId);
}

public interface IAuthorRepository : IRepository<Author>
{
    Task<List<Author>> FindByNameAsync(string name);
}

public interface IUnitOfWork
{
    IBookRepository Books { get; }
    IAuthorRepository Authors { get; }
    int Save();
    Task<int> SaveAsync();
}
