using System.Dynamic;

public class Product
{
    private string _name;
    private string _id;
    private double _pricePerUnit;
    private int _quantity;

    public Product(string name, string id, double price, int quantity)
    {
        _name = name;
        _id = id;
        _pricePerUnit = price;
        _quantity = quantity;
    }

    public double GetPrice()
    {
        return _pricePerUnit*_quantity;
    }

    public string GetPackingLabel()
    {
        return $"{_name}:{_id}, ";
    }
}
