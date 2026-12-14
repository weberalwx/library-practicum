using Library.DAL;

namespace Library.BLL;

/// <summary>Правила выдачи и возврата книг в абонементе.</summary>
public sealed class Circulation(ILoanStore store)
{
    public DateOnly Issue(int copy, int reader, int staff, DateOnly start)
    {
        var due = start.AddDays(14);
        if (!store.TryIssue(copy, reader, staff, start, due))
            throw new InvalidOperationException("Этот экземпляр уже выдан.");
        return due;
    }

    public void Return(int copy, DateOnly date)
    {
        if (!store.TryReturn(copy, date))
            throw new InvalidOperationException("Открытая выдача на эту дату не найдена.");
    }

    public int Available(int book) => store.Available(book);
}
