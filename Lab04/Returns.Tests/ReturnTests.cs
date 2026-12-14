using NSubstitute;
using NSubstitute.ExceptionExtensions;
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

    [Theory]
    [InlineData(BookKind.Regular, -14, 0)]
    [InlineData(BookKind.Regular, -1, 0)]
    [InlineData(BookKind.Regular, 0, 0)]
    [InlineData(BookKind.Regular, 1, 5)]
    [InlineData(BookKind.Regular, 59, 295)]
    [InlineData(BookKind.Regular, 60, 300)]
    [InlineData(BookKind.Regular, 61, 300)]
    [InlineData(BookKind.Rare, 1, 15)]
    [InlineData(BookKind.Rare, 19, 285)]
    [InlineData(BookKind.Rare, 20, 300)]
    [InlineData(BookKind.Rare, 21, 300)]
    public void FeeMatchesTariff(BookKind kind, int days, int expected)
    {
        var loan = new Loan(Regular.Issued, Due, kind);
        var actual = new ReturnService().Fee(loan, Due.AddDays(days));
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void DueDateCannotPrecedeIssue()
    {
        Assert.Throws<ArgumentOutOfRangeException>("due",
            () => new Loan(Due, Due.AddDays(-1), BookKind.Rare));
    }

    [Fact]
    public void ReturnCannotPrecedeIssue()
    {
        var date = Regular.Issued.AddDays(-1);
        Assert.Throws<ArgumentOutOfRangeException>("returned",
            () => new ReturnService().Fee(Regular, date));
    }

    [Fact]
    public void MissingLoanIsRejected()
    {
        Assert.Throws<ArgumentNullException>("loan",
            () => new ReturnService().Fee(null!, Due));
    }

    [Fact]
    public void UnknownKindHasNoTariff()
    {
        Assert.Throws<ArgumentOutOfRangeException>("kind",
            () => new LibraryTariff().DailyRate((BookKind)99));
    }

    [Fact]
    public void MissingTariffIsRejected()
    {
        Assert.Throws<ArgumentNullException>("tariff",
            () => new ReturnService(null!));
    }

    [Fact]
    public void OnTimeReturnSkipsTariffLookup()
    {
        var tariff = Substitute.For<ITariff>();
        Assert.Equal(0, new ReturnService(tariff).Fee(Regular, Due));
        tariff.DidNotReceive().DailyRate(Arg.Any<BookKind>());
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(7, 14)]
    [InlineData(int.MaxValue, 300)]
    public void CustomRateIsAppliedOnce(int rate, int expected)
    {
        var tariff = Substitute.For<ITariff>();
        tariff.DailyRate(BookKind.Regular).Returns(rate);
        var service = new ReturnService(tariff);
        Assert.Equal(expected, service.Fee(Regular, Due.AddDays(2)));
        tariff.Received(1).DailyRate(BookKind.Regular);
    }

    [Fact]
    public void NegativeRateIsRejected()
    {
        var tariff = Substitute.For<ITariff>();
        tariff.DailyRate(BookKind.Regular).Returns(-1);
        var service = new ReturnService(tariff);
        var error = Assert.Throws<InvalidOperationException>(
            () => service.Fee(Regular, Due.AddDays(1)));
        Assert.Equal("Negative rate", error.Message);
    }

    [Fact]
    public void TariffFailurePreservesCause()
    {
        var tariff = Substitute.For<ITariff>();
        var cause = new IOException();
        tariff.DailyRate(BookKind.Regular).Throws(cause);
        var service = new ReturnService(tariff);
        var error = Assert.Throws<InvalidOperationException>(
            () => service.Fee(Regular, Due.AddDays(1)));
        Assert.Same(cause, error.InnerException);
    }
}
