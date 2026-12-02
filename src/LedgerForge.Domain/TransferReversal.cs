namespace LedgerForge.Domain;

/// <summary>
/// Creates linked reversal postings for wallet transfers.
/// </summary>
public static class TransferReversal
{
    /// <summary>
    /// Creates a full reversal when the original recipient can cover the debit
    /// and the original sender can accept the credit.
    /// </summary>
    /// <param name="originalTransferId">The ID of the supplied original transfer.</param>
    /// <param name="originalTransfer">The original wallet transfer posting.</param>
    /// <param name="originalSenderBalance">The current wallet balance of the original sender.</param>
    /// <param name="originalRecipientBalance">The current wallet balance of the original recipient.</param>
    /// <param name="posting">The linked reversal on success, or null if either balance check fails.</param>
    /// <returns>The reversal outcome, checking the original recipient's available funds first.</returns>
    /// <exception cref="ArgumentException">The original ID is empty or the original posting is not a wallet transfer.</exception>
    /// <exception cref="ArgumentNullException">Either balance or <paramref name="originalTransfer"/> is null.</exception>
    public static TransferReversalOutcome CreatePosting(
        Guid originalTransferId,
        JournalPosting originalTransfer,
        WalletBalance originalSenderBalance,
        WalletBalance originalRecipientBalance,
        out JournalPosting? posting)
    {
        ArgumentNullException.ThrowIfNull(originalSenderBalance);
        ArgumentNullException.ThrowIfNull(originalRecipientBalance);

        var reversalPosting = JournalPosting.CreateReversal(originalTransferId, originalTransfer);

        posting = null;
        if (!originalRecipientBalance.TryDebit(reversalPosting.Amount, out _))
        {
            return TransferReversalOutcome.OriginalRecipientInsufficientFunds;
        }

        if (!originalSenderBalance.TryCredit(reversalPosting.Amount, out _))
        {
            return TransferReversalOutcome.OriginalSenderBalanceOverflow;
        }

        posting = reversalPosting;
        return TransferReversalOutcome.Success;
    }
}
