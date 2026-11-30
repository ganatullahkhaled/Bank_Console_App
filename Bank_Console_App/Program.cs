using Bank_Console_App.Models;
using Bank_Console_App.Services;

namespace Bank_Console_App
{
    class Program
    {
        static readonly Bank bank = new Bank();
        static readonly ConsoleLogger logger = new ConsoleLogger();
        static readonly AlertService alerts = new AlertService();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                ShowMenu();
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": CreateAccount(); break;
                    case "2": Deposit(); break;
                    case "3": Withdraw(); break;
                    case "4": Transfer(); break;
                    case "5": ShowTransactions(); break;
                    case "6":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice, enter a number from 1 to 6.");
                        break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("===== Bank Menu =====");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Transfer");
            Console.WriteLine("5. Show Transactions");
            Console.WriteLine("6. Exit");
            Console.Write("Choose: ");
        }

        // ---------- Input helpers (casting with TryParse) ----------

        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int value))
                    return value;
                Console.WriteLine("Invalid number, try again.");
            }
        }

        static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (decimal.TryParse(Console.ReadLine(), out decimal value))
                    return value;
                Console.WriteLine("Invalid amount, try again.");
            }
        }

        static Account? ReadAccount(string message)
        {
            int id = ReadInt(message);
            Account? account = bank.FindAccount(id);
            if (account == null)
                Console.WriteLine("Account not found.");
            return account;
        }

        // ---------- Menu actions ----------

        static void CreateAccount()
        {
            Console.Write("Owner name: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name cannot be empty.");
                return;
            }

            decimal initial = ReadDecimal("Initial balance: ");
            if (initial < 0)
            {
                Console.WriteLine("Initial balance cannot be negative.");
                return;
            }

            var account = new Account(name, initial);

            // Subscribe to the events
            account.BalanceChanged += logger.OnBalanceChanged;
            account.LowBalance += alerts.OnLowBalance;

            if (bank.AddAccount(account))
                Console.WriteLine($"Account created. Id = {account.Id}");
            else
                Console.WriteLine("Bank is full (max 10 accounts).");
        }

        static void Deposit()
        {
            Account? account = ReadAccount("Account Id: ");
            if (account == null) return;

            decimal amount = ReadDecimal("Amount: ");
            if (amount <= 0)
            {
                Console.WriteLine("Amount must be greater than zero.");
                return;
            }
            account.Deposit(amount);
        }

        static void Withdraw()
        {
            Account? account = ReadAccount("Account Id: ");
            if (account == null) return;

            decimal amount = ReadDecimal("Amount: ");
            if (!account.Withdraw(amount))
                Console.WriteLine("Withdraw failed (invalid amount or insufficient balance).");
        }

        static void Transfer()
        {
            Account? from = ReadAccount("From account Id: ");
            if (from == null) return;

            Account? to = ReadAccount("To account Id: ");
            if (to == null) return;

            if (from == to)
            {
                Console.WriteLine("Cannot transfer to the same account.");
                return;
            }

            decimal amount = ReadDecimal("Amount: ");
            if (from.Transfer(to, amount))
                Console.WriteLine("Transfer done.");
            else
                Console.WriteLine("Transfer failed (invalid amount or insufficient balance).");
        }

        static void ShowTransactions()
        {
            Account? account = ReadAccount("Account Id: ");
            if (account == null) return;

            Console.WriteLine($"Owner: {account.OwnerName} | Balance: {account.Balance}");

            if (account.TransactionCount == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            for (int i = 0; i < account.TransactionCount; i++)
            {
                var t = account[i];
                Console.WriteLine($"{i + 1}. {t.Type,-9} {t.Amount,10}  {t.Date.ToLocalTime():yyyy-MM-dd HH:mm}");
            }

            // Delegate filter example: only big transactions
            var big = account.GetTransactions(t => t.Amount > 500);
            Console.WriteLine($"Transactions over 500: {big.Count}");
        }
    }
}
