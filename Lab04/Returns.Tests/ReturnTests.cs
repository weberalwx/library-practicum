using Returns;

namespace Returns.Tests;

public class ReturnTests
{
    private static readonly DateOnly Due = new(2024, 2, 28);
    private static readonly Loan Regular =
        new(Due.AddDays(-14), Due, BookKind.Regular);

    [Fact]
    public void TwoDaysLateIncludeLeapDay()
    {
        var service = new ReturnService();
        Assert.Equal(10, service.Fee(Regular, new DateOnly(2024, 3, 1)));
    }
}
