namespace LedgerForge.Domain;

/// <summary>
/// The outcome of evaluating a full wallet transfer reversal.
/// </summary>
public enum TransferReversalOutcome
{
    /// <summary>The reversal posting was created.</summary>
    Success,

    /// <summary>The original recipient's balance cannot cover the reversal debit.</summary>
    OriginalRecipientInsufficientFunds,

    /// <summary>The reversal credit would exceed the original sender's balance limit.</summary>
    OriginalSenderBalanceOverflow
}
