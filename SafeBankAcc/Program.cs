
class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message)
        : base(message)
    {
    }
}

class Transaction
{
    public string Type { get; }
    public decimal Amount { get; }
    public DateTime Date { get; }

    public Transaction(string type, decimal amount)
    {
        Type = type;
        Amount = amount;
        Date = DateTime.Now;
    }
}

class Account
{
    public string Owner { get; }
    public decimal Balance { get; private set; }
    public DateTime OpenedOn { get; }

    private List<Transaction> transactions = new List<Transaction>();

    public Account(string owner)
    {
        Owner = owner;
        Balance = 0;
        OpenedOn = DateTime.Now;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        Balance += amount;
        transactions.Add(new Transaction("Deposit", amount));
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }

        if (amount > Balance)
        {
            throw new InsufficientBalanceException("Insufficient balance.");
        }

        Balance -= amount;
        transactions.Add(new Transaction("Withdraw", amount));
    }

    public void Statement()
    {
        Console.WriteLine("\n--- Account Statement ---");
        Console.WriteLine($"Owner: {Owner}");
        Console.WriteLine($"Balance: {Balance} TL");
        Console.WriteLine($"Opened On: {OpenedOn:dd.MM.yyyy HH:mm}");

        TimeSpan time = DateTime.Now - OpenedOn;

        Console.WriteLine($"Account age: {time.Days} days");

        Console.WriteLine("\nTransaction History:");

        foreach (Transaction t in transactions)
        {
            Console.WriteLine($"{t.Date:dd.MM.yyyy HH:mm} - {t.Type}: {t.Amount} TL");
        }
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Enter your name: ");
        string owner = Console.ReadLine() ?? "";

        Account account = new Account(owner);

        while (true)
        {
            Console.WriteLine("\n--- Bank Menu ---");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Statement");
            Console.WriteLine("0. Exit");

            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine() ?? "0";

            if (choice == "0")
            {
                Console.WriteLine("Goodbye!");
                break;
            }
            else if (choice == "3")
            {
                account.Statement();
            }
            else if (choice == "1" || choice == "2")
            {
                try
                {
                    Console.Write("Enter amount: ");

                    if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                    {
                        throw new FormatException("Invalid amount.");
                    }

                    if (choice == "1")
                    {
                        account.Deposit(amount);
                        Console.WriteLine("Deposit successful.");
                    }
                    else
                    {
                        account.Withdraw(amount);
                        Console.WriteLine("Withdrawal successful.");
                    }
                }
                catch (ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Amount must be greater than zero.");
                }
                catch (InsufficientBalanceException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (FormatException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Amount is too large.");
                }
                finally
                {
                    Console.WriteLine("Transaction finished");
                }
            }
            else
            {
                Console.WriteLine("Invalid choice.");
            }
        }
    }
}

