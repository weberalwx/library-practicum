namespace Returns;

public enum BookKind { Regular, Rare }

public sealed class Loan
{
    public DateOnly Issued { get; }
    public DateOnly Due { get; }
    public BookKind Kind { get; }

    public Loan(DateOnly issued, DateOnly due, BookKind kind)
    {
        if (due < issued)
            throw new ArgumentOutOfRangeException(nameof(due));

        Issued = issued;
        Due = due;
        Kind = kind;
    }
}
