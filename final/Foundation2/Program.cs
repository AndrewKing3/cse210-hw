using System;

class Program
{
    static void Main(string[] args)
    {
        Product product1 = new Product("Milk","A127D",3.74,2);
        Product product2 = new Product("Roma Tomato","G013A",0.50,50);
        Product product3 = new Product("Shredded Cheese","A221F",1.54,1);
        Product product4 = new Product("Oreos","C001G",3.30,3);
        Product product5 = new Product("Speghetti Noodles","B228T",2.75,2);

        List<Product> list1 = new List<Product>{product1,product2, product3};
        List<Product> list2 = new List<Product>{product4,product5};

        Address address1 = new Address("ashyroad", "new city", "alaska", "USA");
        Address address2 = new Address("rundrive", "Mountain city", "somewhere", "Canada");

        Customer customer1 = new Customer("Henry", address1);
        Customer customer2 = new Customer("Bob", address2);

        Order order1 = new Order(list1, customer1);
        Order order2 = new Order(list2, customer2);


        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.TotalPrice());

        Console.WriteLine();

        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.TotalPrice());

    }
}