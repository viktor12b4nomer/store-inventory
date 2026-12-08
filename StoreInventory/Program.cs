using StoreInventory;

var inventory = new Inventory();


inventory.Add(new Product { Name = "Хляб", Category = "Храни", Price = 1.80m, Quantity = 20 });
inventory.Add(new Product { Name = "Мляко", Category = "Храни", Price = 2.40m, Quantity = 12 });
inventory.Add(new Product { Name = "Сирене", Category = "Храни", Price = 12.50m, Quantity = 4 });
inventory.Add(new Product { Name = "Яйца", Category = "Храни", Price = 0.45m, Quantity = 30 });

while (true)
{
    Console.WriteLine("\n=== Склад ===");
    Console.WriteLine("1 Всички продукти");
    Console.WriteLine("2 Добави продукт");
    Console.WriteLine("3 Премахни продукт");
    Console.WriteLine("4 Търси продукт");
    Console.WriteLine("5 Справки");
    Console.WriteLine("6 Сортирай по цена");
    Console.WriteLine("7 Продукти от категория");
    Console.WriteLine("0 Изход");
    Console.Write("Избор: ");

    string? choice = Console.ReadLine();

    if (choice == "0")
    {
        break;
    }
    else if (choice == "1")
    {
        var all = inventory.GetAll();
        foreach (var p in all)
        {
            Console.WriteLine(p);
        }
        Console.WriteLine($"Общо: {inventory.Count} продукта");
    }
    else if (choice == "2")
    {
        Console.Write("Име: ");
        string name = Console.ReadLine() ?? "";
        Console.Write("Категория: ");
        string category = Console.ReadLine() ?? "";
        Console.Write("Цена: ");
        decimal price = decimal.Parse(Console.ReadLine() ?? "0");
        Console.Write("Количество: ");
        int quantity = int.Parse(Console.ReadLine() ?? "0");

        inventory.Add(new Product { Name = name, Category = category, Price = price, Quantity = quantity });
    }
    else if (choice == "3")
    {
        Console.Write("Име: ");
        string name = Console.ReadLine() ?? "";
        Console.WriteLine(inventory.Remove(name) ? "Премахнат." : "Няма такъв продукт.");
    }
    else if (choice == "4")
    {
        Console.Write("Име: ");
        string name = Console.ReadLine() ?? "";
        var found = inventory.Find(name);
        Console.WriteLine(found != null ? found.ToString() : "Няма такъв продукт.");
    }
    else if (choice == "5")
    {
        var all = inventory.GetAll();
        Console.WriteLine($"Обща стойност: {Reports.TotalValue(all):F2} лв.");
        var mostExpensive = Reports.MostExpensive(all);
        Console.WriteLine($"Най-скъп продукт: {(mostExpensive != null ? mostExpensive.ToString() : "Няма")}");
        Console.WriteLine("Под 5 броя:");
        foreach (var p in Reports.LowStock(all, 5))
        {
            Console.WriteLine(p);
        }
    }
    else if (choice == "6")
    {
        foreach (var p in Sorter.SortByPrice(inventory.GetAll()))
        {
            Console.WriteLine(p);
        }
    }
    else if (choice == "7")
    {
        Console.Write("Категория: ");
        string category = Console.ReadLine() ?? "";
        foreach (var p in Reports.ByCategory(inventory.GetAll(), category))
        {
            Console.WriteLine(p);
        }
    }
    else
    {
        Console.WriteLine("Няма такава опция.");
    }
}