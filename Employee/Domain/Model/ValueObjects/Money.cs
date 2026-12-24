namespace HRApp.Employee.Domain.Model.ValueObjects
{
    public enum CurrencyType
    {
        CAD,
        CNY,
        EUR,
        JPY,
        USD,
    }; 

    public record Money
    {
        public decimal Amount { get; init; }
        public CurrencyType Currency { get; init; }

        public Money(decimal amount)
        {
            this.Amount = amount;
            this.Currency = CurrencyType.CAD;
        }

        public Money(decimal amount, CurrencyType currency)
        {
            this.Amount = amount;
            this.Currency = currency;
        }
    }
}
