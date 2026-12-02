namespace LedgerForge.Domain;

/// <summary>
/// Identifies the operation that produced a journal posting.
/// </summary>
public enum JournalPostingKind
{
    /// <summary>Funding from the simulated clearing account.</summary>
    SimulatedFunding = 1,

    /// <summary>A transfer between two wallets.</summary>
    WalletTransfer = 2,

    /// <summary>A full reversal of an original wallet transfer.</summary>
    TransferReversal = 3
}
