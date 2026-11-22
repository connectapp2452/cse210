namespace OnlineOrdering;

class Program
{
    static void Main(string[] args)
    {
        List<Product> catalog = CreateCatalog();
        ShoppingCart cart = new ShoppingCart();
        OrderHistory orderHistory = new OrderHistory();
        bool finished = false;

        while (!finished)
        {
            Console.WriteLine("=== Pleasure Kitchen (PK) Console Store ===");
            Console.WriteLine("1. Browse categories");
            Console.WriteLine("2. Search products");
            Console.WriteLine($"3. View or edit cart ({cart.GetItems().Count} product types)");
            Console.WriteLine("4. Checkout");
            Console.WriteLine("5. View previous orders");
            Console.WriteLine("0. Exit");

            int choice = ReadChoice("Choose an option: ", 5);
            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    finished = BrowseCategories(catalog, cart, orderHistory);
                    break;
                case 2:
                    finished = SearchProducts(catalog, cart, orderHistory);
                    break;
                case 3:
                    ManageCart(cart, orderHistory);
                    break;
                case 4:
                    finished = CheckoutFromMenu(cart, orderHistory);
                    break;
                case 5:
                    DisplayPreviousOrders(orderHistory);
                    break;
                case 0:
                    finished = true;
                    break;
            }

            Console.WriteLine();
        }

        Console.WriteLine("Thank you for visiting Shoprite.");
    }

    private static List<Product> CreateCatalog()
    {
        return new List<Product>
        {
            new Product("Apples", "PR-101", "Produce", 1.25m),
            new Product("Bananas", "PR-102", "Produce", 0.80m),
            new Product("Bread", "BK-201", "Bakery", 2.50m),
            new Product("Croissants", "BK-202", "Bakery", 3.75m),
            new Product("Milk", "DR-301", "Dairy", 4.20m),
            new Product("Cheddar cheese", "DR-302", "Dairy", 5.60m),
            new Product("Rice", "PN-401", "Pantry", 6.00m),
            new Product("Pasta", "PN-402", "Pantry", 2.30m)
        };
    }

    private static bool BrowseCategories(
        List<Product> catalog,
        ShoppingCart cart,
        OrderHistory orderHistory)
    {
        List<string> categories = catalog
            .Select(product => product.GetCategory())
            .Distinct()
            .ToList();

        while (true)
        {
            Console.WriteLine("=== Categories ===");
            for (int i = 0; i < categories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {categories[i]}");
            }

            Console.WriteLine($"{categories.Count + 1}. View or edit cart");
            Console.WriteLine($"{categories.Count + 2}. Proceed to checkout");
            Console.WriteLine("0. Back to main menu");
            int choice = ReadChoice("Choose an option: ", categories.Count + 2);
            if (choice == 0)
            {
                return false;
            }

            if (choice == categories.Count + 1)
            {
                ManageCart(cart, orderHistory);
                continue;
            }

            if (choice == categories.Count + 2)
            {
                if (CheckoutFromMenu(cart, orderHistory))
                {
                    return true;
                }

                continue;
            }

            List<Product> products = catalog
                .Where(product => product.GetCategory() == categories[choice - 1])
                .ToList();
            if (BrowseProducts(products, cart, categories[choice - 1], orderHistory))
            {
                return true;
            }
        }
    }

    private static bool BrowseProducts(
        List<Product> products,
        ShoppingCart cart,
        string heading,
        OrderHistory orderHistory)
    {
        while (true)
        {
            Console.WriteLine($"=== {heading} ===");
            ShowProducts(products, cart);
            Console.WriteLine($"{products.Count + 1}. View or edit cart");
            Console.WriteLine($"{products.Count + 2}. Proceed to checkout");
            Console.WriteLine("0. Back to categories");
            int choice = ReadChoice("Choose an option: ", products.Count + 2);
            if (choice == 0)
            {
                return false;
            }

            if (choice == products.Count + 1)
            {
                ManageCart(cart, orderHistory);
                continue;
            }

            if (choice == products.Count + 2)
            {
                if (CheckoutFromMenu(cart, orderHistory))
                {
                    return true;
                }

                continue;
            }

            AddProductToCart(products[choice - 1], cart);
        }
    }

    private static bool SearchProducts(
        List<Product> catalog,
        ShoppingCart cart,
        OrderHistory orderHistory)
    {
        while (true)
        {
            Console.WriteLine("Enter a product name, category, or ID to search.");
            Console.WriteLine("Enter 0 to go back to the main menu.");
            Console.Write("Search: ");
            string searchText = Console.ReadLine();

            if (searchText == null || searchText.Trim() == "0")
            {
                return false;
            }

            List<Product> matches = catalog
                .Where(product =>
                    product.GetName().Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase)
                    || product.GetCategory().Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase)
                    || product.GetProductId().Contains(searchText.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (matches.Count == 0)
            {
                Console.WriteLine("No matching products. Try another search.");
                Console.WriteLine();
                continue;
            }

            Console.WriteLine("=== Search Results ===");
            ShowProducts(matches, cart);
            Console.WriteLine($"{matches.Count + 1}. View or edit cart");
            Console.WriteLine($"{matches.Count + 2}. Proceed to checkout");
            Console.WriteLine("0. Back to search");
            int choice = ReadChoice("Choose an option: ", matches.Count + 2);
            if (choice == matches.Count + 1)
            {
                ManageCart(cart, orderHistory);
            }
            else if (choice == matches.Count + 2)
            {
                if (CheckoutFromMenu(cart, orderHistory))
                {
                    return true;
                }
            }
            else if (choice > 0)
            {
                AddProductToCart(matches[choice - 1], cart);
            }

            Console.WriteLine();
        }
    }

    private static void ShowProducts(List<Product> products, ShoppingCart cart)
    {
        for (int i = 0; i < products.Count; i++)
        {
            Product product = products[i];
            int cartQuantity = cart.GetProductQuantity(product.GetProductId());
            string cartStatus = cartQuantity == 0
                ? string.Empty
                : $" - In cart: {cartQuantity}";
            Console.WriteLine($"{i + 1}. {product.GetCatalogDescription()}{cartStatus}");
        }
    }

    private static bool CheckoutFromMenu(ShoppingCart cart, OrderHistory orderHistory)
    {
        if (Checkout(cart, orderHistory))
        {
            return true;
        }

        if (cart.GetItems().Count > 0)
        {
            ManageCart(cart, orderHistory);
        }

        return false;
    }

    private static void AddProductToCart(Product product, ShoppingCart cart)
    {
        int quantity = ReadChoice(
            $"Quantity for {product.GetName()} (0 to go back): ",
            int.MaxValue);

        if (quantity > 0)
        {
            cart.AddProduct(product, quantity);
            Console.WriteLine($"{quantity} x {product.GetName()} added to your cart.");
        }
    }

    private static void ManageCart(ShoppingCart cart, OrderHistory orderHistory)
    {
        while (true)
        {
            IReadOnlyList<CartItem> items = cart.GetItems();
            Console.WriteLine("=== Your Cart ===");

            if (items.Count == 0)
            {
                Console.WriteLine("Your cart is empty.");
                Console.WriteLine("0. Back to main menu");
                ReadChoice("Choose an option: ", 0);
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                CartItem item = items[i];
                Console.WriteLine(
                    $"{i + 1}. {item.GetProduct().GetName()} x {item.GetQuantity()} " +
                    $"- {item.GetSubtotal():C}");
            }

            Console.WriteLine($"Products subtotal: {cart.GetSubtotal():C}");
            Console.WriteLine($"{items.Count + 1}. Proceed to checkout");
            Console.WriteLine("0. Back to main menu");
            int itemChoice = ReadChoice("Choose an option: ", items.Count + 1);
            if (itemChoice == 0)
            {
                return;
            }

            if (itemChoice == items.Count + 1)
            {
                if (Checkout(cart, orderHistory))
                {
                    return;
                }

                continue;
            }

            Console.WriteLine("1. Change quantity");
            Console.WriteLine("2. Remove item");
            Console.WriteLine("0. Back to cart");
            int action = ReadChoice("Choose an action: ", 2);

            if (action == 1)
            {
                int quantity = ReadChoice("Enter the new quantity (0 to go back): ", int.MaxValue);
                if (quantity > 0)
                {
                    cart.UpdateQuantity(itemChoice, quantity);
                    Console.WriteLine("Cart quantity updated.");
                }
            }
            else if (action == 2)
            {
                cart.RemoveItem(itemChoice);
                Console.WriteLine("Item removed from your cart.");
            }

            Console.WriteLine();
        }
    }

    private static bool Checkout(ShoppingCart cart, OrderHistory orderHistory)
    {
        if (cart.GetItems().Count == 0)
        {
            Console.WriteLine("Your cart is empty. Add an item before checking out.");
            return false;
        }

        Console.WriteLine("=== Checkout ===");
        Console.WriteLine("Enter 0 at any prompt to cancel checkout and return to the cart.");
        Console.WriteLine();
        Console.WriteLine("Example address format (Ajah, Lagos; sample only):");
        Console.WriteLine("Street: 12 Ado Street");
        Console.WriteLine("City / LGA: Ajah, Eti-Osa");
        Console.WriteLine("State: Lagos");
        Console.WriteLine("Postal code: 101245");
        Console.WriteLine("Country: Nigeria");
        Console.WriteLine("Use your actual street and verify the postal code for your delivery address.");
        Console.WriteLine();

        string name = ReadRequiredText("Full name: ");
        if (name == null)
        {
            return false;
        }

        string street = ReadRequiredText("Street address: ");
        if (street == null)
        {
            return false;
        }

        string city = ReadRequiredText("City: ");
        if (city == null)
        {
            return false;
        }

        string stateOrProvince = ReadRequiredText("State or province: ");
        if (stateOrProvince == null)
        {
            return false;
        }

        string postalCode = ReadRequiredText("Postal code: ");
        if (postalCode == null)
        {
            return false;
        }

        string country = ReadRequiredText("Country: ");
        if (country == null)
        {
            return false;
        }

        Customer customer = new Customer(
            name,
            new Address(street, city, stateOrProvince, postalCode, country));
        Order order = new Order(customer, cart.GetItems());
        orderHistory.SaveOrder(order);

        Console.WriteLine();
        Console.WriteLine(order.GetPackingLabel());
        Console.WriteLine();
        Console.WriteLine(order.GetShippingLabel());
        Console.WriteLine();
        Console.WriteLine(order.GetReceipt());
        Console.WriteLine();
        Console.WriteLine($"Order saved to: {orderHistory.GetFilePath()}");
        Console.WriteLine("Order complete.");
        return true;
    }

    private static void DisplayPreviousOrders(OrderHistory orderHistory)
    {
        List<OrderHistoryEntry> orders = orderHistory.LoadOrders();
        if (orders.Count == 0)
        {
            Console.WriteLine("No previous orders have been saved yet.");
            Console.WriteLine($"Order history file: {orderHistory.GetFilePath()}");
            return;
        }

        while (true)
        {
            Console.WriteLine("=== Previous Orders ===");
            for (int i = 0; i < orders.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {orders[i].GetPlacedAt():yyyy-MM-dd HH:mm:ss zzz}");
            }

            Console.WriteLine("0. Back to main menu");
            int choice = ReadChoice("Choose an order to view: ", orders.Count);
            if (choice == 0)
            {
                return;
            }

            OrderHistoryEntry selectedOrder = orders[choice - 1];
            Console.WriteLine();
            Console.WriteLine($"Order placed: {selectedOrder.GetPlacedAt():yyyy-MM-dd HH:mm:ss zzz}");
            Console.WriteLine(selectedOrder.GetOrderDetails());
            Console.WriteLine();
            Console.WriteLine("Press Enter to return to previous orders.");
            Console.ReadLine();
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt}(0 to cancel checkout): ");
            string response = Console.ReadLine();

            if (response == null || response.Trim() == "0")
            {
                return null;
            }

            if (!string.IsNullOrWhiteSpace(response))
            {
                return response.Trim();
            }

            Console.WriteLine("Please enter a value.");
        }
    }

    private static int ReadChoice(string prompt, int maximumChoice)
    {
        while (true)
        {
            Console.Write(prompt);
            string response = Console.ReadLine();

            if (response == null)
            {
                return 0;
            }

            if (int.TryParse(response, out int choice)
                && choice >= 0
                && choice <= maximumChoice)
            {
                return choice;
            }

            Console.WriteLine($"Enter a whole number from 0 to {maximumChoice}.");
        }
    }
}
