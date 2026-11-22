using System.Globalization;
using System.Text;

namespace OnlineOrdering;

public class OrderHistory
{
    private const string StartMarker = "===== SHOPRITE ORDER =====";
    private const string EndMarker = "===== END SHOPRITE ORDER =====";
    private const string TimestampPrefix = "Placed: ";

    private readonly string _filePath;

    public OrderHistory()
    {
        string localDataFolder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _filePath = Path.Combine(localDataFolder, "CSE210", "Shoprite", "order-history.txt");
    }

    public string GetFilePath()
    {
        return _filePath;
    }

    public void SaveOrder(Order order)
    {
        DateTimeOffset placedAt = DateTimeOffset.Now;
        string orderDetails = string.Join(
            Environment.NewLine,
            order.GetPackingLabel(),
            string.Empty,
            order.GetShippingLabel(),
            string.Empty,
            order.GetReceipt());

        StringBuilder record = new StringBuilder();
        record.AppendLine(StartMarker);
        record.AppendLine($"{TimestampPrefix}{placedAt.ToString("O", CultureInfo.InvariantCulture)}");
        record.AppendLine(orderDetails);
        record.AppendLine(EndMarker);
        record.AppendLine();

        string directory = Path.GetDirectoryName(_filePath);
        Directory.CreateDirectory(directory);
        File.AppendAllText(_filePath, record.ToString());
    }

    public List<OrderHistoryEntry> LoadOrders()
    {
        List<OrderHistoryEntry> orders = new List<OrderHistoryEntry>();
        if (!File.Exists(_filePath))
        {
            return orders;
        }

        string[] lines = File.ReadAllLines(_filePath);
        int lineIndex = 0;
        while (lineIndex < lines.Length)
        {
            if (string.IsNullOrWhiteSpace(lines[lineIndex]))
            {
                lineIndex++;
                continue;
            }

            if (lines[lineIndex] != StartMarker)
            {
                throw new InvalidDataException(
                    $"Order history has an unexpected line at line {lineIndex + 1}.");
            }

            lineIndex++;
            if (lineIndex >= lines.Length
                || !lines[lineIndex].StartsWith(TimestampPrefix, StringComparison.Ordinal))
            {
                throw new InvalidDataException("Order history entry is missing its timestamp.");
            }

            string timestampText = lines[lineIndex].Substring(TimestampPrefix.Length);
            if (!DateTimeOffset.TryParseExact(
                    timestampText,
                    "O",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out DateTimeOffset placedAt))
            {
                throw new InvalidDataException("Order history contains an invalid timestamp.");
            }

            lineIndex++;
            List<string> detailLines = new List<string>();
            while (lineIndex < lines.Length && lines[lineIndex] != EndMarker)
            {
                detailLines.Add(lines[lineIndex]);
                lineIndex++;
            }

            if (lineIndex >= lines.Length)
            {
                throw new InvalidDataException("Order history entry is missing its end marker.");
            }

            orders.Add(new OrderHistoryEntry(placedAt, string.Join(Environment.NewLine, detailLines).TrimEnd()));
            lineIndex++;
        }

        return orders;
    }
}
