using LedgerForge.Domain;

namespace LedgerForge.UnitTests;

public sealed class TransferReversalTests
{
    private static readonly Guid OriginalSenderId = new("00000000-0000-0000-0000-000000000001");
    private static readonly Guid OriginalRecipientId = new("00000000-0000-0000-0000-000000000002");
    private static readonly Guid OriginalTransferId = new("00000000-0000-0000-0000-000000000003");

    [Theory]
    [InlineData(7000L, 5000L, 3000L)]
    [InlineData(7000L, 3000L, 3000L)]
    [InlineData(long.MaxValue - 1, 100L, 1L)]
    public void CreatePosting_ReversesTheFullTransfer(
        long originalSenderCents, long originalRecipientCents, long amountCents)
    {
        var originalTransfer = CreateOriginalTransfer(amountCents);
        var originalSenderBalance = WalletBalance.FromCents(originalSenderCents);
        var originalRecipientBalance = WalletBalance.FromCents(originalRecipientCents);

        var outcome = TransferReversal.CreatePosting(
            OriginalTransferId, originalTransfer, originalSenderBalance, originalRecipientBalance, out var posting);

        Assert.Equal(TransferReversalOutcome.Success, outcome);
        Assert.NotNull(posting);
        Assert.Equal(JournalPostingKind.TransferReversal, posting.Kind);
        Assert.Equal(OriginalRecipientId, posting.DebitAccountId);
        Assert.Equal(OriginalSenderId, posting.CreditAccountId);
        Assert.Equal(amountCents, posting.Amount.Cents);
        Assert.Equal(OriginalTransferId, posting.OriginalTransferId);
        Assert.Equal(originalSenderCents, originalSenderBalance.Cents);
        Assert.Equal(originalRecipientCents, originalRecipientBalance.Cents);
    }

    [Theory]
    [InlineData(9500L, 500L, 3000L, TransferReversalOutcome.OriginalRecipientInsufficientFunds)]
    [InlineData(7000L, 0L, 1L, TransferReversalOutcome.OriginalRecipientInsufficientFunds)]
    [InlineData(long.MaxValue, 100L, 1L, TransferReversalOutcome.OriginalSenderBalanceOverflow)]
    [InlineData(long.MaxValue - 1, 100L, 2L, TransferReversalOutcome.OriginalSenderBalanceOverflow)]
    [InlineData(long.MaxValue, 0L, 1L, TransferReversalOutcome.OriginalRecipientInsufficientFunds)]
    public void CreatePosting_DeclinesReversalsOutsideTheBalanceLimits(
        long originalSenderCents,
        long originalRecipientCents,
        long amountCents,
        TransferReversalOutcome expectedOutcome)
    {
        var originalTransfer = CreateOriginalTransfer(amountCents);
        var originalSenderBalance = WalletBalance.FromCents(originalSenderCents);
        var originalRecipientBalance = WalletBalance.FromCents(originalRecipientCents);

        var outcome = TransferReversal.CreatePosting(
            OriginalTransferId, originalTransfer, originalSenderBalance, originalRecipientBalance, out var posting);

        Assert.Equal(expectedOutcome, outcome);
        Assert.Null(posting);
        Assert.Equal(originalSenderCents, originalSenderBalance.Cents);
        Assert.Equal(originalRecipientCents, originalRecipientBalance.Cents);
    }

    [Fact]
    public void CreatePosting_RejectsAFundingPosting()
    {
        var funding = JournalPosting.Create(
            JournalPostingKind.SimulatedFunding, OriginalSenderId, OriginalRecipientId, UsdAmount.FromCents(1));
        var originalSenderBalance = WalletBalance.FromCents(0);
        var originalRecipientBalance = WalletBalance.FromCents(100);

        Assert.Throws<ArgumentException>(() =>
        {
            TransferReversal.CreatePosting(
                OriginalTransferId, funding, originalSenderBalance, originalRecipientBalance, out _);
        });
    }

    [Fact]
    public void CreatePosting_RejectsAnEmptyOriginalTransferId()
    {
        var originalTransfer = CreateOriginalTransfer(1);
        var originalSenderBalance = WalletBalance.FromCents(0);
        var originalRecipientBalance = WalletBalance.FromCents(100);

        Assert.Throws<ArgumentException>("originalTransferId", () =>
        {
            TransferReversal.CreatePosting(
                Guid.Empty, originalTransfer, originalSenderBalance, originalRecipientBalance, out _);
        });
    }

    [Fact]
    public void CreatePosting_RejectsANullOriginalSenderBalance()
    {
        var originalTransfer = CreateOriginalTransfer(1);
        var originalRecipientBalance = WalletBalance.FromCents(100);

        Assert.Throws<ArgumentNullException>("originalSenderBalance", () =>
        {
            TransferReversal.CreatePosting(
                OriginalTransferId, originalTransfer, null!, originalRecipientBalance, out _);
        });
    }

    [Fact]
    public void CreatePosting_RejectsANullOriginalRecipientBalance()
    {
        var originalTransfer = CreateOriginalTransfer(1);
        var originalSenderBalance = WalletBalance.FromCents(0);

        Assert.Throws<ArgumentNullException>("originalRecipientBalance", () =>
        {
            TransferReversal.CreatePosting(
                OriginalTransferId, originalTransfer, originalSenderBalance, null!, out _);
        });
    }

    private static JournalPosting CreateOriginalTransfer(long cents)
    {
        return JournalPosting.Create(
            JournalPostingKind.WalletTransfer, OriginalSenderId, OriginalRecipientId, UsdAmount.FromCents(cents));
    }
}
