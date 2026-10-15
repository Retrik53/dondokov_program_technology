namespace bank
{
    /// <summary>
    /// Подарочная карта: пополняется раз в месяц на фиксированную сумму.
    /// </summary>
    public class GiftCardAccount : account
    {
        private readonly decimal _monthlyDeposit = 0m;

        public GiftCardAccount(string owner, decimal initialBalance, decimal monthlyDeposit, Status serviceLevel)
            : base(owner, initialBalance, serviceLevel)
        {
            _monthlyDeposit = monthlyDeposit;
        }

        public GiftCardAccount(string owner, decimal initialBalance, decimal monthlyDeposit)
            : this(owner, initialBalance, monthlyDeposit, new RegularLevel())
        {
        }

        public override void PerformMonthAndTransactions()
        {
            base.PerformMonthAndTransactions();

            if (_monthlyDeposit != 0)
                deposit(_monthlyDeposit, DateTime.UtcNow, "Monthly gift card deposit");
        }
    }
}