namespace bank
{
    /// <summary>
    /// Счёт с начислением процентов на остаток.
    /// </summary>
    public class InterestEarningAccount : account
    {
        public InterestEarningAccount(string owner, decimal initialBalance, Status serviceLevel)
            : base(owner, initialBalance, serviceLevel)
        {
        }

        public InterestEarningAccount(string owner, decimal initialBalance)
            : this(owner, initialBalance, new RegularLevel())
        {
        }

        public override void PerformMonthAndTransactions()
        {
            base.PerformMonthAndTransactions();

            if (balance > 500m)
                deposit(balance * 0.05m, DateTime.UtcNow, "Monthly interest");
        }
    }
}