namespace LedgerForge.Domain;

/// <summary>
/// Creates journal postings for transfers between USD wallets.
/// </summary>
public static class WalletTransfer
{
    /// <summary>
    /// Creates a posting if the sender can cover the debit and the recipient can accept the credit.
    /// </summary>
    /// <param name="senderAccountId">The wallet account to debit.</param>
    /// <param name="recipientAccountId">The wallet account to credit.</param>
    /// <param name="senderBalance">The sender wallet's current balance.</param>
    /// <param name="recipientBalance">The recipient wallet's current balance.</param>
    /// <param name="amount">The positive USD amount to transfer.</param>
    /// <param name="posting">The transfer posting on success, or null if either balance check fails.</param>
    /// <returns>The outcome of the transfer, checking the sender's available funds first.</returns>
    /// <exception cref="ArgumentException">An account ID is empty, or both IDs identify the same account.</exception>
    /// <exception cref="ArgumentNullException">Either balance or <paramref name="amount"/> is null.</exception>
    public static WalletTransferOutcome CreatePosting(
        Guid senderAccountId,
        Guid recipientAccountId,
        WalletBalance senderBalance,
        WalletBalance recipientBalance,
        UsdAmount amount,
        out JournalPosting? posting)
    {
        ArgumentNullException.ThrowIfNull(senderBalance);
        ArgumentNullException.ThrowIfNull(recipientBalance);

        var transferPosting = JournalPosting.Create(
            JournalPostingKind.WalletTransfer, senderAccountId, recipientAccountId, amount);

        posting = null;
        if (!senderBalance.TryDebit(amount, out _))
        {
            return WalletTransferOutcome.InsufficientFunds;
        }

        if (!recipientBalance.TryCredit(amount, out _))
        {
            return WalletTransferOutcome.RecipientBalanceOverflow;
        }

        posting = transferPosting;
        return WalletTransferOutcome.Success;
    }
}
