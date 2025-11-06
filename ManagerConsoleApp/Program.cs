using System;
using ManagerConsoleApp;

class Program
{
    static void Main()
    {
        Manager<Product> manager = new Manager<Product>();

        manager.Add(new Product(1, "m4", 2700));
        manager.Add(new Product(3, "akm", 2300));
        manager.Add(new Product(5, "awp", 4000));

        Console.WriteLine();

        var product = manager.GetById(5);
        Console.WriteLine(product);

        Console.WriteLine();

        manager.Update(new Product(3, "M12", 1234));

        Console.WriteLine();

        foreach(var item in manager.GetAll())
        {
            Console.WriteLine(item);
        }

        Console.WriteLine();

        manager.Remove(1);
        manager.Remove(10);

    }
}