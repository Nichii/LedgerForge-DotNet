namespace LedgerForge.Domain;

/// <summary>
/// The outcome of evaluating a transfer between two wallets.
/// </summary>
public enum WalletTransferOutcome
{
    /// <summary>The posting was created.</summary>
    Success,

    /// <summary>The sender's balance cannot cover the debit.</summary>
    InsufficientFunds,

    /// <summary>The credit would exceed the recipient's balance limit.</summary>
    RecipientBalanceOverflow
}
