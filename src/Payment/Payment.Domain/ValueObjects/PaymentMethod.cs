namespace Payment.Domain.ValueObjects;

public enum PaymentMethod
{
    Card = 0,
    MobileMoney = 1, // Telebirr / mobile wallet
    Cash = 2,
    BankTransfer = 3
}
