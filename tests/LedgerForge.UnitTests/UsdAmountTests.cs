using LedgerForge.Domain;

namespace LedgerForge.UnitTests;

public sealed class UsdAmountTests
{
    [Theory]
    [InlineData(1L)]
    [InlineData(1234L)]
    [InlineData(long.MaxValue)]
    public void FromCents_PreservesPositiveAmounts(long cents)
    {
        var amount = UsdAmount.FromCents(cents);

        Assert.Equal(cents, amount.Cents);
    }

    [Theory]
    [InlineData(0L)]
    [InlineData(-1L)]
    [InlineData(long.MinValue)]
    public void FromCents_RejectsNonPositiveAmounts(long cents)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => UsdAmount.FromCents(cents));

        Assert.Equal("cents", exception.ParamName);
    }

    [Fact]
    public void AmountsWithTheSameCents_AreEqual()
    {
        var first = UsdAmount.FromCents(1234);
        var second = UsdAmount.FromCents(1234);

        Assert.Equal(first, second);
    }

    [Fact]
    public void AmountsWithDifferentCents_AreNotEqual()
    {
        var first = UsdAmount.FromCents(1234);
        var second = UsdAmount.FromCents(1235);

        Assert.NotEqual(first, second);
    }
}
