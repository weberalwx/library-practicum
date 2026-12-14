using Microsoft.Data.Sqlite;

namespace Library.DAL;

public interface ILoanStore
{
    bool TryIssue(int copy, int reader, int staff, DateOnly start, DateOnly due);
    bool TryReturn(int copy, DateOnly date);
    int Available(int book);
}

/// <summary>Одна открытая SQLite-сессия на время демонстрации.</summary>
public sealed class LoanStore : ILoanStore, IDisposable
{
    private readonly SqliteConnection db = new("Data Source=:memory:");

    public LoanStore()
    {
        db.Open();
        foreach (var script in new[] { "Schema.sql", "Seed.sql" })
        {
            using var command = db.CreateCommand();
            command.CommandText = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, script));
            command.ExecuteNonQuery();
        }
    }

    public bool TryIssue(int copy, int reader, int staff, DateOnly start, DateOnly due)
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            INSERT INTO Loans(CopyId,ReaderId,StaffId,IssuedOn,DueOn)
            VALUES ($copy,$reader,$staff,$issued,$due)
            ON CONFLICT(CopyId) WHERE ReturnedOn IS NULL DO NOTHING
            """;
        cmd.Parameters.AddWithValue("$copy", copy);
        cmd.Parameters.AddWithValue("$reader", reader);
        cmd.Parameters.AddWithValue("$staff", staff);
        cmd.Parameters.AddWithValue("$issued", start.ToString("O"));
        cmd.Parameters.AddWithValue("$due", due.ToString("O"));
        return cmd.ExecuteNonQuery() == 1;
    }

    public bool TryReturn(int copy, DateOnly date)
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            UPDATE Loans SET ReturnedOn=$date
            WHERE CopyId=$copy AND ReturnedOn IS NULL AND IssuedOn <= $date
            """;
        cmd.Parameters.AddWithValue("$date", date.ToString("O"));
        cmd.Parameters.AddWithValue("$copy", copy);
        return cmd.ExecuteNonQuery() == 1;
    }

    public int Available(int book)
    {
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            SELECT COUNT(*) FROM Copies c WHERE c.BookId=$book AND NOT EXISTS
            (SELECT 1 FROM Loans l WHERE l.CopyId=c.Id AND l.ReturnedOn IS NULL)
            """;
        cmd.Parameters.AddWithValue("$book", book);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public void Dispose() => db.Dispose();
}
