using LedgerForge.Domain;

namespace LedgerForge.UnitTests;

public sealed class WalletTransferTests
{
    private static readonly Guid SenderAccountId = new("00000000-0000-0000-0000-000000000001");
    private static readonly Guid RecipientAccountId = new("00000000-0000-0000-0000-000000000002");

    [Theory]
    [InlineData(10000L, 500L, 3000L)]
    [InlineData(3000L, 0L, 3000L)]
    [InlineData(100L, long.MaxValue - 1, 1L)]
    public void CreatePosting_DebitsTheSenderAndCreditsTheRecipient(
        long senderCents, long recipientCents, long amountCents)
    {
        var senderBalance = WalletBalance.FromCents(senderCents);
        var recipientBalance = WalletBalance.FromCents(recipientCents);
        var amount = UsdAmount.FromCents(amountCents);

        var outcome = WalletTransfer.CreatePosting(
            SenderAccountId, RecipientAccountId, senderBalance, recipientBalance, amount, out var posting);

        Assert.Equal(WalletTransferOutcome.Success, outcome);
        Assert.NotNull(posting);
        Assert.Equal(JournalPostingKind.WalletTransfer, posting.Kind);
        Assert.Equal(SenderAccountId, posting.DebitAccountId);
        Assert.Equal(RecipientAccountId, posting.CreditAccountId);
        Assert.Equal(amountCents, posting.Amount.Cents);
        Assert.Equal(senderCents, senderBalance.Cents);
        Assert.Equal(recipientCents, recipientBalance.Cents);
    }

    [Theory]
    [InlineData(0L, 0L, 1L, WalletTransferOutcome.InsufficientFunds)]
    [InlineData(2999L, 0L, 3000L, WalletTransferOutcome.InsufficientFunds)]
    [InlineData(100L, long.MaxValue, 1L, WalletTransferOutcome.RecipientBalanceOverflow)]
    [InlineData(100L, long.MaxValue - 1, 2L, WalletTransferOutcome.RecipientBalanceOverflow)]
    [InlineData(0L, long.MaxValue, 1L, WalletTransferOutcome.InsufficientFunds)]
    public void CreatePosting_DeclinesTransfersOutsideTheBalanceLimits(
        long senderCents, long recipientCents, long amountCents, WalletTransferOutcome expectedOutcome)
    {
        var senderBalance = WalletBalance.FromCents(senderCents);
        var recipientBalance = WalletBalance.FromCents(recipientCents);
        var amount = UsdAmount.FromCents(amountCents);

        var outcome = WalletTransfer.CreatePosting(
            SenderAccountId, RecipientAccountId, senderBalance, recipientBalance, amount, out var posting);

        Assert.Equal(expectedOutcome, outcome);
        Assert.Null(posting);
        Assert.Equal(senderCents, senderBalance.Cents);
        Assert.Equal(recipientCents, recipientBalance.Cents);
    }

    [Fact]
    public void CreatePosting_RejectsASelfTransfer()
    {
        var balance = WalletBalance.FromCents(100);
        var amount = UsdAmount.FromCents(1);

        Assert.Throws<ArgumentException>(() =>
        {
            WalletTransfer.CreatePosting(SenderAccountId, SenderAccountId, balance, balance, amount, out _);
        });
    }

    [Fact]
    public void CreatePosting_RejectsANullSenderBalance()
    {
        var recipientBalance = WalletBalance.FromCents(0);
        var amount = UsdAmount.FromCents(1);

        Assert.Throws<ArgumentNullException>("senderBalance", () =>
        {
            WalletTransfer.CreatePosting(
                SenderAccountId, RecipientAccountId, null!, recipientBalance, amount, out _);
        });
    }

    [Fact]
    public void CreatePosting_RejectsANullRecipientBalance()
    {
        var senderBalance = WalletBalance.FromCents(100);
        var amount = UsdAmount.FromCents(1);

        Assert.Throws<ArgumentNullException>("recipientBalance", () =>
        {
            WalletTransfer.CreatePosting(
                SenderAccountId, RecipientAccountId, senderBalance, null!, amount, out _);
        });
    }

    [Fact]
    public void CreatePosting_RejectsANullAmount()
    {
        var senderBalance = WalletBalance.FromCents(100);
        var recipientBalance = WalletBalance.FromCents(0);

        Assert.Throws<ArgumentNullException>("amount", () =>
        {
            WalletTransfer.CreatePosting(
                SenderAccountId, RecipientAccountId, senderBalance, recipientBalance, null!, out _);
        });
    }
}
