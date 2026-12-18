using System.Text;
using WindowformsAct.DataLayer;

namespace WindowformsAct.BusinessLayer
{
    public class OrderService
    {
        public const int MaxCopies = 50;

        private readonly OrderRepository repository = new OrderRepository();
        private readonly CustomerService customerService;

        // The same CustomerService must be shared with the UI so orders can be checked against real customers
        public OrderService(CustomerService customerService)
        {
            this.customerService = customerService;
        }

        public string[] GetPaperSizes()
        {
            return new string[] { "Short", "Long/Legal", "A4" };
        }

        public string[] GetStatuses()
        {
            return new string[] { "Pending", "Printing", "Done" };
        }

        public List<Order> GetAll()
        {
            return repository.GetAll();
        }

        public int GetPricePerCopy(string size)
        {
            if (size == "Short") return 2;
            if (size == "Long/Legal") return 3;
            if (size == "A4") return 4;

            return 0;
        }

        // ORDER CREATION

        // Returns an error message, or "" when the order was created (the new order is returned in "order")
        public string CreateOrder(string customerName, string size, int copies, out Order? order)
        {
            order = null;

            if (string.IsNullOrWhiteSpace(customerName))
            {
                return "Please select a customer.";
            }

            try
            {
                if (!customerService.Exists(customerName))
                {
                    return "That customer does not exist. Add the customer first.";
                }
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }

            if (string.IsNullOrWhiteSpace(size))
            {
                return "Please select a paper size.";
            }

            if (Array.IndexOf(GetPaperSizes(), size) == -1)
            {
                return "Invalid paper size.";
            }

            if (copies < 1 || copies > MaxCopies)
            {
                return $"Number of copies must be from 1 to {MaxCopies}.";
            }

            Order newOrder = new Order();
            newOrder.CustomerName = customerName.Trim();
            newOrder.PaperSize = size;
            newOrder.Copies = copies;
            newOrder.TotalPrice = GetPricePerCopy(size) * copies;

            try
            {
                repository.Add(newOrder); // the database assigns the order ID
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }

            order = newOrder;

            return "";
        }

        // EDIT AND DELETE (only while the order is still Pending and unpaid)

        // Returns "" when the order can still be changed, otherwise the reason it is locked
        public string GetChangeError(int orderId)
        {
            try
            {
                Order? order = repository.FindById(orderId);

                if (order == null)
                {
                    return $"Order #{orderId} was not found.";
                }

                return GetLockReason(order);
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }
        }

        private string GetLockReason(Order order)
        {
            if (order.IsPaid)
            {
                return $"Order #{order.Id} has already been paid and can no longer be changed.";
            }

            if (order.Status != "Pending")
            {
                return $"Order #{order.Id} is already {order.Status} and can no longer be changed.";
            }

            return "";
        }

        // Returns an error message, or "" when the order was changed (the new values are returned in "updated")
        public string EditOrder(int orderId, string size, int copies, out Order? updated)
        {
            updated = null;

            if (string.IsNullOrWhiteSpace(size))
            {
                return "Please select a paper size.";
            }

            if (Array.IndexOf(GetPaperSizes(), size) == -1)
            {
                return "Invalid paper size.";
            }

            if (copies < 1 || copies > MaxCopies)
            {
                return $"Number of copies must be from 1 to {MaxCopies}.";
            }

            try
            {
                Order? order = repository.FindById(orderId);

                if (order == null)
                {
                    return $"Order #{orderId} was not found.";
                }

                string lockReason = GetLockReason(order);

                if (lockReason != "")
                {
                    return lockReason;
                }

                order.PaperSize = size;
                order.Copies = copies;
                order.TotalPrice = GetPricePerCopy(size) * copies;
                repository.Update(order);

                updated = order;
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }

            return "";
        }

        // Returns an error message, or "" when the order was deleted
        public string DeleteOrder(int orderId)
        {
            try
            {
                Order? order = repository.FindById(orderId);

                if (order == null)
                {
                    return $"Order #{orderId} was not found.";
                }

                string lockReason = GetLockReason(order);

                if (lockReason != "")
                {
                    return lockReason;
                }

                repository.Delete(orderId);
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }

            return "";
        }

        // STATUS WORKFLOW: Pending -> Printing -> Done (one step at a time, no going back)

        // Returns an error message, or "" when the status was updated
        public string UpdateStatus(int orderId, string status)
        {
            try
            {
                return UpdateStatusInternal(orderId, status);
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }
        }

        private string UpdateStatusInternal(int orderId, string status)
        {
            Order? order = repository.FindById(orderId);

            if (order == null)
            {
                return $"Order #{orderId} was not found.";
            }

            string[] statuses = GetStatuses();
            int newIndex = Array.IndexOf(statuses, status);
            int currentIndex = Array.IndexOf(statuses, order.Status);

            if (newIndex == -1)
            {
                return "Invalid status.";
            }

            if (currentIndex == statuses.Length - 1)
            {
                return $"Order #{orderId} is already Done and can no longer be changed.";
            }

            if (newIndex == currentIndex)
            {
                return $"Order #{orderId} is already {order.Status}.";
            }

            if (newIndex < currentIndex)
            {
                return $"Cannot move an order back from {order.Status} to {status}.";
            }

            if (newIndex > currentIndex + 1)
            {
                return $"Cannot skip a step. A {order.Status} order must be set to {statuses[currentIndex + 1]} first.";
            }

            order.Status = status;
            order.StatusUpdated = true;
            repository.Update(order);

            return "";
        }

        // BILLING AND PAYMENT

        // Returns an error message, or "" when the payment was recorded (the change is returned in "change")
        public string RecordPayment(int orderId, int amountPaid, out int change)
        {
            change = 0;

            try
            {
                return RecordPaymentInternal(orderId, amountPaid, out change);
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }
        }

        private string RecordPaymentInternal(int orderId, int amountPaid, out int change)
        {
            change = 0;

            Order? order = repository.FindById(orderId);

            if (order == null)
            {
                return $"Order #{orderId} was not found.";
            }

            if (order.IsPaid)
            {
                return $"Order #{orderId} is already paid.";
            }

            if (amountPaid <= 0)
            {
                return "Amount paid must be greater than zero.";
            }

            if (amountPaid < order.TotalPrice)
            {
                return $"Not enough. Order #{orderId} costs ₱{order.TotalPrice}, you are short by ₱{order.TotalPrice - amountPaid}.";
            }

            order.AmountPaid = amountPaid;
            order.Change = amountPaid - order.TotalPrice;
            order.IsPaid = true;
            order.PaidAt = DateTime.Now;
            repository.Update(order);

            change = order.Change;
            return "";
        }

        public string GetPaymentLabel(Order order)
        {
            return order.IsPaid ? "Paid" : "Unpaid";
        }

        // Returns an error message, or "" when the receipt was built (the text is returned in "receipt")
        public string GetReceipt(int orderId, out string receipt)
        {
            receipt = "";

            Order? order;

            try
            {
                order = repository.FindById(orderId);
            }
            catch (Exception ex)
            {
                return "Database error: " + ex.Message;
            }

            if (order == null)
            {
                return $"Order #{orderId} was not found.";
            }

            if (!order.IsPaid)
            {
                return $"Order #{orderId} is unpaid. Record the payment first to get a receipt.";
            }

            StringBuilder text = new StringBuilder();
            text.AppendLine("===== PRINTING SHOP RECEIPT =====");
            text.AppendLine($"Order #:      {order.Id}");
            text.AppendLine($"Customer:     {order.CustomerName}");
            text.AppendLine($"Date paid:    {order.PaidAt:yyyy-MM-dd HH:mm}");
            text.AppendLine("---------------------------------");
            text.AppendLine($"Paper size:   {order.PaperSize}");
            text.AppendLine($"Copies:       {order.Copies}");
            text.AppendLine($"Price/copy:   ₱{GetPricePerCopy(order.PaperSize)}");
            text.AppendLine("---------------------------------");
            text.AppendLine($"Total:        ₱{order.TotalPrice}");
            text.AppendLine($"Amount paid:  ₱{order.AmountPaid}");
            text.AppendLine($"Change:       ₱{order.Change}");
            text.AppendLine($"Status:       {order.Status}");
            text.AppendLine("Payment:      PAID");
            text.AppendLine("=================================");
            text.Append("Thank you!");

            receipt = text.ToString();
            return "";
        }
    }
}
