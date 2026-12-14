namespace Returns;

public sealed class ReturnService
{
    private readonly LibraryTariff tariff = new();

    public int Fee(Loan loan, DateOnly returned)
    {
        ArgumentNullException.ThrowIfNull(loan);
        if (returned < loan.Issued)
            throw new ArgumentOutOfRangeException(nameof(returned));

        int days = returned.DayNumber - loan.Due.DayNumber;
        if (days <= 0)
            return 0;

        int rate = tariff.DailyRate(loan.Kind);
        int amount = 0;
        for (int i = 0; i < days; i++)
            amount += rate;

        return Math.Min(amount, 300);
    }
}
