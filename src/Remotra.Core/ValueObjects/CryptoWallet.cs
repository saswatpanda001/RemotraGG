using System.Text.RegularExpressions;

namespace Remotra.Core.ValueObjects;

public sealed partial class CryptoWallet : IEquatable<CryptoWallet>
{
    public string Network { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;

    private CryptoWallet() { }

    private CryptoWallet(string network, string address)
    {
        if (string.IsNullOrWhiteSpace(network))
            throw new ArgumentException("Network is required", nameof(network));
        if (string.IsNullOrWhiteSpace(address))
            throw new ArgumentException("Address is required", nameof(address));

        Network = network.ToUpperInvariant();
        Address = address;
    }

    public static CryptoWallet CreateTRC20(string address)
    {
        if (!IsValidTRC20Address(address))
            throw new ArgumentException("Invalid TRC20 address format", nameof(address));

        return new CryptoWallet("TRC20", address);
    }

    public static bool IsValidTRC20Address(string address)
    {
        if (string.IsNullOrWhiteSpace(address))
            return false;

        return TRC20Regex().IsMatch(address);
    }

    public string GetMaskedAddress()
    {
        if (Address.Length <= 10)
            return Address;

        return $"{Address[..6]}...{Address[^4..]}";
    }

    public bool Equals(CryptoWallet? other)
    {
        if (other is null) return false;
        return Network == other.Network && Address == other.Address;
    }

    public override bool Equals(object? obj) => Equals(obj as CryptoWallet);

    public override int GetHashCode() => HashCode.Combine(Network, Address);

    public override string ToString() => $"{Network}: {GetMaskedAddress()}";

    [GeneratedRegex(@"^T[1-9A-HJ-NP-Za-km-z]{33}$")]
    private static partial Regex TRC20Regex();
}
