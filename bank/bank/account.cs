using System.Text;

namespace bank
{
    public class account
    {
        private readonly decimal _minimumBalance;
        private static int staccnum = 1000000000;

        private List<transaction> alltransactions = new List<transaction>();

        // Накопитель кэшбэка за текущий месяц
        private decimal _cashbackAccumulator = 0m;

        public string number { get; private set; }
        public string Owner { get; private set; }

        public decimal balance
        {
            get
            {
                decimal balance = 0;
                foreach (var transaction in alltransactions)
                    balance += transaction.Amount;
                return balance;
            }
        }

        public Status ServiceLevel { get; set; } = new RegularLevel();

        public account(string inowner, decimal inbalance, Status serviceLevel)
            : this(inowner, inbalance, 0, serviceLevel) { }

        public account(string inowner, decimal inbalance, decimal minimumBalance, Status serviceLevel)
        {
            Owner = inowner;
            number = staccnum.ToString();
            staccnum++;
            _minimumBalance = minimumBalance;
            ServiceLevel = serviceLevel;

            if (inbalance > 0)
                deposit(inbalance, DateTime.UtcNow, "Initial balance");
        }

        public void deposit(decimal amount, DateTime date, string note)
        {
            if (amount < 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "Сумма не может быть отрицательной");

            var dep = new transaction(amount, date, note);
            alltransactions.Add(dep);

            // Кэшбэк с пополнения — по уровню обслуживания
            if (ServiceLevel.Cashback > 0)
            {
                _cashbackAccumulator += amount * ServiceLevel.Cashback;
            }
        }

        public void Withdraw(decimal amount, DateTime date, string note)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

            // Проверяем, не выйдем ли за минимальный баланс
            transaction? overdraftTransaction = CheckWithdrawalLimit(balance - amount < _minimumBalance);

            transaction? withdrawal = new(-amount, date, note);
            alltransactions.Add(withdrawal);

            // Если CheckWithdrawalLimit вернул доп. операцию (комиссию/процент) — добавляем её
            if (overdraftTransaction != null)
                alltransactions.Add(overdraftTransaction);
        }

        protected virtual transaction? CheckWithdrawalLimit(bool isOverdrawn)
        {
            if (isOverdrawn)
                throw new InvalidOperationException("Not sufficient rubles for this withdrawal");
            return default;
        }

        public string GetAccountHistory()
        {
            var report = new StringBuilder();
            decimal balance = 0;
            report.AppendLine("Data\t\tAmount\tBalance\tNote");
            foreach (var item in alltransactions)
            {
                balance += item.Amount;
                report.AppendLine($"{item.date.ToShortDateString()}\t{item.Amount}\t{balance}\t{item.note}");
            }
            return report.ToString();
        }

        /// <summary>
        /// Ежемесячное обслуживание: комиссия, проценты, кэшбэк.
        /// </summary>
        public virtual void PerformMonthAndTransactions()
        {
            // 1. Ежемесячная комиссия
            if (ServiceLevel.MonthlyFee > 0)
                Withdraw(ServiceLevel.MonthlyFee, DateTime.UtcNow, "Monthly fee");

            // 2. Проценты на остаток
            decimal interest = ServiceLevel.Computeinterest(balance);
            if (interest > 0)
                deposit(interest, DateTime.UtcNow, "Monthly interest");

            // 3. Выплата накопленного кэшбэка
            if (_cashbackAccumulator > 0)
            {
                deposit(_cashbackAccumulator, DateTime.UtcNow, "Cashback");
                _cashbackAccumulator = 0m;
            }
        }

        public override string ToString() =>
            $"Type: {GetType().Name}\tOwner: {Owner}\t Account Number: {number}\t Balance: {balance}\t Level: {ServiceLevel}";


    }
}