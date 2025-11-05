using System;

class Program
{
    static void Main()
    {
        double cost = 10; 
        double t; 
        double dt; 
        string day; 

        Console.Write("Введите время начала разговора (0-24): ");
        t = double.Parse(Console.ReadLine());

        Console.Write("Введите длительность разговора (в минутах): ");
        dt = double.Parse(Console.ReadLine());

        Console.Write("Введите день недели (mon, tue, wed, thu, fri, sat, sun): ");
        day = Console.ReadLine();

        double discount = 0;

        if (t >= 22 || t < 8)
        {
            discount += 0.10;
        }

        if (day == "sat" || day == "sun")
        {
            discount += 0.05;
        }

        double total = cost * dt * (1 - discount);

        Console.WriteLine("Стоимость разговора = " + total + " руб.");
    }
}

