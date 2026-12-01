using LedgerForge.Domain;

namespace LedgerForge.UnitTests;

public sealed class WalletBalanceTests
{
    [Theory]
    [InlineData(0L)]
    [InlineData(1234L)]
    [InlineData(long.MaxValue)]
    public void FromCents_PreservesBalancesWithinTheRange(long cents)
    {
        var balance = WalletBalance.FromCents(cents);

        Assert.Equal(cents, balance.Cents);
    }

    [Theory]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void FromCents_RejectsNegativeBalances(long cents)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => WalletBalance.FromCents(cents));

        Assert.Equal("cents", exception.ParamName);
    }

    [Theory]
    [InlineData(0L, 1L, 1L)]
    [InlineData(1234L, 100L, 1334L)]
    [InlineData(long.MaxValue - 1, 1L, long.MaxValue)]
    public void TryCredit_ReturnsTheIncreasedBalance(long startingCents, long amountCents, long expectedCents)
    {
        var balance = WalletBalance.FromCents(startingCents);
        var amount = UsdAmount.FromCents(amountCents);

        var succeeded = balance.TryCredit(amount, out var updatedBalance);

        Assert.True(succeeded);
        Assert.Equal(expectedCents, updatedBalance?.Cents);
        Assert.Equal(startingCents, balance.Cents);
    }

    [Theory]
    [InlineData(long.MaxValue, 1L)]
    [InlineData(long.MaxValue - 1, 2L)]
    public void TryCredit_RejectsOverflow(long startingCents, long amountCents)
    {
        var balance = WalletBalance.FromCents(startingCents);
        var amount = UsdAmount.FromCents(amountCents);

        var succeeded = balance.TryCredit(amount, out var updatedBalance);

        Assert.False(succeeded);
        Assert.Null(updatedBalance);
        Assert.Equal(startingCents, balance.Cents);
    }

    [Theory]
    [InlineData(1234L, 100L, 1134L)]
    [InlineData(1234L, 1234L, 0L)]
    public void TryDebit_ReturnsTheReducedBalance(long startingCents, long amountCents, long expectedCents)
    {
        var balance = WalletBalance.FromCents(startingCents);
        var amount = UsdAmount.FromCents(amountCents);

        var succeeded = balance.TryDebit(amount, out var updatedBalance);

        Assert.True(succeeded);
        Assert.Equal(expectedCents, updatedBalance?.Cents);
        Assert.Equal(startingCents, balance.Cents);
    }

    [Theory]
    [InlineData(0L, 1L)]
    [InlineData(1234L, 1235L)]
    public void TryDebit_RejectsInsufficientFunds(long startingCents, long amountCents)
    {
        var balance = WalletBalance.FromCents(startingCents);
        var amount = UsdAmount.FromCents(amountCents);

        var succeeded = balance.TryDebit(amount, out var updatedBalance);

        Assert.False(succeeded);
        Assert.Null(updatedBalance);
        Assert.Equal(startingCents, balance.Cents);
    }

    [Fact]
    public void TryCredit_RejectsANullAmount()
    {
        var balance = WalletBalance.FromCents(0);

        Assert.Throws<ArgumentNullException>("amount", () =>
        {
            balance.TryCredit(null!, out _);
        });
    }

    [Fact]
    public void TryDebit_RejectsANullAmount()
    {
        var balance = WalletBalance.FromCents(0);

        Assert.Throws<ArgumentNullException>("amount", () =>
        {
            balance.TryDebit(null!, out _);
        });
    }
}
