
using System.Collections.Generic;

public class BankTransaction
{
    public decimal Amount { get; }
    public DateTime Date { get; }

    public BankTransaction(decimal amount, DateTime date)
    {
        Amount = amount;
        Date = date;
    }
}

public class BankAccount
{
    private List<BankTransaction> transactions = new List<BankTransaction>();

    public string AccountNumber { get; }
    public string AccountType { get; }
    public string Holder { get; set; }

    public BankAccount(string accountNumber, string accountType, string holder)
    {
        AccountNumber = accountNumber;
        AccountType = accountType;
        Holder = holder;
    }

    public void AddTransaction(BankTransaction transaction)
    {
        transactions.Add(transaction);
    }
    public BankTransaction this[int index]
    {
        get { return transactions[index]; }
    }

    public int TransactionCount => transactions.Count;
}

class Program
{
    static void Main()
    {
        var account = new BankAccount("12345", "Сберегательный", "Иванов И.И.");
        account.AddTransaction(new BankTransaction(1000, DateTime.Now));
        account.AddTransaction(new BankTransaction(-500, DateTime.Now));

        for (int i = 0; i < account.TransactionCount; i++)
            Console.WriteLine($"Транзакция {i}: {account[i].Amount}, {account[i].Date}");
    }
}
using System.Collections.Generic;

public class BankTransaction
{
    public decimal Amount { get; }
    public DateTime Date { get; }

    public BankTransaction(decimal amount, DateTime date)
    {
        Amount = amount;
        Date = date;
    }
}

public class BankAccount
{
    private List<BankTransaction> transactions = new List<BankTransaction>();

    public string AccountNumber { get; }
    public string AccountType { get; }
    public string Holder { get; set; }

    public BankAccount(string accountNumber, string accountType, string holder)
    {
        AccountNumber = accountNumber;
        AccountType = accountType;
        Holder = holder;
    }

    public void AddTransaction(BankTransaction transaction)
    {
        transactions.Add(transaction);
    }
    public BankTransaction this[int index]
    {
        get { return transactions[index]; }
    }

    public int TransactionCount => transactions.Count;
}

class Program
{
    static void Main()
    {
        var account = new BankAccount("12345", "Сберегательный", "Иванов И.И.");
        account.AddTransaction(new BankTransaction(1000, DateTime.Now));
        account.AddTransaction(new BankTransaction(-500, DateTime.Now));

        for (int i = 0; i < account.TransactionCount; i++)
            Console.WriteLine($"Транзакция {i}: {account[i].Amount}, {account[i].Date}");
    }
}
using System.Collections.Generic;

public class BankTransaction
{
    public decimal Amount { get; }
    public DateTime Date { get; }

    public BankTransaction(decimal amount, DateTime date)
    {
        Amount = amount;
        Date = date;
    }
}

public class BankAccount
{
    private List<BankTransaction> transactions = new List<BankTransaction>();

    public string AccountNumber { get; }
    public string AccountType { get; }
    public string Holder { get; set; }

    public BankAccount(string accountNumber, string accountType, string holder)
    {
        AccountNumber = accountNumber;
        AccountType = accountType;
        Holder = holder;
    }

    public void AddTransaction(BankTransaction transaction)
    {
        transactions.Add(transaction);
    }
    public BankTransaction this[int index]
    {
        get { return transactions[index]; }
    }

    public int TransactionCount => transactions.Count;
}

class Program
{
    static void Main()
    {
        var account = new BankAccount("12345", "Сберегательный", "Иванов И.И.");
        account.AddTransaction(new BankTransaction(1000, DateTime.Now));
        account.AddTransaction(new BankTransaction(-500, DateTime.Now));

        for (int i = 0; i < account.TransactionCount; i++)
            Console.WriteLine($"Транзакция {i}: {account[i].Amount}, {account[i].Date}");
    }
}
