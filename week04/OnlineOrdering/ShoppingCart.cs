namespace OnlineOrdering;

public class ShoppingCart
{
    private readonly List<CartItem> _items = new List<CartItem>();

    public IReadOnlyList<CartItem> GetItems()
    {
        return _items.AsReadOnly();
    }

    public int GetProductQuantity(string productId)
    {
        CartItem item = _items.Find(
            cartItem => cartItem.GetProduct().GetProductId() == productId);
        return item == null ? 0 : item.GetQuantity();
    }

    public void AddProduct(Product product, int quantity)
    {
        CartItem existingItem = _items.Find(
            item => item.GetProduct().GetProductId() == product.GetProductId());

        if (existingItem == null)
        {
            _items.Add(new CartItem(product, quantity));
        }
        else
        {
            existingItem.SetQuantity(existingItem.GetQuantity() + quantity);
        }
    }

    public void UpdateQuantity(int itemNumber, int quantity)
    {
        GetItem(itemNumber).SetQuantity(quantity);
    }

    public void RemoveItem(int itemNumber)
    {
        _items.RemoveAt(GetIndex(itemNumber));
    }

    public decimal GetSubtotal()
    {
        decimal subtotal = 0m;
        foreach (CartItem item in _items)
        {
            subtotal += item.GetSubtotal();
        }

        return subtotal;
    }

    private CartItem GetItem(int itemNumber)
    {
        return _items[GetIndex(itemNumber)];
    }

    private int GetIndex(int itemNumber)
    {
        int index = itemNumber - 1;
        if (index < 0 || index >= _items.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(itemNumber));
        }

        return index;
    }
}
