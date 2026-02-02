namespace Remotra.Core.ValueObjects;

public sealed class BankAccount : IEquatable<BankAccount>
{
    public string BankName { get; private set; } = string.Empty;
    public string BankCode { get; private set; } = string.Empty;
    public string AccountNumber { get; private set; } = string.Empty;
    public string AccountHolderName { get; private set; } = string.Empty;

    private BankAccount() { }

    private BankAccount(string bankName, string bankCode, string accountNumber, string accountHolderName)
    {
        if (string.IsNullOrWhiteSpace(bankName))
            throw new ArgumentException("Bank name is required", nameof(bankName));
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number is required", nameof(accountNumber));
        if (string.IsNullOrWhiteSpace(accountHolderName))
            throw new ArgumentException("Account holder name is required", nameof(accountHolderName));

        BankName = bankName;
        BankCode = bankCode;
        AccountNumber = accountNumber;
        AccountHolderName = accountHolderName;
    }

    public static BankAccount Create(string bankName, string bankCode, string accountNumber, string accountHolderName)
    {
        return new BankAccount(bankName, bankCode, accountNumber, accountHolderName);
    }

    public string GetMaskedAccountNumber()
    {
        if (AccountNumber.Length <= 4)
            return AccountNumber;

        return new string('*', AccountNumber.Length - 4) + AccountNumber[^4..];
    }

    public bool Equals(BankAccount? other)
    {
        if (other is null) return false;
        return BankCode == other.BankCode && AccountNumber == other.AccountNumber;
    }

    public override bool Equals(object? obj) => Equals(obj as BankAccount);

    public override int GetHashCode() => HashCode.Combine(BankCode, AccountNumber);

    public override string ToString() => $"{BankName} - {GetMaskedAccountNumber()} ({AccountHolderName})";
}
