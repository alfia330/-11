using System;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public class DeveloperInfoAttribute : Attribute
{
    public string Developer { get; }
    public string Date { get; }

    public DeveloperInfoAttribute(string developer, string date = null)
    {
        Developer = developer;
        Date = date;
    }
}

public class Rational
{
    public int Numerator { get; set; }
    public int Denominator { get; set; }

    public Rational(int numerator, int denominator)
    {
        Numerator = numerator;
        Denominator = denominator;
    }
}

[DeveloperInfo("Иванов И.И.", "01.01.2024")]
[DeveloperInfo("Петров П.П.", "15.03.2024")]
class Program
{
    static void Main()
    {
        var r = new Rational(3, 4);
        Console.WriteLine($"{r.Numerator}/{r.Denominator}");

        var attrs = typeof(Program).GetCustomAttributes(typeof(DeveloperInfoAttribute), false);
        foreach (DeveloperInfoAttribute attr in attrs)
            Console.WriteLine($"Разработчик: {attr.Developer}, дата: {attr.Date}");
    }
}
