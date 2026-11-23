using System;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: customer in the USA
        Address address1 = new Address("123 Maple Street", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("Emily Johnson", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Wireless Mouse", "WM-1001", 24.99, 2));
        order1.AddProduct(new Product("USB-C Cable", "UC-2040", 9.50, 3));
        order1.AddProduct(new Product("Laptop Stand", "LS-3307", 39.00, 1));

        // Order 2: customer outside the USA
        Address address2 = new Address("45 King Street West", "Toronto", "Ontario", "Canada");
        Customer customer2 = new Customer("Liam Chen", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Bluetooth Headphones", "BH-5520", 79.99, 1));
        order2.AddProduct(new Product("Phone Case", "PC-8812", 15.25, 2));

        List<Order> orders = new List<Order> { order1, order2 };

        int orderNumber = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine($"===== Order {orderNumber} =====");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order.GetTotalPrice():F2}");
            Console.WriteLine();
            orderNumber++;
        }
    }
}
