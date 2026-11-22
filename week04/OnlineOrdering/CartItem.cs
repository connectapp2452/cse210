namespace OnlineOrdering;

public class CartItem
{
    private readonly Product _product;
    private int _quantity;

    public CartItem(Product product, int quantity)
    {
        _product = product;
        SetQuantity(quantity);
    }

    public Product GetProduct()
    {
        return _product;
    }

    public int GetQuantity()
    {
        return _quantity;
    }

    public void SetQuantity(int quantity)
    {
        if (quantity < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be at least one.");
        }

        _quantity = quantity;
    }

    public decimal GetSubtotal()
    {
        return _product.GetPrice() * _quantity;
    }

    public string GetPackingLabel()
    {
        return $"{_product.GetName()} (ID: {_product.GetProductId()}) - Quantity: {_quantity}";
    }
}
