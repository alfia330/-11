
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
}

class Program
{
    static void Main()
    {
        var account = new BankAccount("12345", "Сберегательный", "Иванов И.И.");
        account.AddTransaction(new BankTransaction(1000, DateTime.Now));
        Console.WriteLine($"{account.AccountNumber}, {account.AccountType}, {account.Holder}");
    }
}
