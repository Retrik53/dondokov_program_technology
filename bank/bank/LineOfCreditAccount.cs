namespace bank
{
    public class LineOfCreditAccount : account
    {
        public LineOfCreditAccount(string name, decimal initialBalance, decimal creditlimit, Status serviceLevel)
            : base(name, initialBalance, -creditlimit, serviceLevel)
        {
        }

        public LineOfCreditAccount(string name, decimal initialBalance, decimal creditlimit)
            : this(name, initialBalance, creditlimit, new RegularLevel())
        {
        }

        public override void PerformMonthAndTransactions()
        {
            base.PerformMonthAndTransactions();

            if (balance < 0)
                Withdraw(-balance * 0.07m, DateTime.UtcNow, "Loan interest");
        }
    }
}