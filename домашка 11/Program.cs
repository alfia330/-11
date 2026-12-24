using System;

// Это класс из ДЗ 13.1 — его не хватало!
public class Building
{
    public string Name { get; set; }
    public int Floors { get; set; }
    public double Height { get; set; }

    public Building(string name, int floors, double height)
    {
        Name = name;
        Floors = floors;
        Height = height;
    }
}

public class Buildings
{
    private Building[] buildings = new Building[10];

    public Building this[int index]
    {
        get { return buildings[index]; }
        set { buildings[index] = value; }
    }
}

class Program
{
    static void Main()
    {
        var city = new Buildings();
        city[0] = new Building("Дом 1", 9, 27.5);
        city[1] = new Building("Дом 2", 5, 15.0);
        city[2] = new Building("Дом 3", 12, 36.0);

        for (int i = 0; i < 3; i++)
            Console.WriteLine($"[{i}] {city[i].Name}, этажей: {city[i].Floors}, высота: {city[i].Height}");
    }
}
