using System;
using System.Collections.Generic;
using System.Linq;

public class ProductDatabase
{
   private List<Pradact> products = new List<Pradact>();
   public void AddProduct(Pradact product)
    {
        products.Add(product);
        Console.WriteLine($"{product.Name} bazaya elave edildi.");
    }
    public void RemoveProduct(string productName)
    {
        var item = products.FirstOrDefault(p => p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));
        if (item != null)
        {
            products.Remove(item);
            Console.WriteLine($"{productName} silindi.");
        }
        else Console.WriteLine("Mehsul tapilmadi.");
    }
    public void UpdateProductCount(string productName, int newCount)
    {
        var item = products.FirstOrDefault(p => p.Name.Equals(productName, StringComparison.OrdinalIgnoreCase));
        if (item != null)
        {
            item.Count = newCount;
            Console.WriteLine($"{productName} say yenilendi.");
        }
    }
    public void Search(string query)
    {
        Console.WriteLine($"\n--- '{query}' ucun axtaris neticeleri ---");
        var results = products.Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        if (results.Any())
            results.ForEach(p => Console.WriteLine(p.GetData()));
        else
            Console.WriteLine("Uygun mehsul tapilmadi.");
    }
    public void PrintAll()
    {
        Console.WriteLine("\n--- Butun mehsullarin siyahisi ---");
        if (products.Count == 0) Console.WriteLine("Siyahı bosdur.");
        foreach (var p in products)
        {
            Console.WriteLine(p.GetData());
        }
    }
}