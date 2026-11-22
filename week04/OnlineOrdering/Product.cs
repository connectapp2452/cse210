namespace OnlineOrdering;

public class Product
{
    private readonly string _name;
    private readonly string _productId;
    private readonly string _category;
    private readonly decimal _price;

    public Product(string name, string productId, string category, decimal price)
    {
        _name = name;
        _productId = productId;
        _category = category;
        _price = price;
    }

    public string GetName()
    {
        return _name;
    }

    public string GetProductId()
    {
        return _productId;
    }

    public string GetCategory()
    {
        return _category;
    }

    public decimal GetPrice()
    {
        return _price;
    }

    public string GetCatalogDescription()
    {
        return $"{_name} ({_productId}) - {_price:C}";
    }
}
