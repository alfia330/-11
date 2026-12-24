using System;
using System.Reflection;

[AttributeUsage(AttributeTargets.Class)]
public class DeveloperInfoAttribute : Attribute
{
    public string Developer { get; }
    public string Organization { get; }

    public DeveloperInfoAttribute(string developer, string organization)
    {
        Developer = developer;
        Organization = organization;
    }
}

[DeveloperInfo("Иванов И.И.", "ООО СтройДом")]
public class Building
{
    public string Name { get; set; }
    public int Floors { get; set; }
    public double Height { get; set; }
}

class Program
{
    static void Main()
    {
        var b = new Building { Name = "Дом 1", Floors = 9, Height = 27.5 };
        Console.WriteLine($"{b.Name}, этажей: {b.Floors}, высота: {b.Height} м");

        var attr = typeof(Building).GetCustomAttribute<DeveloperInfoAttribute>();
        if (attr != null)
            Console.WriteLine($"Разработчик: {attr.Developer}, организация: {attr.Organization}");
    }
}
