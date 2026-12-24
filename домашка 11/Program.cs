#define DEBUG_ACCOUNT
using System;
using System.Collections.Generic;
using System.Diagnostics;

// Класс транзакции (нужен для работы List)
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

    // Метод из 14.1 с условным атрибутом
    [Conditional("DEBUG_ACCOUNT")]
    public void DumpToScreen()
    {
        Console.WriteLine($"Счет: {AccountNumber}, тип: {AccountType}, владелец: {Holder}");
        Console.WriteLine($"Транзакций: {transactions.Count}");
    }
}

class Program
{
    static void Main()
    {
        var account = new BankAccount("12345", "Сберегательный", "Иванов И.И.");
        account.AddTransaction(new BankTransaction(1000, DateTime.Now));

        // Вызовется только если есть #define DEBUG_ACCOUNT
        account.DumpToScreen();
    }
}
