public class Order
{
    private List<Product> _products;
    private Customer _customer;



    public Order(List<Product> products, Customer customer)
    {
        _products = products;
        _customer = customer;
    }

    public double TotalPrice()
    {
        double total = 0;
        foreach (Product product in _products)
        {
            total = total + product.GetPrice();
        }

        if (_customer.InUSA())
        {
            total = total + 5;
        }
        else
        {
            total = total + 35;
        }
        return total;
    }

    public string GetPackingLabel()
    {
        string label = "";
        foreach (Product product in _products)
        {
            label = label + product.GetPackingLabel();
        }
        return label;
    }

    public string GetShippingLabel()
    {
        return $"{_customer.GetShippingLabel()}";
    }
}
