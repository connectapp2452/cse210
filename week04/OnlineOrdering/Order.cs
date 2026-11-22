using System.Globalization;
using System.Text;

namespace OnlineOrdering;

public class Order
{
    private const decimal DomesticShippingCost = 5m;
    private const decimal InternationalShippingCost = 35m;

    private readonly Customer _customer;
    private readonly List<CartItem> _items;

    public Order(Customer customer, IReadOnlyList<CartItem> items)
    {
        _customer = customer;
        _items = items
            .Select(item => new CartItem(item.GetProduct(), item.GetQuantity()))
            .ToList();
    }

    public decimal GetProductSubtotal()
    {
        decimal subtotal = 0m;
        foreach (CartItem item in _items)
        {
            subtotal += item.GetSubtotal();
        }

        return subtotal;
    }

    public decimal GetShippingCost()
    {
        return _customer.IsInUSA() ? DomesticShippingCost : InternationalShippingCost;
    }

    public decimal GetTotalCost()
    {
        return GetProductSubtotal() + GetShippingCost();
    }

    public string GetPackingLabel()
    {
        StringBuilder label = new StringBuilder();
        label.AppendLine("Packing Label");
        foreach (CartItem item in _items)
        {
            label.AppendLine(item.GetPackingLabel());
        }

        return label.ToString().TrimEnd();
    }

    public string GetShippingLabel()
    {
        return $"Shipping Label{Environment.NewLine}{_customer.GetShippingLabel()}";
    }

    public string GetReceipt()
    {
        CultureInfo currencyCulture = CultureInfo.GetCultureInfo("en-US");
        StringBuilder receipt = new StringBuilder();
        receipt.AppendLine("Order Receipt");

        foreach (CartItem item in _items)
        {
            receipt.AppendLine(
                $"{item.GetPackingLabel()} - {item.GetSubtotal().ToString("C", currencyCulture)}");
        }

        receipt.AppendLine($"Products: {GetProductSubtotal().ToString("C", currencyCulture)}");
        receipt.AppendLine($"Shipping: {GetShippingCost().ToString("C", currencyCulture)}");
        receipt.AppendLine($"Total: {GetTotalCost().ToString("C", currencyCulture)}");
        return receipt.ToString().TrimEnd();
    }
}
