using System.Diagnostics.CodeAnalysis;

namespace LedgerForge.Domain;

/// <summary>
/// Creates journal postings for funding wallets with simulated USD.
/// </summary>
public static class SimulatedFunding
{
    /// <summary>
    /// Attempts to create a posting that debits clearing and credits the wallet.
    /// </summary>
    /// <param name="clearingAccountId">The simulated funding clearing account to debit.</param>
    /// <param name="walletAccountId">The wallet account to credit.</param>
    /// <param name="walletBalance">The current balance of the wallet being credited.</param>
    /// <param name="amount">The positive USD amount to fund.</param>
    /// <param name="posting">The funding posting on success, or null if the wallet balance would overflow.</param>
    /// <returns>True when the credit fits within the wallet balance range.</returns>
    /// <exception cref="ArgumentException">An account ID is empty, or both IDs identify the same account.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="walletBalance"/> or <paramref name="amount"/> is null.</exception>
    public static bool TryCreatePosting(
        Guid clearingAccountId,
        Guid walletAccountId,
        WalletBalance walletBalance,
        UsdAmount amount,
        [NotNullWhen(true)] out JournalPosting? posting)
    {
        ArgumentNullException.ThrowIfNull(walletBalance);

        var fundingPosting = JournalPosting.Create(
            JournalPostingKind.SimulatedFunding, clearingAccountId, walletAccountId, amount);

        if (!walletBalance.TryCredit(amount, out _))
        {
            posting = null;
            return false;
        }

        posting = fundingPosting;
        return true;
    }
}
