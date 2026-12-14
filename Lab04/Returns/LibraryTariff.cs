namespace Returns;

public sealed class LibraryTariff : ITariff
{
    public int DailyRate(BookKind kind) => kind switch
    {
        BookKind.Regular => 5,
        BookKind.Rare => 15,
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
