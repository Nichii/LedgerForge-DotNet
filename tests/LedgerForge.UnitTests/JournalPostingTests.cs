using LedgerForge.Domain;

namespace LedgerForge.UnitTests;

public sealed class JournalPostingTests
{
    private static readonly Guid DebitAccountId = new("00000000-0000-0000-0000-000000000001");
    private static readonly Guid CreditAccountId = new("00000000-0000-0000-0000-000000000002");

    [Theory]
    [InlineData(1L)]
    [InlineData(1234L)]
    [InlineData(long.MaxValue)]
    public void Create_PreservesAccountDirectionsAndAmount(long cents)
    {
        var amount = UsdAmount.FromCents(cents);

        var posting = JournalPosting.Create(DebitAccountId, CreditAccountId, amount);

        Assert.Equal(DebitAccountId, posting.DebitAccountId);
        Assert.Equal(CreditAccountId, posting.CreditAccountId);
        Assert.Equal(cents, posting.Amount.Cents);
    }

    [Fact]
    public void Create_RejectsAnEmptyDebitAccountId()
    {
        var amount = UsdAmount.FromCents(1);

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.Create(Guid.Empty, CreditAccountId, amount));

        Assert.Equal("debitAccountId", exception.ParamName);
    }

    [Fact]
    public void Create_RejectsAnEmptyCreditAccountId()
    {
        var amount = UsdAmount.FromCents(1);

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.Create(DebitAccountId, Guid.Empty, amount));

        Assert.Equal("creditAccountId", exception.ParamName);
    }

    [Fact]
    public void Create_RejectsTheSameAccountOnBothSides()
    {
        var amount = UsdAmount.FromCents(1);

        var exception = Assert.Throws<ArgumentException>(() =>
            JournalPosting.Create(DebitAccountId, DebitAccountId, amount));

        Assert.Equal("creditAccountId", exception.ParamName);
    }

    [Fact]
    public void Create_RejectsANullAmount()
    {
        var exception = Assert.Throws<ArgumentNullException>(() =>
            JournalPosting.Create(DebitAccountId, CreditAccountId, null!));

        Assert.Equal("amount", exception.ParamName);
    }
}
