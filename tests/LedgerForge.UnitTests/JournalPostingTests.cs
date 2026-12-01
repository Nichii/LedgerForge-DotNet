using LedgerForge.Domain;

namespace LedgerForge.UnitTests;

public sealed class JournalPostingTests
{
    private static readonly Guid DebitAccountId = new("00000000-0000-0000-0000-000000000001");
    private static readonly Guid CreditAccountId = new("00000000-0000-0000-0000-000000000002");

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
}
