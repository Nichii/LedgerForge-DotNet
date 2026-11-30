namespace LedgerForge.Domain;

/// <summary>
/// A positive amount in whole USD cents.
/// </summary>
public sealed record UsdAmount
{
    private UsdAmount(long cents)
    {
        Cents = cents;
    }

    /// <summary>
    /// Gets the exact amount in USD cents.
    /// </summary>
    public long Cents { get; }

    /// <summary>
    /// Creates an amount from a positive number of USD cents.
    /// </summary>
    /// <param name="cents">The amount in whole USD cents.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="cents"/> is zero or negative.</exception>
    public static UsdAmount FromCents(long cents)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cents);

        return new UsdAmount(cents);
    }
}
