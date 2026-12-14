namespace Library;

public sealed class Catalog(IUnitOfWork work)
{
    public async Task<Book> RegisterAsync(string title, params Author[] authors)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (authors.Length == 0) throw new ArgumentException("Укажите автора.");

        var book = new Book { Title = title.Trim() };
        foreach (var author in authors)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(author.Name);
            var current = author.Id == 0 ? author :
                await work.Authors.GetByIdAsync(author.Id)
                ?? throw new ArgumentException("Автор не найден.");
            if (!book.Authors.Contains(current)) book.Authors.Add(current);
        }
        foreach (var author in book.Authors.Where(a => a.Id == 0))
            await work.Authors.AddAsync(author);
        await work.Books.AddAsync(book);
        await work.SaveAsync();
        return book;
    }
}
