namespace LedgerForge.Domain;

/// <summary>
/// A balanced posting with one debit and one credit for the same USD amount.
/// </summary>
public sealed class JournalPosting
{
    private JournalPosting(
        JournalPostingKind kind,
        Guid debitAccountId,
        Guid creditAccountId,
        UsdAmount amount,
        Guid? originalTransferId)
    {
        Kind = kind;
        DebitAccountId = debitAccountId;
        CreditAccountId = creditAccountId;
        Amount = amount;
        OriginalTransferId = originalTransferId;
    }

    /// <summary>
    /// Gets the operation that produced the posting.
    /// </summary>
    public JournalPostingKind Kind { get; }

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
    /// Gets the original transfer ID for a reversal, or null for other posting kinds.
    /// </summary>
    public Guid? OriginalTransferId { get; }

    /// <summary>
    /// Creates a balanced funding or wallet transfer posting between two distinct accounts.
    /// </summary>
    /// <param name="kind">The operation that produced the posting.</param>
    /// <param name="debitAccountId">The account to debit.</param>
    /// <param name="creditAccountId">The account to credit.</param>
    /// <param name="amount">The amount to post on both sides.</param>
    /// <returns>The balanced posting.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="kind"/> is undefined.</exception>
    /// <exception cref="ArgumentException">
    /// The kind is a reversal, an account ID is empty, or both IDs identify the same account.
    /// </exception>
    /// <exception cref="ArgumentNullException"><paramref name="amount"/> is null.</exception>
    public static JournalPosting Create(
        JournalPostingKind kind,
        Guid debitAccountId,
        Guid creditAccountId,
        UsdAmount amount)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "The posting kind must be defined.");
        }

        if (kind == JournalPostingKind.TransferReversal)
        {
            throw new ArgumentException("Use CreateReversal to link a reversal to its original transfer.", nameof(kind));
        }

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

        return new JournalPosting(kind, debitAccountId, creditAccountId, amount, originalTransferId: null);
    }

    /// <summary>
    /// Creates a full reversal by swapping the original transfer's accounts and keeping its amount.
    /// </summary>
    /// <param name="originalTransferId">The ID of the supplied original transfer.</param>
    /// <param name="originalTransfer">The original wallet transfer posting.</param>
    /// <returns>The reversal posting linked to the original transfer.</returns>
    /// <exception cref="ArgumentException">The original ID is empty or the posting is not a wallet transfer.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="originalTransfer"/> is null.</exception>
    public static JournalPosting CreateReversal(Guid originalTransferId, JournalPosting originalTransfer)
    {
        if (originalTransferId == Guid.Empty)
        {
            throw new ArgumentException("The original transfer ID must not be empty.", nameof(originalTransferId));
        }

        ArgumentNullException.ThrowIfNull(originalTransfer);

        if (originalTransfer.Kind != JournalPostingKind.WalletTransfer)
        {
            throw new ArgumentException("Only wallet transfers can be reversed.", nameof(originalTransfer));
        }

        return new JournalPosting(
            JournalPostingKind.TransferReversal,
            originalTransfer.CreditAccountId,
            originalTransfer.DebitAccountId,
            originalTransfer.Amount,
            originalTransferId);
    }
}
