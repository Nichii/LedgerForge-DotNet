namespace LedgerForge.Domain;

/// <summary>
/// A balanced posting with one debit and one credit for the same USD amount.
/// </summary>
public sealed class JournalPosting
{
    private JournalPosting(Guid debitAccountId, Guid creditAccountId, UsdAmount amount)
    {
        DebitAccountId = debitAccountId;
        CreditAccountId = creditAccountId;
        Amount = amount;
    }

    /// <summary>
    /// Gets the account to debit.
    /// </summary>
    public Guid DebitAccountId { get; }

    /// <summary>
    /// Gets the account to credit.
    /// </summary>
    public Guid CreditAccountId { get; }

    /// <summary>
    /// Gets the positive USD amount shared by both sides of the posting.
    /// </summary>
    public UsdAmount Amount { get; }

    /// <summary>
    /// Creates a balanced posting between two distinct accounts.
    /// </summary>
    /// <param name="debitAccountId">The account to debit.</param>
    /// <param name="creditAccountId">The account to credit.</param>
    /// <param name="amount">The amount to post on both sides.</param>
    /// <returns>The balanced posting.</returns>
    /// <exception cref="ArgumentException">An account ID is empty, or both IDs identify the same account.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="amount"/> is null.</exception>
    public static JournalPosting Create(Guid debitAccountId, Guid creditAccountId, UsdAmount amount)
    {
        if (debitAccountId == Guid.Empty)
        {
            throw new ArgumentException("The debit account ID must not be empty.", nameof(debitAccountId));
        }

        if (creditAccountId == Guid.Empty)
        {
            throw new ArgumentException("The credit account ID must not be empty.", nameof(creditAccountId));
        }

        if (debitAccountId == creditAccountId)
        {
            throw new ArgumentException("The credit account must differ from the debit account.", nameof(creditAccountId));
        }

        ArgumentNullException.ThrowIfNull(amount);

        return new JournalPosting(debitAccountId, creditAccountId, amount);
    }
}
