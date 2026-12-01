using LedgerForge.Domain;

namespace LedgerForge.UnitTests;

public sealed class SimulatedFundingTests
{
    private static readonly Guid ClearingAccountId = new("00000000-0000-0000-0000-000000000001");
    private static readonly Guid WalletAccountId = new("00000000-0000-0000-0000-000000000002");

    [Theory]
    [InlineData(0L, 1234L)]
    [InlineData(long.MaxValue - 1, 1L)]
    public void TryCreatePosting_DebitsClearingAndCreditsTheWallet(long startingCents, long amountCents)
    {
        var balance = WalletBalance.FromCents(startingCents);
        var amount = UsdAmount.FromCents(amountCents);

        var succeeded = SimulatedFunding.TryCreatePosting(
            ClearingAccountId, WalletAccountId, balance, amount, out var posting);

        Assert.True(succeeded);
        Assert.NotNull(posting);
        Assert.Equal(JournalPostingKind.SimulatedFunding, posting.Kind);
        Assert.Equal(ClearingAccountId, posting.DebitAccountId);
        Assert.Equal(WalletAccountId, posting.CreditAccountId);
        Assert.Equal(amountCents, posting.Amount.Cents);
        Assert.Equal(startingCents, balance.Cents);
    }

    [Theory]
    [InlineData(long.MaxValue, 1L)]
    [InlineData(long.MaxValue - 1, 2L)]
    public void TryCreatePosting_RejectsFundingThatWouldOverflow(long startingCents, long amountCents)
    {
        var balance = WalletBalance.FromCents(startingCents);
        var amount = UsdAmount.FromCents(amountCents);

        var succeeded = SimulatedFunding.TryCreatePosting(
            ClearingAccountId, WalletAccountId, balance, amount, out var posting);

        Assert.False(succeeded);
        Assert.Null(posting);
        Assert.Equal(startingCents, balance.Cents);
    }

    [Fact]
    public void TryCreatePosting_RejectsTheSameClearingAndWalletAccount()
    {
        var balance = WalletBalance.FromCents(0);
        var amount = UsdAmount.FromCents(1);

        Assert.Throws<ArgumentException>(() =>
        {
            SimulatedFunding.TryCreatePosting(ClearingAccountId, ClearingAccountId, balance, amount, out _);
        });
    }

    [Fact]
    public void TryCreatePosting_RejectsANullBalance()
    {
        var amount = UsdAmount.FromCents(1);

        Assert.Throws<ArgumentNullException>("walletBalance", () =>
        {
            SimulatedFunding.TryCreatePosting(ClearingAccountId, WalletAccountId, null!, amount, out _);
        });
    }

    [Fact]
    public void TryCreatePosting_RejectsANullAmount()
    {
        var balance = WalletBalance.FromCents(0);

        Assert.Throws<ArgumentNullException>("amount", () =>
        {
            SimulatedFunding.TryCreatePosting(ClearingAccountId, WalletAccountId, balance, null!, out _);
        });
    }
}
