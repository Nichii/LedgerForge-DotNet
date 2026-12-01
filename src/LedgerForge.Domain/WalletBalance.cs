using System.Diagnostics.CodeAnalysis;

namespace LedgerForge.Domain;

/// <summary>
/// A USD wallet balance from zero through <see cref="Int64.MaxValue"/> cents.
/// </summary>
public sealed record WalletBalance
{
    private WalletBalance(long cents)
    {
        Cents = cents;
    }

    /// <summary>
    /// Gets the balance in whole USD cents.
    /// </summary>
    public long Cents { get; }

    /// <summary>
    /// Creates a balance from a non-negative number of USD cents.
    /// </summary>
    /// <param name="cents">The balance in whole USD cents.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="cents"/> is negative.</exception>
    public static WalletBalance FromCents(long cents)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(cents);

        return new WalletBalance(cents);
    }

    /// <summary>
    /// Attempts to increase the balance by the given amount.
    /// </summary>
    /// <param name="amount">The positive amount to credit.</param>
    /// <param name="updatedBalance">The new balance on success, or null if the credit would overflow.</param>
    /// <returns>True when the credit fits within the balance range.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="amount"/> is null.</exception>
    public bool TryCredit(UsdAmount amount, [NotNullWhen(true)] out WalletBalance? updatedBalance)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Cents > long.MaxValue - Cents)
        {
            updatedBalance = null;
            return false;
        }

        updatedBalance = new WalletBalance(Cents + amount.Cents);
        return true;
    }

    /// <summary>
    /// Attempts to decrease the balance by the given amount.
    /// </summary>
    /// <param name="amount">The positive amount to debit.</param>
    /// <param name="updatedBalance">The new balance on success, or null if funds are insufficient.</param>
    /// <returns>True when the balance covers the debit.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="amount"/> is null.</exception>
    public bool TryDebit(UsdAmount amount, [NotNullWhen(true)] out WalletBalance? updatedBalance)
    {
        ArgumentNullException.ThrowIfNull(amount);

        if (amount.Cents > Cents)
        {
            updatedBalance = null;
            return false;
        }

        updatedBalance = new WalletBalance(Cents - amount.Cents);
        return true;
    }
}
