using System;

public class Building
{
    public string Name { get; set; }
    public int Floors { get; set; }
    public double Height { get; set; }

    public Building() { }

    public Building(string name, int floors, double height)
    {
        Name = name;
        Floors = floors;
        Height = height;
    }
}

class Program
{
    static void Main()
    {
        var b = new Building("Дом 1", 9, 27.5);
        Console.WriteLine($"Здание: {b.Name}, этажей: {b.Floors}, высота: {b.Height} м");
    }
}