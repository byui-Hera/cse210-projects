using System;
using System.Collections.Generic;

namespace OnlineOrdering;

class OnlineOrdering
{
    public static void Main()
    {
        Address usAddress = new("450 S 1st W", "Rexburg", "ID", "USA");
        Customer usCustomer = new("Taylor Vance", usAddress);
        Order order1 = new(usCustomer);
        order1.AddProduct(new("Wireless Mouse", "WM-101", 24.99m, 2));
        order1.AddProduct(new("Desk Mat", "DM-204", 15.00m, 1));

        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Cost: {order1.CalculateTotalCost():0.00}");
        Console.WriteLine();

        Address intlAddress = new("221B Baker Street", "London", "Greater London", "United Kingdom");
        Customer intlCustomer = new("Clara Bennett", intlAddress);
        Order order2 = new(intlCustomer);
        order2.AddProduct(new("Mechanical Keyboard", "MK-310", 89.50m, 1));
        order2.AddProduct(new("USB-C Cable", "UC-088", 12.00m, 2));
        order2.AddProduct(new("Keycap Puller", "KP-012", 6.50m, 1));

        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Cost: {order2.CalculateTotalCost():0.00}");
        Console.WriteLine();
    }
}
