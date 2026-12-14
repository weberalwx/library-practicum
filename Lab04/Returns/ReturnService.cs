namespace Returns;

public sealed class ReturnService
{
    private const int Limit = 300;
    private readonly ITariff tariff;

    public ReturnService() : this(new LibraryTariff()) { }

    public ReturnService(ITariff tariff)
    {
        ArgumentNullException.ThrowIfNull(tariff);
        this.tariff = tariff;
    }

    public int Fee(Loan loan, DateOnly returned)
    {
        ArgumentNullException.ThrowIfNull(loan);
        if (returned < loan.Issued)
            throw new ArgumentOutOfRangeException(nameof(returned));

        int days = returned.DayNumber - loan.Due.DayNumber;
        if (days <= 0)
            return 0;

        int rate = GetRate(loan.Kind);
        if (rate < 0)
            throw new InvalidOperationException("Negative rate");

        return (int)Math.Min((long)days * rate, Limit);
    }

    private int GetRate(BookKind kind)
    {
        try
        {
            return tariff.DailyRate(kind);
        }
        catch (IOException error)
        {
            throw new InvalidOperationException(
                "Tariff unavailable", error);
        }
    }
}
