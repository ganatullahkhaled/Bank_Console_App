using Bank_Console_App.Enums;

namespace Bank_Console_App.Models
{
    public class Account
    {
        const decimal MinBalance = 0;
        static int nextId;

        private readonly List<Transaction> transactions = new List<Transaction>();

        public int Id { get; }
        public string OwnerName { get; private set; }
        public decimal Balance { get; private set; }
        public int TransactionCount => transactions.Count;
        public event Action<Account, decimal> BalanceChanged;
        public event Action<Account> LowBalance;
        public delegate bool TransactionFilter(Transaction t);

        public Account(string name)
        {
            Id = ++nextId;
            OwnerName = name;
        }

        public Account(string name, decimal balance) : this(name)
        {
            Balance = balance;
        }

        public class Transaction
        {
            public TransactionType Type { get; set; }
            public decimal Amount { get; set; }
            public DateTime Date { get; set; }
        }

        // Indexer: account[0] returns the first transaction
        public Transaction this[int index]
        {
            get { return transactions[index]; }
        }

        private void AddTransaction(TransactionType type, decimal amount)
        {
            transactions.Add(new Transaction
            {
                Type = type,
                Amount = amount,
                Date = DateTime.UtcNow
            });
        }

        // Internal workers: they take the transaction type
        private void ApplyDeposit(decimal amount, TransactionType type)
        {
            Balance += amount;
            AddTransaction(type, amount);
            BalanceChanged?.Invoke(this, +amount);
        }

        private bool ApplyWithdraw(decimal amount, TransactionType type)
        {
            if (amount <= 0 || Balance - amount < MinBalance)
                return false;

            Balance -= amount;
            AddTransaction(type, amount);
            BalanceChanged?.Invoke(this, -amount );
            if (Balance < 100)
            {
                LowBalance?.Invoke(this);
            }
            return true;
        }

        // Public API
        public void Deposit(decimal amount)
        {
            if (amount > 0)
                ApplyDeposit(amount, TransactionType.Deposit);
        }

        public bool Withdraw(decimal amount)
        {
            return ApplyWithdraw(amount, TransactionType.Withdraw);
        }

        public bool TryGetBalance(out decimal balance)
        {
            balance = Balance;
            return balance > 0;
        }

        public bool Transfer(Account to, decimal amount)
        {
            if (to == null)
                return false;

            if (!ApplyWithdraw(amount, TransactionType.Transfer))
                return false;

            to.ApplyDeposit(amount, TransactionType.Transfer);
            return true;
        }

        public List<Transaction> GetTransactions(TransactionFilter filter)
        {
            var result = new List<Transaction>();
            foreach (Transaction t in transactions )
            {
                if (filter(t))
                {
                    result.Add(t);
                }
            }
            return result;
        }
    }
}