using System.Text;
using WindowformsAct.BusinessLayer;
using WindowformsAct.DataLayer;

namespace WindowformsAct.ConsoleApp
{
    internal class Program
    {
        private static readonly LoginService loginService = new LoginService();
        private static readonly CustomerService customerService = new CustomerService();
        private static readonly OrderService orderService = new OrderService(customerService);

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Printing Shop";

            string databaseError = Database.TestConnection();

            if (databaseError != "")
            {
                Console.WriteLine(databaseError);
                return;
            }

            Login();

            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("===== PRINTING SHOP =====");
                Console.WriteLine("[1] Add customer");
                Console.WriteLine("[2] View customers");
                Console.WriteLine("[3] Create order");
                Console.WriteLine("[4] View orders");
                Console.WriteLine("[5] Update order status");
                Console.WriteLine("[6] Record payment");
                Console.WriteLine("[7] Show receipt");
                Console.WriteLine("[0] Exit");

                int choice = ReadInt("Choose: ", 0, 7);
                Console.WriteLine();

                switch (choice)
                {
                    case 1: AddCustomer(); break;
                    case 2: ViewCustomers(); break;
                    case 3: CreateOrder(); break;
                    case 4: ViewOrders(); break;
                    case 5: UpdateStatus(); break;
                    case 6: RecordPayment(); break;
                    case 7: ShowReceipt(); break;
                    case 0: running = false; break;
                }
            }

            Console.WriteLine("Goodbye!");
        }

        // LOGIN

        private static void Login()
        {
            Console.WriteLine("===== LOGIN =====");

            while (true)
            {
                Console.Write("Username: ");
                string username = Console.ReadLine() ?? "";

                Console.Write("Password: ");
                string password = Console.ReadLine() ?? "";

                string error = loginService.Validate(username, password);

                if (error == "") return;

                Console.WriteLine(error);
                Console.WriteLine();
            }
        }

        // CUSTOMERS

        private static void AddCustomer()
        {
            Console.Write("Customer name: ");
            string name = (Console.ReadLine() ?? "").Trim();

            string error = customerService.AddCustomer(name);

            if (error != "")
            {
                Console.WriteLine(error);
                return;
            }

            Console.WriteLine("Customer added successfully!");
        }

        private static void ViewCustomers()
        {
            List<string> names = customerService.GetNames();

            if (names.Count == 0)
            {
                Console.WriteLine("No customers yet.");
                return;
            }

            Console.WriteLine("Customers:");
            for (int i = 0; i < names.Count; i++)
            {
                Console.WriteLine($"  {i + 1}. {names[i]}");
            }
        }

        // ORDERS

        private static void CreateOrder()
        {
            List<string> names = customerService.GetNames();

            if (names.Count == 0)
            {
                Console.WriteLine("Add a customer first.");
                return;
            }

            ViewCustomers();
            int customerNumber = ReadInt("Customer number: ", 1, names.Count);
            string customer = names[customerNumber - 1];

            Console.WriteLine();
            string[] sizes = orderService.GetPaperSizes();
            Console.WriteLine("Paper sizes (price per copy):");
            for (int i = 0; i < sizes.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {sizes[i]} - ₱{orderService.GetPricePerCopy(sizes[i])}");
            }

            int sizeNumber = ReadInt("Paper size number: ", 1, sizes.Length);
            string size = sizes[sizeNumber - 1];

            int copies = ReadInt($"Copies (1-{OrderService.MaxCopies}): ", 1, OrderService.MaxCopies);

            string error = orderService.CreateOrder(customer, size, copies, out Order? order);

            Console.WriteLine();

            if (error != "" || order == null)
            {
                Console.WriteLine(error);
                return;
            }

            Console.WriteLine($"Order #{order.Id} created! Total: ₱{order.TotalPrice}");
        }

        private static void ViewOrders()
        {
            List<Order> orders = orderService.GetAll();

            if (orders.Count == 0)
            {
                Console.WriteLine("No orders yet.");
                return;
            }

            Console.WriteLine($"{"ID",-5}{"Customer",-20}{"Size",-12}{"Copies",-8}{"Price",-8}{"Status",-10}{"Payment",-8}");
            Console.WriteLine(new string('-', 71));

            foreach (Order order in orders)
            {
                Console.WriteLine($"{order.Id,-5}{order.CustomerName,-20}{order.PaperSize,-12}{order.Copies,-8}{"₱" + order.TotalPrice,-8}{order.Status,-10}{orderService.GetPaymentLabel(order),-8}");
            }
        }

        private static void UpdateStatus()
        {
            List<Order> orders = orderService.GetAll();

            if (orders.Count == 0)
            {
                Console.WriteLine("No orders to update.");
                return;
            }

            ViewOrders();
            Console.WriteLine();
            int orderId = ReadInt("Order ID to update: ", 1, orders[orders.Count - 1].Id);

            string[] statuses = orderService.GetStatuses();
            Console.WriteLine("Statuses:");
            for (int i = 0; i < statuses.Length; i++)
            {
                Console.WriteLine($"  {i + 1}. {statuses[i]}");
            }

            int statusNumber = ReadInt("Status number: ", 1, statuses.Length);

            string error = orderService.UpdateStatus(orderId, statuses[statusNumber - 1]);

            if (error != "")
            {
                Console.WriteLine(error);
                return;
            }

            Console.WriteLine("Order status updated!");
        }

        // BILLING

        private static void RecordPayment()
        {
            List<Order> orders = orderService.GetAll();

            if (orders.Count == 0)
            {
                Console.WriteLine("No orders to pay.");
                return;
            }

            ViewOrders();
            Console.WriteLine();
            int orderId = ReadInt("Order ID to pay: ", 1, orders[orders.Count - 1].Id);

            Console.Write("Amount paid (₱): ");

            if (!int.TryParse(Console.ReadLine(), out int amount))
            {
                Console.WriteLine("Please enter the amount as a whole number.");
                return;
            }

            string error = orderService.RecordPayment(orderId, amount, out int change);

            if (error != "")
            {
                Console.WriteLine(error);
                return;
            }

            Console.WriteLine($"Payment recorded! Change: ₱{change}");
            ShowReceiptFor(orderId);
        }

        private static void ShowReceipt()
        {
            List<Order> orders = orderService.GetAll();

            if (orders.Count == 0)
            {
                Console.WriteLine("No orders yet.");
                return;
            }

            ViewOrders();
            Console.WriteLine();
            int orderId = ReadInt("Order ID for receipt: ", 1, orders[orders.Count - 1].Id);

            ShowReceiptFor(orderId);
        }

        private static void ShowReceiptFor(int orderId)
        {
            string error = orderService.GetReceipt(orderId, out string receipt);

            Console.WriteLine();
            Console.WriteLine(error != "" ? error : receipt);
        }

        // Keeps asking until the user types a whole number between min and max
        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Please enter a number from {min} to {max}.");
            }
        }
    }
}
