using LedgerForge.Domain;

namespace LedgerForge.UnitTests;

public sealed class JournalPostingTests
{
    private static readonly Guid DebitAccountId = new("00000000-0000-0000-0000-000000000001");
    private static readonly Guid CreditAccountId = new("00000000-0000-0000-0000-000000000002");
    private static readonly Guid OriginalTransferId = new("00000000-0000-0000-0000-000000000003");

    [Theory]
    [InlineData(JournalPostingKind.SimulatedFunding, 1L)]
    [InlineData(JournalPostingKind.WalletTransfer, 1234L)]
    [InlineData(JournalPostingKind.WalletTransfer, long.MaxValue)]
    public void Create_PreservesKindAccountDirectionsAndAmount(JournalPostingKind kind, long cents)
    {
        var amount = UsdAmount.FromCents(cents);

        var posting = JournalPosting.Create(kind, DebitAccountId, CreditAccountId, amount);

        Assert.Equal(kind, posting.Kind);
        Assert.Equal(DebitAccountId, posting.DebitAccountId);
        Assert.Equal(CreditAccountId, posting.CreditAccountId);
        Assert.Equal(cents, posting.Amount.Cents);
        Assert.Null(posting.OriginalTransferId);
    }

    [Fact]
    public void Create_RejectsAnEmptyDebitAccountId()
    {
        var amount = UsdAmount.FromCents(1);

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.Create(JournalPostingKind.WalletTransfer, Guid.Empty, CreditAccountId, amount));

        Assert.Equal("debitAccountId", exception.ParamName);
    }

    [Fact]
    public void Create_RejectsAnEmptyCreditAccountId()
    {
        var amount = UsdAmount.FromCents(1);

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.Create(JournalPostingKind.WalletTransfer, DebitAccountId, Guid.Empty, amount));

        Assert.Equal("creditAccountId", exception.ParamName);
    }

    [Fact]
    public void Create_RejectsTheSameAccountOnBothSides()
    {
        var amount = UsdAmount.FromCents(1);

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.Create(JournalPostingKind.WalletTransfer, DebitAccountId, DebitAccountId, amount));

        Assert.Equal("creditAccountId", exception.ParamName);
    }

    [Fact]
    public void Create_RejectsANullAmount()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            JournalPosting.Create(JournalPostingKind.WalletTransfer, DebitAccountId, CreditAccountId, null!));

        Assert.Equal("amount", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(99)]
    public void Create_RejectsUndefinedPostingKinds(int value)
    {
        var kind = (JournalPostingKind)value;
        var amount = UsdAmount.FromCents(1);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            JournalPosting.Create(kind, DebitAccountId, CreditAccountId, amount));

        Assert.Equal("kind", exception.ParamName);
    }

    [Fact]
    public void Create_RejectsAReversalWithoutAnOriginalTransfer()
    {
        var amount = UsdAmount.FromCents(1);

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.Create(JournalPostingKind.TransferReversal, DebitAccountId, CreditAccountId, amount));

        Assert.Equal("kind", exception.ParamName);
    }

    [Theory]
    [InlineData(1234L)]
    [InlineData(long.MaxValue)]
    public void CreateReversal_SwapsTheAccountsAndKeepsTheAmountAndOriginalId(long cents)
    {
        var amount = UsdAmount.FromCents(cents);
        var original = JournalPosting.Create(
            JournalPostingKind.WalletTransfer, DebitAccountId, CreditAccountId, amount);

        var reversal = JournalPosting.CreateReversal(OriginalTransferId, original);

        Assert.Equal(JournalPostingKind.TransferReversal, reversal.Kind);
        Assert.Equal(CreditAccountId, reversal.DebitAccountId);
        Assert.Equal(DebitAccountId, reversal.CreditAccountId);
        Assert.Equal(cents, reversal.Amount.Cents);
        Assert.Equal(OriginalTransferId, reversal.OriginalTransferId);
        Assert.Equal(JournalPostingKind.WalletTransfer, original.Kind);
        Assert.Equal(DebitAccountId, original.DebitAccountId);
        Assert.Equal(CreditAccountId, original.CreditAccountId);
        Assert.Equal(cents, original.Amount.Cents);
        Assert.Null(original.OriginalTransferId);
    }

    [Fact]
    public void CreateReversal_RejectsAnEmptyOriginalTransferId()
    {
        var original = JournalPosting.Create(
            JournalPostingKind.WalletTransfer, DebitAccountId, CreditAccountId, UsdAmount.FromCents(1));

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.CreateReversal(Guid.Empty, original));

        Assert.Equal("originalTransferId", exception.ParamName);
    }

    [Fact]
    public void CreateReversal_RejectsANullOriginalTransfer()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            JournalPosting.CreateReversal(OriginalTransferId, null!));

        Assert.Equal("originalTransfer", exception.ParamName);
    }

    [Fact]
    public void CreateReversal_RejectsAFundingPosting()
    {
        var original = JournalPosting.Create(
            JournalPostingKind.SimulatedFunding, DebitAccountId, CreditAccountId, UsdAmount.FromCents(1));

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.CreateReversal(OriginalTransferId, original));

        Assert.Equal("originalTransfer", exception.ParamName);
    }

    [Fact]
    public void CreateReversal_RejectsAnotherReversal()
    {
        var original = JournalPosting.Create(
            JournalPostingKind.WalletTransfer, DebitAccountId, CreditAccountId, UsdAmount.FromCents(1));
        var reversal = JournalPosting.CreateReversal(OriginalTransferId, original);
        var reversalId = new Guid("00000000-0000-0000-0000-000000000004");

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.CreateReversal(reversalId, reversal));

        Assert.Equal("originalTransfer", exception.ParamName);
    }
}
